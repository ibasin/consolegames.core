namespace LvivPK01GameEngine;

// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class ConsoleKeyboardManager
{
    #region Methods
    public ConsoleKeyInfo? PeekKey()
    {
        if (!KeyBuffer.Any()) return null;
        return KeyBuffer.First();
    }
    public ConsoleKeyInfo? ReadKey()
    {
        var key = PeekKey();
        if (key != null) KeyBuffer.RemoveAt(0);
        return key;
    }
    public int ClearBuffer()
    {
        var counter = 0;
        while (ConsoleGame.KeyboardManager.ReadKey() != null)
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
        for(var i = 0; i < 10; i++)
        {
            if (Console.KeyAvailable) 
            {
                var keyInfo = Console.ReadKey(true);
                    
                if (keyInfo.Key == PauseButton) WaitForUnpause();
                else KeyBuffer.Insert(0, keyInfo);
            }
        }
    }
    protected virtual void WaitForUnpause()
    {
        while(true)
        {
            var keyInfo = Console.ReadKey(true);
            if (keyInfo.Key == PauseButton) break;
            Thread.Sleep(50);
        }
    }
    #endregion

    #region Properties
    protected List<ConsoleKeyInfo> KeyBuffer { get; } = new();
    public ConsoleKey PauseButton { get; set; } = ConsoleKey.Backspace;
    #endregion
}

//public class GraphicKeyboardManager : GameObject
//{
//    #region Properties
//    protected List<ConsoleKeyInfo> KeyBuffer { get; } = new List<ConsoleKeyInfo>();
//    public ConsoleKey PauseButton { get; set; } = ConsoleKey.Backspace;
//    #endregion
//}