using ArchUnitNET.Domain;
using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CredentialCleaner.Architecture.Tests;

/// <summary>Prüft die Abhängigkeitsrichtung der sechs Pakete.</summary>
public sealed class PackageDependencyTests
{
    private const string AppDirectoryKey = "AppDirectory";
    private const string AssemblyPattern = "CredentialCleaner.*.dll";
    private const string NamespacePrefix = @"^CredentialCleaner\.";
    private const string NamespaceSuffix = @"(\..+)?$";

    private const string Domain = "Domain";
    private const string Analysis = "Analysis";
    private const string Application = "Application";
    private const string Windows = "Windows";
    private const string Storage = "Storage";
    private const string App = "App";

    private static readonly string[] AllPackages = [Domain, Analysis, Application, Windows, Storage, App];

    private static readonly ArchUnitNET.Domain.Architecture Packages =
        new ArchLoader().LoadFilteredDirectory(TestMetadata.Read(AppDirectoryKey), AssemblyPattern).Build();

    /// <summary>Paket und die Pakete, die es kennen darf.</summary>
    public static TheoryData<string, string[]> AllowedDependencies => new()
    {
        { Domain, [] },
        { Analysis, [Domain] },
        { Application, [Domain, Analysis] },
        { Windows, [Domain, Application] },
        { Storage, [Domain, Application] },
    };

    [Theory]
    [MemberData(nameof(AllowedDependencies))]
    public void Package_depends_only_on_allowed_packages(string package, string[] allowed)
    {
        var forbidden = AllPackages.Except(allowed).Where(other => other != package);

        Assert.All(forbidden, other => AssertHolds(
            Types().That().Are(TypesOf(package)).Should().NotDependOnAny(TypesOf(other))));
    }

    [Fact]
    public void Every_package_is_loaded() =>
        Assert.All(AllPackages, package => Assert.NotEmpty(TypesOf(package).GetObjects(Packages)));

    private static GivenTypesConjunction TypesOf(string package) =>
        Types().That().ResideInNamespaceMatching(NamespacePrefix + package + NamespaceSuffix);

    private static void AssertHolds(TypesShouldConjunction rule) =>
        Assert.Empty(rule.Evaluate(Packages).Where(result => !result.Passed).Select(result => result.Description));
}
