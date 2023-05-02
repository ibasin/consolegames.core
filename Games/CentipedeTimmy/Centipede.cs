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

        #region Methods
        public override void Update()
        {
            if (ToDelete) return;

            var head = Body.Last().Move(CentipedeDirection);
            
            //if we hit edge of the screen or a mushroom
            if (head.Violations.IsInViolation || DoesHitMushroom(head))
            {
                head = Body.Last().Move(DirectionEnum.Down);
                if (CentipedeDirection == DirectionEnum.Left) CentipedeDirection = DirectionEnum.Right;
                else if (CentipedeDirection == DirectionEnum.Right) CentipedeDirection = DirectionEnum.Left;
                else throw new Exception("This should never happen");
            }

            //see if we hit the player
            var player = CentipedeGame.Current!.Player;
            if (player.Body.IsCollidingAtLocation(player.Location, head)) throw new GameOverException("Centipede ate you. You lost!");

            Body.RemoveAt(0);
            Body.Add(head);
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

        protected bool DoesHitMushroom(Point head)
        {
            foreach (var gameObject in CentipedeGame.Current!.GameObjects)
            {
                if (gameObject is Mushroom && !gameObject.ToDelete)
                {
                    var mushroom = (Mushroom)gameObject;
                    if (mushroom.Body.IsCollidingAtLocation(mushroom.Location, head)) return true;
                }
            }
            return false;
        }
        #endregion

        #region Properties
        public List<Point> Body { get; }
        
        public DirectionEnum CentipedeDirection { get; set; }
        #endregion
    }
}
