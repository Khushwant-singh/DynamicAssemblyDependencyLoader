using DynamicAssemblyDependencyLoader;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

class Program
{

    //Assembly A has been loaded
    //Assembly B has reference of Assembly A. It will use already loaded assembly
    //Assembly C is not loased but it is being being reffered by Assembly B. So when assembly B calls Assembly C, the Resolving event will be called, which will load the Assembly C.
    static void Main()
    {
        string localPluginDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DynamicAssemblyDependencyLoader", "Plugins");
        /*
        string fallbackPluginDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "DynamicAssemblyDependencyLoader", "Plugins");
        */
        string fallbackPluginDir = AppContext.BaseDirectory;
        Directory.CreateDirectory(localPluginDir);

        var context = new PluginLoadContext(localPluginDir, fallbackPluginDir);
        context.Resolving += context.OnResolving;
        
        
        // Load AssemblyA explicitly
        Assembly assemblyA = context.LoadAssemblyByName("AssemblyA");
        if (assemblyA == null)
        {
            Console.WriteLine("AssemblyA.dll not found in either location.");
            return;
        }
        

        // Load AssemblyB explicitly
        Assembly assemblyB = context.LoadAssemblyByName("AssemblyB");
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

class PluginLoadContext2 : AssemblyLoadContext
{
    private readonly string primaryPath;
    private readonly string fallbackPath;

    public PluginLoadContext2(string primaryPath, string fallbackPath)
        : base(isCollectible: false)
    {
        this.primaryPath = primaryPath;
        this.fallbackPath = fallbackPath;
    }
    public Assembly? OnResolving(AssemblyLoadContext context, AssemblyName name)
    {
        Console.WriteLine($"[Resolving] Attempting to resolve: {name.Name}");
        return LoadAssemblyByName(name.Name);
    }

    protected override Assembly Load(AssemblyName assemblyName)
    {
        // Let Resolving event handle
        return null;
    }

    public Assembly LoadAssemblyByName(string assemblyName)
    {
        string dllName = assemblyName + ".dll";
        Console.WriteLine("try to load " + dllName);
        string localPath = Path.Combine(primaryPath, dllName);
        if (File.Exists(localPath))
        {
            Console.WriteLine($"Loading {dllName} from LocalAppData: {localPath}");
            return LoadFromAssemblyPath(localPath);
        }

        string fallback = Path.Combine(fallbackPath, dllName);
        if (File.Exists(fallback))
        {
            Console.WriteLine($"Loading {dllName} from Baselocation: {fallback}");
            return LoadFromAssemblyPath(fallback);
        }

        Console.WriteLine($"Could not find {dllName} in LocalAppData or Baselocation.");
        return null;
    }
}