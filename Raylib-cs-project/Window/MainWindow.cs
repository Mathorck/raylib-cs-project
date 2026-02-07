using System.Numerics;
using ImGuiNET;
using Raylib_cs_project.Modules;
using Raylib_cs;
using rlImGui_cs;

namespace Raylib_cs_project.Window;

public class MainWindow : BaseWindow
{
    private RenderTexture2D _viewTexture;
    private Camera3D _camera;

    private Vector2 _renderSize;
    
    public override void Init()
    {
        _renderSize = new Vector2(1920, 1080); 
        
        _viewTexture = Raylib.LoadRenderTexture((int)_renderSize.X, (int)_renderSize.Y);

        _camera = new Camera3D
        {
            Position = new Vector3(10, 10, 10),
            Target = Vector3.Zero,
            Up = new Vector3(0, 1, 0),
            FovY = 45,
            Projection = CameraProjection.Perspective
        };
    }
    
    private void RenderRaylib()
    {
        Raylib.BeginTextureMode(_viewTexture);
        Raylib.ClearBackground(Color.SkyBlue);
        
        Raylib.DrawRectangle(10, 10, (Convert.ToInt32(_renderSize.X*0.5f)), 10, Color.DarkBlue);
        
        Raylib.BeginMode3D(_camera);
        
        
        
        Raylib.DrawCube(Vector3.Zero, 2.0f, 2.0f, 2.0f, Color.Red);
        Raylib.DrawGrid(10, 1.0f);
        Raylib.EndMode3D();
        
        Raylib.EndTextureMode();
    }

    public override void Draw()
    {
        RenderRaylib();

        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoDecoration | 
                                       ImGuiWindowFlags.NoMove | 
                                       ImGuiWindowFlags.NoResize | 
                                       ImGuiWindowFlags.NoSavedSettings | 
                                       ImGuiWindowFlags.NoBringToFrontOnFocus | 
                                       ImGuiWindowFlags.NoNavFocus;
        
        ImGui.SetNextWindowPos(Vector2.Zero);
        ImGui.SetNextWindowSize(new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()));
        
        if (ImGui.Begin("Main Window", ref Open, windowFlags))
        {
            ImGui.SetWindowFontScale(Config.Scale);
            rlImGui.ImageRenderTextureFit(_viewTexture, true);
        }
        ImGui.End();
    }

    public override void Update()
    {
        
    }

    public override void Dispose()
    {
        
    }
}