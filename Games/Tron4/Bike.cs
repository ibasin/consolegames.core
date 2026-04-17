using LvivPK01GameEngine;

namespace Tron4;

public class Bike : TangibleGameObject
{
    #region Constructors
    public Bike(ConsoleColor color, Go bikeDirection, ConsoleKey up, ConsoleKey left, ConsoleKey right, ConsoleKey down)
    {
        BikeDirection = bikeDirection;

        if (bikeDirection == Go.Left) 
        {
            Body.Add(new Point(Tron4Game.Current.WindowWidth - 3, Tron4Game.Current.WindowHeight / 2));
            Body.Add(new Point(Tron4Game.Current.WindowWidth - 2, Tron4Game.Current.WindowHeight / 2));
            Body.Add(new Point(Tron4Game.Current.WindowWidth - 1, Tron4Game.Current.WindowHeight / 2));
        }
        else if (bikeDirection == Go.Right)
        {
            Body.Add(new Point(2, Tron4Game.Current.WindowHeight / 2));
            Body.Add(new Point(1, Tron4Game.Current.WindowHeight / 2));
            Body.Add(new Point(0, Tron4Game.Current.WindowHeight / 2));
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
                BikeDirection = Go.Up;
                ConsoleGame.KeyboardManager.ReadKey();
            }
            if (key.Value.Key == Left)
            {
                BikeDirection = Go.Left;
                ConsoleGame.KeyboardManager.ReadKey();
            }
            if (key.Value.Key == Right)
            {
                BikeDirection = Go.Right;
                ConsoleGame.KeyboardManager.ReadKey();
            }
            if (key.Value.Key == Down)
            {
                BikeDirection = Go.Down;
                ConsoleGame.KeyboardManager.ReadKey();
            }
        }

        var head = Body.First();
        Point newHead;
        if (BikeDirection == Go.Up) newHead = head.Move(Go.Up);
        else if (BikeDirection == Go.Down) newHead = head.Move(Go.Down);
        else if (BikeDirection == Go.Right) newHead = head.Move(Go.Right);
        else if (BikeDirection == Go.Left) newHead = head.Move(Go.Left);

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
    public Go BikeDirection { get; set; }
    public List<Point> Body { get; } = new();

    public ConsoleColor Color { get; }

    protected ConsoleKey Up { get; }
    protected ConsoleKey Left { get; }
    protected ConsoleKey Right { get; }
    protected ConsoleKey Down { get; }
    #endregion

}