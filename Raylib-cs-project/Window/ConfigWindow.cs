using ImGuiNET;
using Raylib_cs_project.Modules;
using rlImGui_cs;

namespace Raylib_cs_project.Window;

public class ConfigWindow : BaseWindow
{
    private BoolSwitch _saveChanges;
    private BoolSwitch _cancelChanges;
    
    private int _fpsDrag;
    private bool _showFps;
    private bool _darkMode;
    private float _scale;
    
    public override void Init()
    {
        _saveChanges = new BoolSwitch(false);
        _cancelChanges = new BoolSwitch(false);
        ResetValues();
    }

    private void ResetValues()
    {
        _saveChanges.Reset();
        _cancelChanges.Reset();
        _fpsDrag = Config.FpsNumber;
        _showFps = Config.ShowFps;
        _darkMode = Config.WindowDarkMode;
        _scale = Config.Scale;
    }
    
    public override void Update()
    {
        if (_saveChanges.GetState())
        {
            Config.FpsNumber = _fpsDrag;
            Config.ShowFps = _showFps;
            Config.WindowDarkMode = _darkMode;
            Config.Scale = _scale;
            _saveChanges.Reset();
        }

        if (_cancelChanges.GetState())
            ResetValues();
        
    }
    
    public override void Draw()
    {
        if (ImGui.Begin("Config window", ref Open))
        {
            ImGui.SetWindowFontScale(Config.Scale);
            ImGui.SliderInt("FPS", ref _fpsDrag,20,2000);
            ImGui.Checkbox("Show FPS", ref _showFps);
            ImGui.Checkbox("Dark Mode", ref _darkMode);
            ImGui.SliderFloat("Scale", ref _scale, 0.1f, 5);
            
            _saveChanges.Update(ImGui.Button("Save Changes"));
            ImGui.SameLine();
            _cancelChanges.Update(ImGui.Button("Cancel Changes"));
            
        }
        ImGui.End();
    }
    
    public override void Dispose()
    {
        
    }
}