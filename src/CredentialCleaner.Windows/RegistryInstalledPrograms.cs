using System.Collections.Immutable;
using CredentialCleaner.Application;
using Microsoft.Win32;

namespace CredentialCleaner.Windows;

/// <summary>Liest die Namen der installierten Programme aus den Deinstallationsschlüsseln.</summary>
public sealed class RegistryInstalledPrograms : IInstalledPrograms
{
    private const string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
    private const string DisplayNameValue = "DisplayName";

    private static readonly (RegistryHive Hive, RegistryView View)[] Locations =
    [
        (RegistryHive.LocalMachine, RegistryView.Registry64),
        (RegistryHive.LocalMachine, RegistryView.Registry32),
        (RegistryHive.CurrentUser, RegistryView.Default),
    ];

    public ImmutableArray<string> ReadNames() =>
        [.. Locations.SelectMany(location => Read(location.Hive, location.View)).Distinct()];

    private static List<string> Read(RegistryHive hive, RegistryView view)
    {
        using var root = RegistryKey.OpenBaseKey(hive, view);
        using var uninstall = root.OpenSubKey(UninstallKey);
        return uninstall is null
            ? []
            : uninstall.GetSubKeyNames().Select(name => ReadName(uninstall, name)).OfType<string>().ToList();
    }

    private static string? ReadName(RegistryKey uninstall, string subKey)
    {
        using var program = uninstall.OpenSubKey(subKey);
        return program?.GetValue(DisplayNameValue) as string;
    }
}
