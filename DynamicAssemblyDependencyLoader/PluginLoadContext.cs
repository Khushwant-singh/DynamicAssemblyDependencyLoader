using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

public class PluginLoadContext : AssemblyLoadContext
{
    private readonly string _primaryPath;
    private readonly string _fallbackPath;

    public PluginLoadContext(string primaryPath, string fallbackPath)
        : base(isCollectible: true)
    {
        _primaryPath = primaryPath;
        _fallbackPath = fallbackPath;
    }

    public Assembly? LoadAssemblyByName(string assemblySimpleName)
    {
        AssemblyName name = new AssemblyName(assemblySimpleName);
        return TryResolveAssembly(name);
    }

    public Assembly? OnResolving(AssemblyLoadContext context, AssemblyName name)
        => TryResolveAssembly(name);

    protected override Assembly? Load(AssemblyName name)
        => TryResolveAssembly(name);

    private Assembly? TryResolveAssembly(AssemblyName name)
    {
        string dllName = name.Name + ".dll";

        // 1. Check primary
        string primaryDll = Path.Combine(_primaryPath, dllName);
        if (File.Exists(primaryDll))
        {
            Console.WriteLine($"[Load] {dllName} from primary path");
            return LoadFromAssemblyPath(primaryDll);
        }

        // 2. Check fallback
        string fallbackDll = Path.Combine(_fallbackPath, dllName);
        if (File.Exists(fallbackDll))
        {
            Console.WriteLine($"[Load] {dllName} from fallback path");
            return LoadFromAssemblyPath(fallbackDll);
        }

        if (!IsFrameworkAssembly(name))
            Console.WriteLine($"[Load Failed] {dllName}");
        return null;
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        if (IsSystemNativeDll(unmanagedDllName))
        {
            // Return IntPtr.Zero to let the default runtime handle system native DLLs
            return IntPtr.Zero;
        }

        string nativeDll = unmanagedDllName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
            ? unmanagedDllName
            : unmanagedDllName + ".dll";

        string primary = Path.Combine(_primaryPath, nativeDll);
        if (File.Exists(primary))
            return LoadUnmanagedDllFromPath(primary);

        string fallback = Path.Combine(_fallbackPath, nativeDll);
        if (File.Exists(fallback))
            return LoadUnmanagedDllFromPath(fallback);

        return base.LoadUnmanagedDll(unmanagedDllName);
    }

    private static bool IsFrameworkAssembly(AssemblyName name)
    {
        string n = name.Name ?? "";
        return n.StartsWith("System.", StringComparison.OrdinalIgnoreCase)
            || n.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase)
            || n.Equals("System", StringComparison.OrdinalIgnoreCase)
            || n.Equals("netstandard", StringComparison.OrdinalIgnoreCase)
            || n.Equals("mscorlib", StringComparison.OrdinalIgnoreCase);
    }
    private static bool IsSystemNativeDll(string dllName)
    {
        string name = dllName.ToLowerInvariant();

        // Common Windows system DLLs - add more as needed
        string[] systemDlls = new[]
        {
        "kernel32.dll",
        "user32.dll",
        "gdi32.dll",
        "advapi32.dll",
        "msvcrt.dll",
        "ucrtbase.dll",
        "ntdll.dll",
        "shell32.dll",
        "ole32.dll",
        "ws2_32.dll",
        "bcrypt.dll"
    };

        foreach (var sysDll in systemDlls)
        {
            if (name == sysDll)
                return true;
        }

        // You can add logic to exclude any other platform-specific or system DLLs here.

        return false;
    }
}
