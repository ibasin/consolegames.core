using LvivPK01GameEngine;

namespace Y3Demo;

public class StarGame : ConsoleGame<StarGame>
{
    #region Constructors
    public StarGame() : base("Star")
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;

        var sizeStar = new Star(Point.Zero);
        var star = new Star(new Point(Console.WindowWidth / 2 - sizeStar.Body.Size.X / 2, Console.WindowHeight / 2 - sizeStar.Body.Size.Y/2));
        GameObjects.Add(star);
    }
    #endregion
}