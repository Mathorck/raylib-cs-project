using Raylib_cs;

namespace Raylib_cs_project.Window;

public abstract class BaseWindow
{
    public bool Open = false;

    public abstract void Init();
    public abstract void Draw();
    public abstract void Update();
    public abstract void Dispose();

    protected class BoolSwitch(bool state)
    {
        private bool _state = state;

        public void Update(bool b)
        {
            if (b) _state = b;
        }

        public void Reset() => _state = false;
        
        public bool GetState() => _state;
        
    }
}