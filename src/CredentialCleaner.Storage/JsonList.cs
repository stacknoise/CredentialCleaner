using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Eine Datei mit einer Liste.</summary>
internal sealed class JsonList<T>(string path)
{
    private readonly JsonFileStore<List<T>> _file = new(path);

    public Result<ImmutableArray<T>> Read() => _file.ReadOr([]).Map(items => items.ToImmutableArray());

    public Result<ImmutableArray<T>> Update(Func<ImmutableArray<T>, IEnumerable<T>> change) =>
        Read().Then(items => _file.Write([.. change(items)]).Map(saved => saved.ToImmutableArray()));
}
