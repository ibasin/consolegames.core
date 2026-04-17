using LvivPK01GameEngine;

namespace Snake;

public class Snake : TangibleGameObject
{
    #region Constructors
    public Snake()
    {
        SnakeDirection = Go.Right;
        Body.Add(new Point(SnakeGame.Current.WindowWidth / 2, SnakeGame.Current.WindowHeight / 2));
        Body.Add(new Point(SnakeGame.Current.WindowWidth / 2 - 1, SnakeGame.Current.WindowHeight / 2));
        Body.Add(new Point(SnakeGame.Current.WindowWidth / 2 - 2, SnakeGame.Current.WindowHeight / 2));
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var key = ConsoleGame.KeyboardManager.ReadKey();
        if (key != null)
        {
            if (key.Value.Key == ConsoleKey.UpArrow) SnakeDirection = Go.Up;
            if (key.Value.Key == ConsoleKey.DownArrow) SnakeDirection = Go.Down;
            if (key.Value.Key == ConsoleKey.RightArrow) SnakeDirection = Go.Right;
            if (key.Value.Key == ConsoleKey.LeftArrow) SnakeDirection = Go.Left;
        }

        var head = Body.First();
        Point newHead;
        if (SnakeDirection == Go.Up) newHead = head.Move(Go.Up);
        else if (SnakeDirection == Go.Down) newHead = head.Move(Go.Down);
        else if (SnakeDirection == Go.Right) newHead = head.Move(Go.Right);
        else if (SnakeDirection == Go.Left) newHead = head.Move(Go.Left);
        else throw new Exception("Invalid Direction");

        if (newHead.Violations.IsInViolation) throw new GameOverException($"ConsoleGame Over. You ran into a wall. Score: {SnakeGame.Score} rabbits.");
        if (IsPartOfSnake(newHead)) throw new GameOverException($"ConsoleGame Over. You ate yourself. Score: {SnakeGame.Score} rabbits.");

        Body.Insert(0, newHead);

        if (IsPartOfSnake(SnakeGame.Current!.Rabbit.Location))
        {
            DigestiveCount += 6;
            SnakeGame.Current.Rabbit = Rabbit.CreateAtRandomLocation();
            SnakeGame.Score++;
        }

        if (DigestiveCount > 0) DigestiveCount--;
        else Body.RemoveAt(Body.Count - 1);
    }
    public override void Draw()
    {
        Console.BackgroundColor = ConsoleColor.Green;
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
    public Go SnakeDirection { get; set; }
    public List<Point> Body { get; } = new();

    public int DigestiveCount { get; set; }
    #endregion
}