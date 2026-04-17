using LvivPK01GameEngine;

namespace Tetris;

public class TetrisGame : ConsoleGame<TetrisGame>
{
    #region Constructors
    public TetrisGame() : base("Tetris")
    {
        IterationSleep = 100;

        //Block sprite
        Block = new SpriteBlock();
        BlockLocation = new Point((Current.WindowWidth - Width) / 2, 0);

        //Bottom sprite
        Bottom = new ConsoleSprite();
        var bottomY = Current.WindowHeight - 1;
        for (var x = (Current.WindowWidth - Width) / 2; x <= (Current.WindowWidth + Width) / 2; x++)
        {
            Bottom.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(x, bottomY), 'X', ConsoleColor.Black));
        }
        ConsolePrimitives.DrawHorizontalLine(bottomY, (Current.WindowWidth - Width) / 2 - 1, (Current.WindowWidth + Width) / 2 + 1, 'O', ConsoleColor.Gray, ConsoleColor.Gray);

        //LeftWall
        LeftWall = new ConsoleSprite();
        for(var y = 0; y < bottomY; y++)
        {
            LeftWall.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point((Current.WindowWidth - Width) / 2 - 1, y), 'X', ConsoleColor.Black));
        }
        ConsolePrimitives.DrawVerticalLine((Current.WindowWidth - Width) / 2 - 1, 0, bottomY, ' ', ConsoleColor.Gray, ConsoleColor.Gray);

        //Right Wall
        RightWall = new ConsoleSprite();
        for (var y = 0; y < bottomY; y++)
        {
            RightWall.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point((Current.WindowWidth + Width) / 2 + 1, y), 'X', ConsoleColor.Black));
        }
        ConsolePrimitives.DrawVerticalLine((Current.WindowWidth + Width) / 2 + 1, 0, bottomY, ' ', ConsoleColor.Gray, ConsoleColor.Gray);

        GameObjects.Add(new ScoreKeeper());
        GameObjects.Add(new FallingShape());
    }
    #endregion

    #region Properties
    public static int Score { get; set; }

    public SpriteBlock Block { get; set; }
    public Point BlockLocation { get; }

    public ConsoleSprite LeftWall { get; set; }
    public ConsoleSprite RightWall { get; set; }
    public ConsoleSprite Bottom { get; set; }
    #endregion

    #region Settings
    public const int Width = 20;
    #endregion
}