using LvivPK01GameEngine;

namespace DotDemo
{
    public class FlyDemoGame : Game
    {
        #region Constructors
        public FlyDemoGame()
        {
            Current = this;

            //Scorekeeper
            var scoreKeeper = new ScoreKeeper();
            GameObjects.Add(scoreKeeper);

            //Flies
            for (var i = 0; i < 50; i++)
            {
                var fly = new Fly(new Point(Console.WindowWidth / 2, Console.WindowHeight / 2));
                GameObjects.Add(fly);
            }

            //Big Insects
            var spider = new Spider(new Point(Game.Rnd.Next(0, Console.WindowWidth - 4), Game.Rnd.Next(0, Console.WindowHeight - 4)));
            GameObjects.Add(spider);

            var firefly = new Firefly(new Point(Game.Rnd.Next(0, Console.WindowWidth - 4), Game.Rnd.Next(0, Console.WindowHeight - 4)));
            GameObjects.Add(firefly);

            //DragonFly
            var frog = new DragonFly(new Point(Console.WindowWidth / 2 - 1, Console.WindowHeight - 10));
            GameObjects.Add(frog);
        }
        #endregion

        #region Properties
        public override string Name { get; } = "Fly Demo";
        public static FlyDemoGame? Current { get; private set; }
        public int Score { get; set; }
        #endregion
    }
}
