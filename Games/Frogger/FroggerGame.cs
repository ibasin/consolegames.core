using LvivPK01GameEngine;
using System.Transactions;

namespace FredFrogger
{
    public class FredFroggerGame : Game
    {
        #region Constructors
        public FredFroggerGame()
        {
            Current = this;

            IterationSleep = 200;

            //setupFrog
            var x = Console.WindowWidth / 4 - 1;
            var y = Console.WindowHeight / 3;
            Frog = new Frog(new Point(x, y));
            GameObjects.Add(Frog);

            //addCar
            GameObjects.Add(new Car(new Point(Console.WindowWidth / 2 - 8 / 2, Console.WindowHeight - Car.CarHeight - 1)));
            CarGenerator = new CarGenerator();
            GameObjects.Add(CarGenerator);
            Current = this;

            Score = new Score();
            GameObjects.Add(Score);
        }
        #endregion

        #region Methods

        #endregion

        #region Properties
        public static FredFroggerGame? Current { get; private set; }
        public Frog Frog { get; private set; }
        public int CarCount { get; set; }
        public Score Score { get; }
        public CarGenerator CarGenerator { get; set; }
        #endregion

        #region Overrides
        public override string Name => "Frogger";
        #endregion
    }
}