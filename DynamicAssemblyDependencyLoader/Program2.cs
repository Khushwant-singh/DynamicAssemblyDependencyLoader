using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace DynamicAssemblyDependencyLoader
{
    class Program2
    {
        static void Main1(string[] args)
        {
            string pluginDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DynamicAssemblyDependencyLoader", "Plugins");

            Directory.CreateDirectory(pluginDir);

            string assemblyAPath = Path.Combine(pluginDir, "AssemblyA.dll");
            string assemblyBPath = Path.Combine(AppContext.BaseDirectory, "AssemblyB.dll");

            Console.WriteLine("Looking for AssemblyA at: " + assemblyAPath);
            if (!File.Exists(assemblyAPath))
            {
                Console.WriteLine("AssemblyA not found at: " + assemblyAPath);
                return;
            }

            var context = new PluginLoadContext(pluginDir);
            Assembly assemblyA = context.LoadFromAssemblyName(new AssemblyName("AssemblyA"));
            // Assembly assemblyB = Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "AssemblyB.dll"));


            Assembly assemblyB = context.LoadFromAssemblyPath(assemblyBPath);

            Type bType = assemblyB.GetType("AssemblyB.ClassB");
            object bInstance = Activator.CreateInstance(bType);
            bType.GetMethod("Execute")?.Invoke(bInstance, null);

            Console.WriteLine("Done. Press any key to exit.");
            Console.ReadKey();
        }
    }

    class PluginLoadContext : AssemblyLoadContext
    {
        private string pluginPath;

        public PluginLoadContext(string pluginPath)
        {
            this.pluginPath = pluginPath;
        }

        protected override Assembly Load(AssemblyName assemblyName)
        {
            string assemblyPath = Path.Combine(pluginPath, assemblyName.Name + ".dll");
            if (File.Exists(assemblyPath))
            {
                return LoadFromAssemblyPath(assemblyPath);
            }
            return null;
        }
    }
}
