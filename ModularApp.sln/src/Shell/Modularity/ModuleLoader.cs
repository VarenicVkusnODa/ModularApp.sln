using System.Reflection;
using System.Runtime.Loader;
using Core.Contracts.Modularity;
namespace Shell.Modularity;
public sealed record ScreenEntry(string Id, string Title, Func<System.Windows.FrameworkElement> Factory);
public sealed class ModuleLoader : IDisposable
{
    readonly string folder;
    readonly List<AssemblyLoadContext> contexts = new();
    public ModuleLoader(string path) => folder = path;
    public List<ScreenEntry> Load()
    {
        var result = new List<ScreenEntry>();
        if (!Directory.Exists(folder)) return result;
        foreach (var file in Directory.GetFiles(folder, "*.Module.dll"))
        {
            try
            {
                var context = new ModuleContext(file);
                contexts.Add(context);
                var assembly = context.LoadFromAssemblyPath(Path.GetFullPath(file));
                foreach (var type in assembly.GetTypes().Where(t => !t.IsAbstract && typeof(IAppModule).IsAssignableFrom(t))
                    .OrderBy(t => t.FullName))
                {
                    var module = (IAppModule)Activator.CreateInstance(type)!;
                    if (module.ContractVersion.Major != 1) continue;
                    module.RegisterUi(new Registry(result));
                }
            }
            catch { }
        }
        return result;
    }
    public void Dispose() { foreach (var context in contexts) context.Unload(); }
    sealed class Registry(List<ScreenEntry> screens) : IAppUiRegistry
    {
        public void RegisterScreen(string id, string title, Func<System.Windows.FrameworkElement> factory)
        {
            if (screens.Any(s => s.Id == id)) throw new InvalidOperationException("Duplicate screen id: " + id);
            screens.Add(new(id, title, factory));
        }
    }
    sealed class ModuleContext(string path) : AssemblyLoadContext(Path.GetFileNameWithoutExtension(path), true)
    {
        protected override Assembly? Load(AssemblyName name)
        {
            if (name.Name == typeof(IAppModule).Assembly.GetName().Name) return typeof(IAppModule).Assembly;
            var candidate = Path.Combine(Path.GetDirectoryName(path)!, name.Name + ".dll");
            return File.Exists(candidate) ? LoadFromAssemblyPath(candidate) : null;
        }
    }
}
