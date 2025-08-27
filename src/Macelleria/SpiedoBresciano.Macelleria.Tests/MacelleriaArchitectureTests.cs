using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NetArchTest.Rules;
using SpiedoBresciano.Macelleria.Facade;

namespace SpiedoBresciano.Macelleria.Tests;

[ExcludeFromCodeCoverage]
public class MacelleriaArchitectureTests
{
    [Fact]
    public void Should_MacelleriaArchitecture_BeCompliant()
    {
        var types = Types.InAssembly(typeof(MacelleriaFacadeHelper).Assembly);

        var forbiddenAssemblies = new List<string>
        {
            "SpiedoBresciano.Trattoria.Domain",
            "SpiedoBresciano.Trattoria.ReadModel",
            "SpiedoBresciano.Trattoria.Infrastructure",
            "SpiedoBresciano.Trattoria.SharedKernel",
            "SpiedoBresciano.Trattoria.Facade"
        };

        var result = types
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenAssemblies.ToArray())
            .GetResult()
            .IsSuccessful;

        Assert.True(result);
    }

    [Fact]
    public void MacelleriaProjects_Should_Have_Namespace_Prefix()
    {
        var modulePath = Path.Combine(VisualStudioProvider.TryGetSolutionDirectoryInfo().FullName, "src", "Macelleria");
        var subFolders = Directory.GetDirectories(modulePath);

        var netVersion = Environment.Version;

        var assemblies = (from folder in subFolders
            let binFolder = Path.Join(folder, "bin", "Debug", $"net{netVersion.Major}.{netVersion.Minor}")
            where Directory.Exists(binFolder)
            let files = Directory.GetFiles(binFolder)
            let folderArray = folder.Split(Path.DirectorySeparatorChar)
            select files.FirstOrDefault(f => f.EndsWith($"{folderArray[^1]}.dll"))
            into assemblyFilename
            where assemblyFilename != null && !assemblyFilename.Contains("Test")
            select Assembly.LoadFile(assemblyFilename)).ToList();

        var moduleTypes = Types.InAssemblies(assemblies)
            .That()
            .DoNotHaveNameStartingWith("<>")
            .And()
            .AreNotNested()
            .GetTypes();

        var typesWithCorrectNamespace = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("SpiedoBresciano.Macelleria")
            .And()
            .AreNotNested()
            .GetTypes();

        var moduleTypeArray = moduleTypes as Type[] ?? moduleTypes.ToArray();
        var typesWithIncorrectNamespace = moduleTypeArray.Except(typesWithCorrectNamespace).ToList();

        foreach (var type in typesWithIncorrectNamespace)
        {
            if (type.Namespace != null)
                Assert.Fail($"Namespace violation detected: {type.FullName} in assembly {type.Assembly.GetName().Name} should start with 'SpiedoBresciano.Macelleria' but is in namespace '{type.Namespace}'");
        }
    }

    private static class VisualStudioProvider
    {
        public static DirectoryInfo TryGetSolutionDirectoryInfo(string? currentPath = null)
        {
            var directory = new DirectoryInfo(currentPath ?? Directory.GetCurrentDirectory());
            while (directory != null && !directory.GetFiles("*.sln").Any())
            {
                directory = directory.Parent;
            }

            return directory!;
        }
    }
}
