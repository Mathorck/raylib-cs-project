using Raylib_cs_project.Window;
using rlImGui_cs;

namespace Raylib_cs_project.Modules;

public static class WindowManager
{
    private static readonly Dictionary<string,BaseWindow> BaseWindows = new();

    /// <summary>
    /// Init the window manager
    /// </summary>
    public static void Init()
    {
        rlImGui.Setup(true);
    }
    
    /// <summary>
    /// Add a window to the WindowManager
    /// </summary>
    /// <param name="window">Window</param>
    /// <param name="windowName">Window id</param>
    public static void AddWindow(BaseWindow window, string windowName)
    {
        if (BaseWindows.ContainsKey(windowName))
        {
            Logger.Warning(windowName + " already exists replacing for this one");
            RemoveWindow(windowName);
        }
        
        BaseWindows[windowName] = window;
        BaseWindows[windowName].Init();
        Logger.Info(windowName + " added");
    }

    public static void UpdateWindows()
    {
        foreach (var window in BaseWindows.Values)
            window.Update();
    }

    public static void DrawWindows()
    {
        rlImGui.Begin();
        foreach (var window in BaseWindows.Values)
            window.Draw();
        rlImGui.End();
    }

    public static void CloseWindow(string windowName)
    {
        if (BaseWindows.TryGetValue(windowName, out var window))
            window.Open = false;
    }

    public static void CloseWindows()
    {
        foreach (var window in BaseWindows.Values)
            window.Open = false;
    }

    public static void OpenWindow(string windowName)
    {
        if (BaseWindows.TryGetValue(windowName, out var window))
            window.Open = true;
    }

    public static void OpenWindows()
    {
        foreach (var window in BaseWindows.Values)
            window.Open = true;
    }

    public static void RemoveWindow(string windowName)
    {
        BaseWindows[windowName].Dispose();
        BaseWindows.Remove(windowName);
        Logger.Info(windowName + " was removed");
    }

    public static void Dispose()
    {
        foreach (var window in BaseWindows.Values)
            window.Dispose();
        rlImGui.Shutdown();
    }
}