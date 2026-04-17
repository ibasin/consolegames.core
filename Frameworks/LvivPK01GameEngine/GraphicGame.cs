using Raylib_cs;

namespace LvivPK01GameEngine;

public abstract class GraphicGame<TGame> : Game where TGame : GraphicGame<TGame>
{
    #region Constructors
    protected GraphicGame(string name, int width, int height, Color initialBackgroundColor) : base(name)
    {
        WindowWidth = width;
        WindowHeight = height;
        Raylib.InitWindow(width, height, name);
        Raylib.ClearBackground(initialBackgroundColor);
    }
    #endregion

    #region Overrides
    public override void Dispose()
    {
        Raylib.CloseWindow();
    }
    public override int WindowWidth { get; }
    public override int WindowHeight { get; }
    #endregion

    #region Properties
    public static TGame Current => (TGame)CurrentInternal;
    #endregion
}