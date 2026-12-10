using System.Reflection;
using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests;

public class PackageContractTests
{
    private static readonly Assembly LibraryAssembly = typeof(StringExtension).Assembly;

    [Fact]
    public void All_public_types_live_under_the_root_namespace()
    {
        var outsideRoot = LibraryAssembly.GetExportedTypes()
            .Where(type => type.Namespace is null
                || !(type.Namespace == "RodrigoPRO.Utilities" || type.Namespace.StartsWith("RodrigoPRO.Utilities.", StringComparison.Ordinal)))
            .Select(type => type.FullName)
            .ToList();

        Assert.Empty(outsideRoot);
    }

    [Fact]
    public void No_public_type_uses_the_legacy_namespace()
    {
        var legacy = LibraryAssembly.GetExportedTypes()
            .Where(type => type.Namespace is not null
                && (type.Namespace == "Utilities" || type.Namespace.StartsWith("Utilities.", StringComparison.Ordinal)));

        Assert.Empty(legacy);
    }

    [Fact]
    public void Assembly_targets_a_supported_runtime()
    {
        var framework = LibraryAssembly.GetCustomAttribute<System.Runtime.Versioning.TargetFrameworkAttribute>();

        Assert.NotNull(framework);
        Assert.Equal(".NETCoreApp,Version=v10.0", framework.FrameworkName);
    }
}
