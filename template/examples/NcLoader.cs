using NacreCraft.ModLoader;
using NacreCraft.ModLoader.Api;

namespace Example;

//NcLoader reads the loader state from an entrypoint or from anywhere the loader api is referenced
public static class LoaderApiExample
{
    public static void Report()
    {
        //the side this process runs on, and where the loader reads mods from
        ModEnvironment side = NcLoader.Environment;
        string folder = NcLoader.ModsFolder;

        //the version a manifest can require as nc-loader
        string loaderVersion = NcLoader.LoaderVersion;

        //look up another mod without holding its assembly
        if (NcLoader.IsModLoaded("example-mod"))
        {
            IModContainer? container = NcLoader.GetModContainer("example-mod");
            _ = container?.Metadata.Version;
        }

        //the topological load order, dependencies first
        foreach (var id in NcLoader.GetLoadOrder())
            _ = id;

        _ = side;
        _ = folder;
        _ = loaderVersion;
    }
}
