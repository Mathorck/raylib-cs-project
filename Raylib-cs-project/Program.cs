using ImGuiNET;
using Raylib_cs_project.Utils;
using Raylib_cs;
using rlImGui_cs;

namespace Raylib_cs_project;

class Program
{
    public static bool ProgramShouldClose = false;
    
    private static float tickTimer = 0;
    
    static void Main(string[] args)
    {
        Raylib.InitWindow(Raylib.GetScreenHeight(), Raylib.GetScreenHeight(), "Raylib");
        Raylib.ToggleFullscreen();
        rlImGui.Setup(true, true);
        Config.FpsNumber = 120;

        while (!ProgramShouldClose)
        {
            TickManager.DeltaTime = Raylib.GetFrameTime();
            ProgramShouldClose = Raylib.WindowShouldClose() && !Raylib.IsKeyPressed(KeyboardKey.Escape);
            
            Raylib.BeginDrawing();
            Draw();
            Raylib.EndDrawing();

            while (TickManager.ShouldUpdate())
            {
                Update();
            }
        }
        
        
        Raylib.CloseWindow();
    }

    static void Update()
    {
        
    }

    static void Draw()
    {
        Raylib.ClearBackground(Color.RayWhite);
        if (Config.ShowFps)
            Raylib.DrawFPS(10,10);

        rlImGui.Begin();
        ImGui.ShowDemoWindow();
        if (ImGui.Begin("Simple Window"))
        {
            ImGui.SetWindowFontScale(2);
            ImGui.TextUnformatted("Icon text " + IconFonts.FontAwesome6.Book);
        }
        ImGui.End();
        rlImGui.End();
        
        
    }
}