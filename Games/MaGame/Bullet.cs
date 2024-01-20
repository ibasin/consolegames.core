using LvivPK01GameEngine;

namespace Asteroids
{
    public class Bullet : TangibleGameObject
    {
        #region Constructors
        public Bullet(Point location, DirectionEnum direction)
        {
            Location = location;
            Direction = direction;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(Direction);
            if (location.Violations.IsInViolation) ToDelete = true;
            else Location = location;
           
            foreach (var gameObject in AsteroidGame.Current!.GameObjects)
            {
                if (gameObject is Asteroid)
                {
                    var asteroid = (Asteroid)gameObject;
                    if (asteroid.Body.IsCollidingAtLocation(asteroid.Location, Location))
                    {
                        ToDelete = true;
                        asteroid.ToDelete = true;
                        break;
                    }
                }
            }
        }
        public override void Erase()
        {
            Location.SetCursorPosition();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write(' ');
        }
        public override void Draw()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write('.');
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public DirectionEnum Direction { get; set; }
        #endregion

    }
}
