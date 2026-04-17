using LvivPK01GameEngine;

namespace _TRONOAH_;

public class LightCycle : TangibleGameObject
{
    #region Constructors
    public LightCycle(ConsoleKey up, ConsoleKey down, ConsoleKey left, ConsoleKey right, Point location, Go direction, ConsoleColor color)
    {
        Color = color;
        Up = up;
        Down = down;
        Left = left;
        Right = right;
        BikeDirection = direction;
        Body.Add(location);

    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var key = ConsoleGame.KeyboardManager.PeekKey();
        if (key != null)
        {
            //if (key.Value.Key == ConsoleKey.W || key.Value.Key == ConsoleKey.A || key.Value.Key == ConsoleKey.S || key.Value.Key == ConsoleKey.D)
            //{
            //    int a = 5;
            //}
            if (key.Value.Key == Up) BikeDirection = Go.Up;
            else if (key.Value.Key == Down) BikeDirection = Go.Down;
            else if (key.Value.Key == Right) BikeDirection = Go.Right;
            else if (key.Value.Key == Left) BikeDirection = Go.Left;
            else return;

            ConsoleGame.KeyboardManager.ReadKey();
        }

        var head = Body.First();
        Point newHead;
        if (BikeDirection == Go.Up) newHead = head.Move(Go.Up);
        else if (BikeDirection == Go.Down) newHead = head.Move(Go.Down);
        else if (BikeDirection == Go.Right) newHead = head.Move(Go.Right);
        else if (BikeDirection == Go.Left) newHead = head.Move(Go.Left);
        else throw new Exception("Invalid Direction");

        if (newHead.Violations.IsInViolation)
        {
            if (this.Color == ConsoleColor.Red)
            {
                throw new GameOverException($"{this.Color} ran into a wall. Blue wins!");
            }
            else
            {
                throw new GameOverException($"{this.Color} ran into a wall. Red wins!");
            }
        }

        var otherPlayer = GetOtherPlayer();
        if (otherPlayer.Body.Any(p => p.X == newHead.X && p.Y == newHead.Y)) throw new GameOverException($"{Color} ran into {otherPlayer.Color}! {otherPlayer.Color} wins!");
            
                
        if (IsPartOfBike(newHead))
        {
            if (this.Color == ConsoleColor.Red)
            {
                throw new GameOverException($"{Color} blew up. Blue wins!");
            }
            else
            {
                throw new GameOverException($"{Color} blew up. Red wins!");
            }
        }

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
    public bool IsPartOfBike(Point point)
    {
        return this.Body.Any(p => p.X == point.X && p.Y == point.Y);
    }
    public LightCycle GetOtherPlayer()
    {
        if (TronoahGame.Current!.Player1 == this) return TronoahGame.Current.Player2;
        else return TronoahGame.Current.Player1;
    }
    #endregion

    #region Properties
    public Go BikeDirection { get; set; }
    public List<Point> Body { get; } = new();
    private ConsoleKey Up { get; }
    private ConsoleKey Down { get; }
    private ConsoleKey Left { get; }
    private ConsoleKey Right { get; }
    private ConsoleColor Color { get; }
    #endregion
}