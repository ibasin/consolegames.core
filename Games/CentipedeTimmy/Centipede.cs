using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class Centipede : TangibleGameObject
    {
        #region Constructors
        public Centipede(List<Point> body, DirectionEnum centipedeDirection)
        {
            Body = body;
            CentipedeDirection = centipedeDirection;
        }
        #endregion

        #region Properties
        public override void Update()
        {
            Body.RemoveAt(0);
            Body.Add(Body.Last().Move(CentipedeDirection));
        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.BackgroundColor = ConsoleColor.Black;
            foreach (var point in Body)
            {
                point.SetCursorPosition();
                Console.Write('@');
            }
        }
        public override void Erase()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            foreach (var point in Body)
            {
                point.SetCursorPosition();
                Console.Write(' ');
            }
        }
        #endregion

        #region Properties
        public List<Point> Body { get; }
        
        protected DirectionEnum CentipedeDirection { get; set; }
        #endregion
    }
}
