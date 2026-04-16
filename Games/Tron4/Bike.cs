using LvivPK01GameEngine;

namespace Tron4
{
    public class Bike : TangibleGameObject
    {
        
        #region Constructors
        public Bike(ConsoleColor color, DirectionEnum bikeDirection, ConsoleKey up, ConsoleKey left, ConsoleKey right, ConsoleKey down)
        {
            BikeDirection = bikeDirection;

            if (bikeDirection == DirectionEnum.Left) 
            {
                Body.Add(new Point(Console.WindowWidth - 3, Console.WindowHeight / 2));
                Body.Add(new Point(Console.WindowWidth - 2, Console.WindowHeight / 2));
                Body.Add(new Point(Console.WindowWidth - 1, Console.WindowHeight / 2));
            }
            else if (bikeDirection == DirectionEnum.Right)
            {
                Body.Add(new Point(2, Console.WindowHeight / 2));
                Body.Add(new Point(1, Console.WindowHeight / 2));
                Body.Add(new Point(0, Console.WindowHeight / 2));
            }
            else
            {
                throw new Exception();
            }


            Color = color;

            Up = up;
            Left = left;
            Right = right;
            Down = down;    
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var key = ConsoleGame.KeyboardManager.PeekKey();
            if (key != null)
            {
                if (key.Value.Key == Up)
                {
                    BikeDirection = DirectionEnum.Up;
                    ConsoleGame.KeyboardManager.ReadKey();
                }
                if (key.Value.Key == Left)
                {
                    BikeDirection = DirectionEnum.Left;
                    ConsoleGame.KeyboardManager.ReadKey();
                }
                if (key.Value.Key == Right)
                {
                    BikeDirection = DirectionEnum.Right;
                    ConsoleGame.KeyboardManager.ReadKey();
                }
                if (key.Value.Key == Down)
                {
                    BikeDirection = DirectionEnum.Down;
                    ConsoleGame.KeyboardManager.ReadKey();
                }
            }

            var head = Body.First();
            Point newHead;
            if (BikeDirection == DirectionEnum.Up) newHead = head.Move(DirectionEnum.Up);
            else if (BikeDirection == DirectionEnum.Down) newHead = head.Move(DirectionEnum.Down);
            else if (BikeDirection == DirectionEnum.Right) newHead = head.Move(DirectionEnum.Right);
            else if (BikeDirection == DirectionEnum.Left) newHead = head.Move(DirectionEnum.Left);

            else throw new Exception("Invalid Direction");

            if (newHead.Violations.IsInViolation) throw new GameOverException($"ConsoleGame Over. {Color} bike ran into a wall.");
            if (IsPartOfSnake(newHead)) throw new GameOverException($"ConsoleGame Over. {Color} bike crushed into itself");
            var otherBike = Tron4Game.Current!.GetOtherBike(this);
            if (otherBike.IsPartOfSnake(newHead)) throw new GameOverException($"ConsoleGame Over. {Color} bike crushed into other bike");


            Body.Insert(0, newHead);
        }
        public override void Draw()
        {
            Console.BackgroundColor = Color;
            Body.First().SetCursorPosition();
            Console.Write(" ");
            Console.BackgroundColor = ConsoleColor.Black;
        }
        public override void Erase()
        {
            Body.Last().SetCursorPosition();
            Console.Write(" ");
        }
        public bool IsPartOfSnake(Point point)
        {
            return Body.Any(p => p.X == point.X && p.Y == point.Y);
        }
        #endregion

        #region Properties
        public DirectionEnum BikeDirection { get; set; }
        public List<Point> Body { get; } = new();

        public ConsoleColor Color { get; }

        protected ConsoleKey Up { get; }
        protected ConsoleKey Left { get; }
        protected ConsoleKey Right { get; }
        protected ConsoleKey Down { get; }
        #endregion

    }
}
