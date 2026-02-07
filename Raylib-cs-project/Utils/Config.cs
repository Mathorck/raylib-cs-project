using Raylib_cs;

namespace Raylib_cs_project.Utils;

public static class Config
{
    public static int FpsNumber
    {
        get => field;
        set
        {
            Raylib.SetTargetFPS(value);
            field = value;
        }
    }

    public static bool ShowFps { get; set; } = true;
}