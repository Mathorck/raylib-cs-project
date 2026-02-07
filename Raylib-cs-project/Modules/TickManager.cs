namespace Raylib_cs_project.Modules;

public static class TickManager
{
    public static float DeltaTime
    {
        get => field;
        set
        {
            _tickTime += value;
            field = value;
        }
    } = 0f;

    public static float TickSpeed
    {
        get;
        set
        {
            field = value;
            _logicTickSpeed = 1f / value;
        }
    } = 20f;

    private static float _tickTime = 0f;
    private static float _logicTickSpeed = 1f / TickSpeed;


    public static bool ShouldUpdate()
    {
        if (_tickTime > _logicTickSpeed)
        {
            _tickTime -= _logicTickSpeed;
            return true;
        }
        return false;
    }

}