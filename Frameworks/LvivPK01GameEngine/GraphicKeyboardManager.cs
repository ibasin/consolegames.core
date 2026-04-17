using Raylib_cs;

namespace LvivPK01GameEngine;

public class GraphicKeyboardManager
{
    #region Methods
    public KeyboardKey PeekKey()
    {
        if (!KeyBuffer.Any()) return KeyboardKey.Null;
        return KeyBuffer.First();
    }
    public KeyboardKey ReadKey()
    {
        var key = PeekKey();
        if (key != KeyboardKey.Null) KeyBuffer.RemoveAt(0);
        return key;
    }
    public int ClearBuffer()
    {
        var counter = 0;
        while (GraphicGame.KeyboardManager.ReadKey() != KeyboardKey.Null)
        {
            counter++;
        }
        return counter;
    }
    #endregion

    #region Overrides
    public virtual void Update()
    {
        //we can read up to 10 keys per iteration
        for (var i = 0; i < 10; i++)
        {
            var key = (KeyboardKey)Raylib.GetKeyPressed();
            if (key != KeyboardKey.Null)
            {
                if (key == PauseButton) WaitForUnpause();
                else KeyBuffer.Insert(0, key);
            }
        }
    }
    protected virtual void WaitForUnpause()
    {
        var key = KeyboardKey.Null;
        while (key != KeyboardKey.Backspace)
        {
            Raylib.PollInputEvents();
            if (Raylib.WindowShouldClose()) throw new GameOverException();
            key = (KeyboardKey)Raylib.GetKeyPressed();
        }
    }
    #endregion

    #region Properties
    protected List<KeyboardKey> KeyBuffer { get; } = new ();
    public KeyboardKey PauseButton { get; set; } = KeyboardKey.Backspace;
    #endregion
}