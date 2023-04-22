using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class Bullet : TangibleGameObject
    {
        #region Contructors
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

            foreach (var gameObject in CentipedeGame.Current!.GameObjects)
            {
                if (gameObject is Mushroom)
                {
                    var mushroom = (Mushroom)gameObject;
                    if (mushroom.Body.IsCollidingAtLocation(mushroom.Location, Location))
                    {
                        ToDelete = true;
                        mushroom.ToDelete = true;
                    }
                }
            }
        }

        public override void Draw()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write('*');
        }

        public override void Erase()
        {
            Location.SetCursorPosition();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write(' ');
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        #endregion
    }
}
