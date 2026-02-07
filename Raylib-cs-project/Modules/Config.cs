using Raylib_cs;

namespace Raylib_cs_project.Modules;

public static class Config
{
    public static int FpsNumber
    {
        get;
        set
        {
            Raylib.SetTargetFPS(value);
            field = value;
        }
    }
    public static bool ShowFps { get; set; } = true;
    public static bool WindowDarkMode { get; set; } = true;
    public static float Scale { get; set; } = 2.0f;
}
