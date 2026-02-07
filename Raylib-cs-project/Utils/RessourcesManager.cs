using System.Collections;
using Raylib_cs;

namespace Raylib_cs_project.Utils;

public static class RessourcesManager
{
    private static readonly Dictionary<string, Texture2D> Textures = new();
    private static readonly Dictionary<string, Font> Fonts = new();

    public static void Load<T>(string path, string name)
    {
        Logger.Info($"Loading texture {path} with name {name}");
        if (!File.Exists(path))
        {
            Logger.Error($"File {path} don't exist");
            return;
        }
        
        try
        {
            if (typeof(T) == typeof(Texture2D))
            {
                Textures[name] = Raylib.LoadTexture(path);
            }
            else if (typeof(T) == typeof(Font))
            {
                Fonts[name] = Raylib.LoadFont(path);
            }
            else
            {
                Logger.Error($"Cannot load texture {path} with name {name} as type {typeof(T)}");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Cannot load texture {path} with name {name} as type {typeof(T)}", ex);
        }
    }

    public static void Unload<T>(string name)
    {
        Logger.Info($"Unloading texture {name}");
        try 
        {
            if (typeof(T) == typeof(Texture2D))
            {
                Raylib.UnloadTexture(Textures[name]);
            }
            else if (typeof(T) == typeof(Font))
            {
                Raylib.UnloadFont(Fonts[name]);
            }
            else
            {
                Logger.Error($"Cannot unload texture {name} as type {typeof(T)}");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Cannot unload texture {name} as type {typeof(T)}", ex);
        }
    }
    


    public static void Dispose()
    {
        foreach (var image in Textures)
        {
            Raylib.UnloadTexture(image.Value);
        }

        foreach (var font in Fonts)
        {
            Raylib.UnloadFont(font.Value);
        }
    }

}