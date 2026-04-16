using LvivPK01GameEngine;

namespace FlappyBird
{
    public class FlappyBirdGame : ConsoleGame
    {
        #region constructors
        public FlappyBirdGame() : base("Flappy Bird")
        {
            Current = this;
            
            Bird = new Bird(new Point(Console.WindowWidth / 19 - 16 / 4, Console.WindowHeight - 13));
            GameObjects.Add(Bird);

            GameObjects.Add(new BarrierGenerator());
            Score = new Score();
            GameObjects.Add(Score);
        }
        #endregion

        #region properties
        public static FlappyBirdGame? Current { get; private set; }
        public Bird Bird { get; }
        public Score Score { get; }
        #endregion
    }
}

