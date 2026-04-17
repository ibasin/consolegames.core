namespace LvivPK01GameEngine;

public abstract class Game : IDisposable
{
    #region Constructors
    protected Game(string name)
    {
        Name = name;
        CurrentInternal = this;
    }
    #endregion

    #region IDisposable
    public virtual void Dispose()
    {
        //do nothing
    }
    #endregion

    #region Properties
    public static Random Rnd { get; set; } = new();
    public static ConsoleKeyboardManager KeyboardManager { get; } = new();

    public List<GameObject> GameObjects { get; set; } = new();
    protected int IterationSleep { get; set; }

    public string Name { get; }

    public abstract int WindowWidth { get; }
    public abstract int WindowHeight { get; }

    public static Game CurrentInternal { get; private set; } = null!;
    #endregion

}