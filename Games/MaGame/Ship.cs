using LvivPK01GameEngine;
using System.Security.AccessControl;

namespace Asteroids
{
    public class Ship : TangibleGameObject 
    {
        #region Constructor
        public Ship(Point location) : base() 
        {
            Location = location;
        }
        #endregion

        #region Methods
        public override void Update()
        {
            while (true) 
            {
                var key = Game.KeyboardManager.ReadKey();

                Cooldown--;
                if (Cooldown < 0) Cooldown = 0;

                if (key == null) break;

                if (key.Value.Key == ConsoleKey.RightArrow)
                {
                    Direction = DirectionEnum.Right;
                    Location = Location.Move(Direction);
                }
                if (key.Value.Key == ConsoleKey.LeftArrow)
                {
                    Direction = DirectionEnum.Left;
                    Location = Location.Move(Direction);
                }
                if (key.Value.Key == ConsoleKey.DownArrow)
                {
                    Direction = DirectionEnum.Down;
                    Location = Location.Move(Direction);
                }
                if (key.Value.Key == ConsoleKey.UpArrow)
                {
                    Direction = DirectionEnum.Up;
                    Location = Location.Move(Direction);
                }

                if (key.Value.Key == ConsoleKey.Spacebar && Cooldown == 0)
                {
                    Cooldown = 5;

                    var bullet = new Bullet(Location, Direction);
                    AsteroidGame.Current!.GameObjects.Add(bullet);
                }

                
            }
            //var ship = AsteroidGame.Current!.Ship;

            if (Location.Violations.IsInViolation) Location = Location.CorrectViolations();
        }
        public override void Draw()
        {
            //int directionChecker = 0;
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Cyan;
            switch (Direction)
            {
                case DirectionEnum.Left:
                {
                    Console.WriteLine("ᐊ");
                    //directionChecker = 1;
                    break;
                }
                case DirectionEnum.Right:
                {
                    Console.WriteLine("ᐅ");
                    ///directionChecker = 2;
                    break;
                }
                case DirectionEnum.Up:
                {
                    Console.WriteLine("ᐃ");
                    //directionChecker = 3;
                    break;
                }
                case DirectionEnum.Down:
                {
                    Console.WriteLine("ᐁ");
                    //directionChecker = 4;
                    break;
                }
            }
        }
        public override void Erase()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Location.SetCursorPosition();
            Console.WriteLine(" ");
        }
        public bool IsPartOfShip(Point location)
        {
            return location.Equals(Location);
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public DirectionEnum Direction { get; set; }

        protected int Cooldown { get; set; }
        #endregion 

    }
}
