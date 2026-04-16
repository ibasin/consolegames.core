using LvivPK01GameEngine;

namespace SpaceInvaders3
{
    public class SpaceInvadersGame : GraphicGame
    {
        #region Constructors
        public SpaceInvadersGame()
        {
            Current = this;

            Console.OutputEncoding = System.Text.Encoding.Unicode;

            var playerShip = new PlayerShip(Point.Zero);
            playerShip.Location = new Point(Console.WindowWidth / 2 - playerShip.Body.Size.X / 2, Console.WindowHeight - playerShip.Body.Size.Y - 2);
            GameObjects.Add(playerShip);

            var enemySpawner = new EnemySpawner();
            GameObjects.Add(enemySpawner);

            var scoreKeeper = new ScoreKeeper();
            GameObjects.Add(scoreKeeper);

            //IterationSleep = 250;
        }
        #endregion

        #region Overrides
        public override string Name => "Space Invaders";
        #endregion

        #region Properties
        public static SpaceInvadersGame? Current { get; private set; }
        #endregion
    }
}
