namespace LvivPK01GameEngine;

public abstract class ConsoleGame<TGame> : Game where TGame : ConsoleGame<TGame>
{
    #region Constructors
    protected ConsoleGame(string name) : base(name) { }
    #endregion

    #region Overrides
    public override int WindowWidth => Console.WindowWidth;
    public override int WindowHeight => Console.WindowHeight;
    #endregion

    #region Properties
    public static TGame Current => (TGame)CurrentInternal;
    #endregion
}