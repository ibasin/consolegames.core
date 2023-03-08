using LvivPK01GameEngine;

namespace Snake
{
    public class SnakeGame : Game
    {
        #region Constructors
        public SnakeGame()
        {
            Current = this;
            Snake = new Snake();
            Rabbit = Rabbit.CreateAtRandomLocation();

            GameObjects.Add(new ScoreKeeper());
            GameObjects.Add(Snake);
            IterationSleep = 150;
        }
        #endregion

        #region Overrides
        public override string Name => "Snake";
        #endregion

        #region Properties
        public static SnakeGame? Current { get; protected set; }
        public static int Score { get; set; }
        public Snake Snake { get; }
        public Rabbit Rabbit { get; set; }
        #endregion
    }
}
