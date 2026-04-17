using LvivPK01GameEngine;

namespace Snake;

public class SnakeGame : ConsoleGame<SnakeGame>
{
    #region Constructors
    public SnakeGame() : base("Snake")
    {
        Snake = new Snake();
        Rabbit = Rabbit.CreateAtRandomLocation();

        GameObjects.Add(new ScoreKeeper());
        GameObjects.Add(Snake);
        IterationSleep = 150;
    }
    #endregion

    #region Properties
    public static int Score { get; set; }
    public Snake Snake { get; }
    public Rabbit Rabbit { get; set; }
    #endregion
}