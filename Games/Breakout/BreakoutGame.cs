using LvivPK01GameEngine;

namespace Breakout;

public class BreakoutGame : ConsoleGame<BreakoutGame>
{
    #region Constructors
    public BreakoutGame() : base("Breakout")
    {
        Paddle = new Paddle(new Point(Current.WindowWidth / 2 - Paddle.HalfWidth, Current.WindowHeight - 2));
        GameObjects.Add(Paddle);

        Ball = new Ball(new Point(Current.WindowWidth / 2, Current.WindowHeight - 3));
        GameObjects.Add(Ball);

        for (var y = 4; y <= 12; y += 4)
        {
            for (var x = 1; x+12 < Current.WindowWidth; x += 13)
            {
                var block = new Block(new Point(x, y), 3);
                GameObjects.Add(block);
            }
        }
    }
    #endregion

    #region Properties
    public Paddle Paddle { get;  }
    public Ball Ball { get; }
    #endregion
}