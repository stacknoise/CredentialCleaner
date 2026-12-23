using System.Xml.Linq;
using CredentialCleaner.App.ViewModels;

namespace CredentialCleaner.App.Tests;

/// <summary>Die echten Texte. Ein fehlender Schlüssel lässt den Test scheitern.</summary>
internal sealed class ResourceFileTexts : ITexts
{
    private const string File = "src/CredentialCleaner.App/Strings/de-DE/Resources.resw";
    private const string Element = "data";
    private const string NameAttribute = "name";
    private const string ValueElement = "value";

    private static readonly Dictionary<string, string> Texts = XDocument.Load(RepositoryPath.Of(File))
        .Root!.Elements(Element)
        .ToDictionary(data => data.Attribute(NameAttribute)!.Value, data => data.Element(ValueElement)!.Value);

    public string Find(string key) => Texts[key];
}
