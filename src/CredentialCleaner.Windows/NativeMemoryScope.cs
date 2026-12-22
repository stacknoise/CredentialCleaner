using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Windows.Win32.Foundation;

namespace CredentialCleaner.Windows;

/// <summary>Speicher für einen Win32-Aufruf. Beim Freigeben wird er zuerst überschrieben.</summary>
internal sealed unsafe class NativeMemoryScope : IDisposable
{
    private readonly List<(nint Address, int Length)> _blocks = [];

    public PWSTR Text(string? value) =>
        value is null ? default : new PWSTR((char*)Copy(MemoryMarshal.AsBytes(Terminated(value).AsSpan())));

    public byte* Copy(ReadOnlySpan<byte> bytes)
    {
        var target = Allocate<byte>(bytes.Length);
        bytes.CopyTo(new Span<byte>(target, bytes.Length));
        return target;
    }

    public T* Allocate<T>(int count)
        where T : unmanaged
    {
        if (count == default)
        {
            return null;
        }

        var length = checked(count * sizeof(T));
        var address = Marshal.AllocHGlobal(length);
        new Span<byte>((void*)address, length).Clear();
        _blocks.Add((address, length));
        return (T*)address;
    }

    public void Dispose()
    {
        foreach (var (address, length) in _blocks)
        {
            CryptographicOperations.ZeroMemory(new Span<byte>((void*)address, length));
            Marshal.FreeHGlobal(address);
        }

        _blocks.Clear();
    }

    private static char[] Terminated(string value)
    {
        var characters = new char[value.Length + sizeof(byte)];
        value.CopyTo(characters);
        return characters;
    }
}
