using LvivPK01GameEngine;

namespace FlappyBird;

public class FlappyBirdGame : ConsoleGame<FlappyBirdGame>
{
    #region constructors
    public FlappyBirdGame() : base("Flappy Bird")
    {
        Bird = new Bird(new Point(Console.WindowWidth / 19 - 16 / 4, Console.WindowHeight - 13));
        GameObjects.Add(Bird);

        GameObjects.Add(new BarrierGenerator());
        Score = new Score();
        GameObjects.Add(Score);
    }
    #endregion

    #region properties
    public Bird Bird { get; }
    public Score Score { get; }
    #endregion
}