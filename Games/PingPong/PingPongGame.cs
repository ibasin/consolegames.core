using LvivPK01GameEngine;

namespace PingPong;

public class PingPongGame : ConsoleGame<PingPongGame>
{
    #region Constructors
    public PingPongGame() : base("Ping Pong")
    {
        GameObjects.Add(new ScoreKeeper());
        GameObjects.Add(new LeftPaddle(5));
        GameObjects.Add(new RightPaddle(5));
        GameObjects.Add(new Ball());
        IterationSleep = 75;
    }
    #endregion

    #region Properties
    public static int LeftScore { get; set; }
    public static int RightScore { get; set; }
    #endregion
}