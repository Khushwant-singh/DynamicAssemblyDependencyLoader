using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

class Program
{
    static void Main()
    {
        string localPluginDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DynamicAssemblyDependencyLoader", "Plugins");

        string fallbackPluginDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "DynamicAssemblyDependencyLoader", "Plugins");
        fallbackPluginDir = AppContext.BaseDirectory;

        Directory.CreateDirectory(localPluginDir);

        var context = new PluginLoadContext(localPluginDir, fallbackPluginDir);

        context.Resolving += (ctx, assemblyName) =>
        {
            Console.WriteLine($"Resolving event: {assemblyName.Name}");
            return context.TryLoadFromPaths(assemblyName.Name);
        };

        // Load AssemblyA explicitly
        Assembly assemblyA = context.TryLoadFromPaths("AssemblyA");
        if (assemblyA == null)
        {
            Console.WriteLine("AssemblyA.dll not found in either location.");
            return;
        }

        // Load AssemblyB explicitly
        Assembly assemblyB = context.TryLoadFromPaths("AssemblyB");
        if (assemblyB == null)
        {
            Console.WriteLine("AssemblyB.dll not found in either location.");
            return;
        }

        // Invoke AssemblyB.ClassB.Execute
        var bType = assemblyB.GetType("AssemblyB.ClassB");
        var bInstance = Activator.CreateInstance(bType);
        bType.GetMethod("Execute")?.Invoke(bInstance, null);
    }
}

class PluginLoadContext : AssemblyLoadContext
{
    private readonly string primaryPath;
    private readonly string fallbackPath;

    public PluginLoadContext(string primaryPath, string fallbackPath)
        : base(isCollectible: false)
    {
        this.primaryPath = primaryPath;
        this.fallbackPath = fallbackPath;
    }

    protected override Assembly Load(AssemblyName assemblyName)
    {
        // Let Resolving event handle
        return null;
    }

    public Assembly TryLoadFromPaths(string assemblyName)
    {
        string dllName = assemblyName + ".dll";

        string localPath = Path.Combine(primaryPath, dllName);
        if (File.Exists(localPath))
        {
            Console.WriteLine($"Loading {dllName} from LocalAppData: {localPath}");
            return LoadFromAssemblyPath(localPath);
        }

        string fallback = Path.Combine(fallbackPath, dllName);
        if (File.Exists(fallback))
        {
            Console.WriteLine($"Loading {dllName} from ProgramFiles: {fallback}");
            return LoadFromAssemblyPath(fallback);
        }

        Console.WriteLine($"Could not find {dllName} in LocalAppData or ProgramFiles.");
        return null;
    }
}