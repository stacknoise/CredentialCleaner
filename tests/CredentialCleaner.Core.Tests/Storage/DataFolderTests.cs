using CredentialCleaner.Domain;
using CredentialCleaner.Storage;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Storage;

public sealed class DataFolderTests : IDisposable
{
    private const string Target = "files.example.test";
    private const string Old = "old";
    private const string New = "new";
    private const string AllFiles = "*";

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();

    public void Dispose() => _root.Delete(recursive: true);

    private string Folder(string name) => Path.Combine(_root.FullName, name);

    private static void Fill(DataFolder data)
    {
        Value(new BackupRepository(data).Save(new Backup(Guid.NewGuid(), Now, [])));
        Value(new AuditLog(data).Append(new AuditEntry(Now, AuditAction.Deleted, Entry(Target).Id, [], Error: null)));
    }

    [Fact]
    public void Data_moves_with_the_folder_and_back_to_the_default()
    {
        var data = new DataFolder(Folder(Old));
        Fill(data);

        Value(data.CopyTo(Folder(New)));
        Value(data.MoveTo(Folder(New)));

        Assert.Equal(Folder(New), data.Location);
        Assert.Single(Value(new BackupRepository(data).List()));
        Assert.Empty(Value(new AuditLog(Folder(Old)).Read()));
        Value(data.CopyTo(folder: null));
        Value(data.MoveTo(folder: null));
        Assert.Single(Value(new AuditLog(Folder(Old)).Read()));
        Assert.Empty(Value(new BackupRepository(Folder(New)).List()));
    }

    [Fact]
    public void A_folder_with_data_is_not_overwritten()
    {
        var data = new DataFolder(Folder(Old), Folder(Old));
        Fill(data);
        Fill(new DataFolder(Folder(New)));

        Assert.Equal(ErrorCode.FolderNotEmpty, data.CopyTo(Folder(New)).FindError());
    }

    [Fact]
    public void An_old_file_that_cannot_be_deleted_does_not_undo_the_move()
    {
        var data = new DataFolder(Folder(Old));
        Fill(data);
        Value(data.CopyTo(Folder(New)));
        using var held = File.Open(
            Directory.EnumerateFiles(Folder(Old), AllFiles, SearchOption.AllDirectories).First(),
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        Value(data.MoveTo(Folder(New)));

        Assert.Equal(Folder(New), data.Location);
    }

    [Fact]
    public void Choosing_the_current_folder_changes_nothing()
    {
        var data = new DataFolder(Folder(Old));
        Fill(data);

        Value(data.CopyTo(Folder(Old)));
        Value(data.MoveTo(Folder(Old)));

        Assert.Single(Value(new BackupRepository(data).List()));
    }
}
