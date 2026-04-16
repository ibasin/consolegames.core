using LvivPK01GameEngine;

namespace DotDemo
{
    public class Fly :TangibleGameObject
    {
        #region Constructors
        public Fly(Point location)
        {
            Location = location;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var oldLocation = Location;

            if (Cooldown == 0)
            {
                var directionValue = FlyDemoGame.Rnd.Next(43);
                if (directionValue <= 10) Location = Location.Move(DirectionEnum.Right);
                else if (directionValue <= 20) Location = Location.Move(DirectionEnum.Left); 
                else if (directionValue <= 30) Location = Location.Move(DirectionEnum.Down);
                else if (directionValue <= 40) Location = Location.Move(DirectionEnum.Up);
                else Cooldown = FlyDemoGame.Rnd.Next(20);
            }
            else
            {
                Cooldown--;
                if (Cooldown < 0) Cooldown = 0;
            }

            if (Location.Violations.IsInViolation) Location = oldLocation;
        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;

            Location.SetCursorPosition();
            if (Cooldown > 0) Console.Write("+");
            else Console.Write("#");
        }

        public override void Erase()
        {
            Console.BackgroundColor = ConsoleColor.Black;

            Location.SetCursorPosition();
            Console.Write(" ");
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public int Cooldown { get; set; }
        #endregion
    }
}
