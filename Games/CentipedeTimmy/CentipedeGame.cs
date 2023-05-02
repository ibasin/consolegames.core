using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class CentipedeGame : Game
    {
        #region Constructors
        public CentipedeGame()
        {
            Current = this;

            IterationSleep = 25;
            
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            
            //set up player
            var x = Console.WindowWidth / 2 - 1;
            var y = Console.WindowHeight - 2;
            Player = new Player(new Point(x, y));
            GameObjects.Add(Player);

            //set up mushrooms
            for (var i = 0; i < 15; i++)
            {
                var mushroom = Mushroom.CreateRandom();
                if (IsCollidingWithOtherMushrooms(mushroom))
                {
                    i--;
                    continue;
                }

                GameObjects.Add(mushroom);
            }

            //set up the centipede
            var centipedeBody = new List<Point>();
            centipedeBody.Add(new Point(Console.WindowWidth - 1, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 2, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 3, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 4, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 5, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 6, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 7, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 8, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 9, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 10, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 11, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 12, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 13, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 14, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 15, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 16, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 17, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 18, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 19, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 20, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 21, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 22, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 23, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 24, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 25, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 26, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 27, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 28, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 29, 0));
            centipedeBody.Add(new Point(Console.WindowWidth - 30, 0));
            var centipede = new Centipede(centipedeBody, DirectionEnum.Left);
            CentipedeCount = 1;
            GameObjects.Add(centipede);
        }
        #endregion

        #region Methods
        protected bool IsCollidingWithOtherMushrooms(Mushroom mushroom)
        {
            foreach (var gameObject in GameObjects)
            {
                if (gameObject is Mushroom)
                {
                    var otherMushroom = (Mushroom)gameObject;
                    if (mushroom.Body.IsCollidingAtLocation(mushroom.Location, otherMushroom.Body, otherMushroom.Location)) return true;
                }
            }
            return false;
        }
        #endregion

        #region Properties
        public static CentipedeGame? Current { get; private set; }
        public Player Player { get; private set; }
        public int CentipedeCount { get; set; }

        public override string Name => "Centipede Timmy";
        #endregion
    }
}
