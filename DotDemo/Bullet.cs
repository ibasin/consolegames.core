using LvivPK01GameEngine;

namespace DotDemo
{
    public class Bullet : TangibleGameObject
    {
        #region Constructors
        public Bullet(Point location)
        {
            Location = location;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(DirectionEnum.Up);
            if (location.Violations.IsInViolation) ToDelete = true;
            else Location = location;

            foreach (var gameObject in FlyDemoGame.Current!.GameObjects)
            {
                if (gameObject is Fly)
                {
                    var fly = (Fly)gameObject;
                    if (Location == fly.Location)
                    {
                        fly.ToDelete = true;
                        ToDelete = true;
                        FlyDemoGame.Current.Score++;
                        if (FlyDemoGame.Current.Score >= 50) throw new GameOverException("You won!");
                    }
                }

                if (gameObject is BigInsect)
                {
                    var bigInsect = (BigInsect)gameObject;
                    if (bigInsect.Body.IsCollidingAtLocation(bigInsect.Location, Location))
                    {
                        bigInsect.ToDelete = true;
                        ToDelete = true;
                        //FlyDemoGame.Current.Score++;
                        //if (FlyDemoGame.Current.Score >= 50) throw new GameOverException("You won!");
                    }
                }

            }
        }
        public override void Draw()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write("*");
        }
        public override void Erase()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write(" ");
        }
        #endregion

        #region Properties
        public Point Location { get; set; } 
        #endregion
    }
}
