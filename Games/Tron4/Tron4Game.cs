using LvivPK01GameEngine;

namespace Tron4
{
    public class Tron4Game : Game
    {
        #region Constructors
        public Tron4Game()
        {
            Current = this;
            
            var bike1 = new Bike(ConsoleColor.Green, DirectionEnum.Left, ConsoleKey.UpArrow,ConsoleKey.LeftArrow, ConsoleKey.RightArrow, ConsoleKey.DownArrow);
            GameObjects.Add(bike1);

            var bike2 = new Bike(ConsoleColor.Blue, DirectionEnum.Right, ConsoleKey.W, ConsoleKey.A, ConsoleKey.D, ConsoleKey.S);
            GameObjects.Add(bike2);

            for(var i = 0; i < 5; i++) 
            {
                GameObjects.Add(Obstacle.CreateRandom());
            }

            IterationSleep = 100;
        }
        #endregion

        #region Overrides
        public override string Name => "Tron 4";
        #endregion

        #region Methods
        public Bike GetOtherBike(Bike me)
        {
            foreach (var gameObject in GameObjects) 
            { 
                if (gameObject is Bike)
                {
                    var bike = (Bike)gameObject;
                    if (bike.Color != me.Color) return bike;
                }
            }
            throw new Exception("This should never happen!");
        }
        #endregion

        #region Properties
        public static Tron4Game? Current { get; private set; }
        #endregion 
    }
}
