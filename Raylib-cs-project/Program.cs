using ImGuiNET;
using Raylib_cs_project.Modules;
using Raylib_cs_project.Window;
using Raylib_cs;
using rlImGui_cs;

namespace Raylib_cs_project;

class Program
{
    public static bool ProgramShouldClose = false;
    
    private static void Main(string[] args)
    {
        Raylib.InitWindow(Raylib.GetScreenHeight(), Raylib.GetScreenHeight(), "Raylib");
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.FullscreenMode);
        Raylib.ToggleFullscreen();
        Config.FpsNumber = 120;
        
        WindowManager.Init();
        WindowManager.AddWindow(new ConfigWindow(), "config");
        WindowManager.AddWindow(new MainWindow(), "main");

        while (!ProgramShouldClose)
        {
            TickManager.DeltaTime = Raylib.GetFrameTime();
            ProgramShouldClose = Raylib.WindowShouldClose() && !Raylib.IsKeyDown(KeyboardKey.Escape);
            
            Raylib.BeginDrawing();
            Draw();
            Raylib.EndDrawing();

            while (TickManager.ShouldUpdate())
            {
                Update();
            }
        }
        WindowManager.Dispose();
        RessourcesManager.Dispose();
        Raylib.CloseWindow();
    }

    private static void Update()
    {
        WindowManager.UpdateWindows();
    }

    private static void Draw()
    {
        Raylib.ClearBackground(Color.RayWhite);
        
        WindowManager.DrawWindows();
        
        if (Config.ShowFps)
            Raylib.DrawFPS(10,10);
    }
}