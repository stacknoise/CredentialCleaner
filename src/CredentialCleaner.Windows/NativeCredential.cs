using System.Collections.Immutable;
using System.Security.Cryptography;
using CredentialCleaner.Domain;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Liest, überschreibt und baut die Struktur CREDENTIALW.</summary>
internal static unsafe class NativeCredential
{
    /// <summary>Breite einer Hälfte der zweigeteilten Änderungszeit.</summary>
    private const int BitsPerHalf = 32;

    public static Result<CredentialEntry> ReadEntry(CREDENTIALW* credential) =>
        CredentialMapper.Map(
            credential->Type,
            credential->TargetName.ToString(),
            credential->UserName.ToString(),
            ((long)credential->LastWritten.dwHighDateTime << BitsPerHalf)
                | (uint)credential->LastWritten.dwLowDateTime);

    public static CredentialSecrets ReadSecrets(CREDENTIALW* credential) =>
        new()
        {
            Password = Bytes(credential->CredentialBlob, credential->CredentialBlobSize).ToArray(),
            Comment = credential->Comment.Value is null ? null : credential->Comment.ToString(),
            Alias = credential->TargetAlias.Value is null ? null : credential->TargetAlias.ToString(),
            Persistence = (uint)credential->Persist,
            Flags = (uint)credential->Flags,
            Attributes = ReadAttributes(credential),
        };

    /// <summary>Manche Programme legen Geheimnisse auch in den Attributen ab.</summary>
    public static void Erase(CREDENTIALW* credential)
    {
        CryptographicOperations.ZeroMemory(Bytes(credential->CredentialBlob, credential->CredentialBlobSize));
        for (var index = default(uint); index < credential->AttributeCount; index++)
        {
            CryptographicOperations.ZeroMemory(
                Bytes(credential->Attributes[index].Value, credential->Attributes[index].ValueSize));
        }
    }

    public static CREDENTIALW Build(StoredCredential stored, CRED_TYPE type, NativeMemoryScope memory)
    {
        var secrets = stored.Secrets;
        return new CREDENTIALW
        {
            Type = type,
            Flags = (CRED_FLAGS)secrets.Flags,
            Persist = (CRED_PERSIST)secrets.Persistence,
            TargetName = memory.Text(stored.Entry.Id.Target),
            UserName = memory.Text(stored.Entry.Id.UserName),
            Comment = memory.Text(secrets.Comment),
            TargetAlias = memory.Text(secrets.Alias),
            CredentialBlob = memory.Copy(secrets.Password),
            CredentialBlobSize = (uint)secrets.Password.Length,
            Attributes = BuildAttributes(secrets.Attributes, memory),
            AttributeCount = (uint)secrets.Attributes.Length,
        };
    }

    private static Span<byte> Bytes(byte* start, uint length) => new(start, checked((int)length));

    private static ImmutableArray<CredentialField> ReadAttributes(CREDENTIALW* credential)
    {
        var attributes = ImmutableArray.CreateBuilder<CredentialField>();
        for (var index = default(uint); index < credential->AttributeCount; index++)
        {
            var attribute = credential->Attributes[index];
            attributes.Add(new CredentialField(
                attribute.Keyword.ToString(),
                attribute.Flags,
                Bytes(attribute.Value, attribute.ValueSize).ToArray()));
        }

        return attributes.ToImmutable();
    }

    private static CREDENTIAL_ATTRIBUTEW* BuildAttributes(
        ImmutableArray<CredentialField> attributes,
        NativeMemoryScope memory)
    {
        var target = memory.Allocate<CREDENTIAL_ATTRIBUTEW>(attributes.Length);
        for (var index = default(int); index < attributes.Length; index++)
        {
            target[index] = new CREDENTIAL_ATTRIBUTEW
            {
                Keyword = memory.Text(attributes[index].Keyword),
                Flags = attributes[index].Flags,
                Value = memory.Copy(attributes[index].Value),
                ValueSize = (uint)attributes[index].Value.Length,
            };
        }

        return target;
    }
}
