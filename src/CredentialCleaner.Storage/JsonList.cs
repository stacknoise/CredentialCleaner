using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Eine Datei mit einer Liste.</summary>
internal sealed class JsonList<T>(string path)
{
    private readonly JsonFileStore<List<T>> _file = new(path);

    /// <summary>Analyse, Bereinigung und das Löschen beim Start schreiben nebeneinander in dieselben Listen.</summary>
    private static readonly Lock Writing = new();

    /// <summary>Auch gelesen wird unter der Sperre: Eine offene Datei lässt sich unter Windows nicht ersetzen.</summary>
    public Result<ImmutableArray<T>> Read() =>
        Locked(() => _file.ReadOr([]).Map(items => items.ToImmutableArray()));

    public Result<ImmutableArray<T>> Update(Func<ImmutableArray<T>, IEnumerable<T>> change) =>
        Locked(() => Read().Then(items => _file.Write([.. change(items)]).Map(saved => saved.ToImmutableArray())));

    private static Result<ImmutableArray<T>> Locked(Func<Result<ImmutableArray<T>>> update)
    {
        lock (Writing)
        {
            return update();
        }
    }
}
