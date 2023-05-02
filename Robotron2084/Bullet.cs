using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Bullet :TangibleGameObject
    {
        #region Constrcutors
        public Bullet(Point location, DirectionEnum direction1, DirectionEnum? direction2 = null)
        {
            Location = location;
            Direction1 = direction1;
            Direction2 = direction2;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(Direction1);
            if (Direction2 != null) location = location.Move(Direction2.Value);

            if (!location.Violations.IsInViolation) Location = location;
            else ToDelete = true;
        }
        public override void Draw()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            if (!Location.Violations.IsInViolation)
            {
                Location.SetCursorPosition();
                Console.Write('*');
            }
        }
        public override void Erase()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            if (!Location.Violations.IsInViolation)
            {
                Location.SetCursorPosition();
                Console.Write(' ');
            }
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public DirectionEnum Direction1 { get; set; }
        public DirectionEnum? Direction2 { get; set; }
        #endregion
    }
}
