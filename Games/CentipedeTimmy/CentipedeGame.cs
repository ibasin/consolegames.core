using LvivPK01GameEngine;

namespace CentipedeTimmy;

public class CentipedeGame : ConsoleGame<CentipedeGame>
{
    #region Constructors
    public CentipedeGame() : base("Centipide Timmy")
    {
        IterationSleep = 25;
            
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();
            
        //set up player
        var x = Current.WindowWidth / 2 - 1;
        var y = Current.WindowHeight - 2;
        Player = new Player(new Point(x, y));
        GameObjects.Add(Player);

        //set up mushrooms
        for (var i = 0; i < 15; i++)
        {
            var mushroom = Mushroom.CreateRandom();
            if (IsCollidingWithOtherMushrooms(mushroom))
            {
                i--;
                continue;
            }

            GameObjects.Add(mushroom);
        }

        //set up the centipede
        var centipedeBody = new List<Point>();
        centipedeBody.Add(new Point(Current.WindowWidth - 1, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 2, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 3, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 4, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 5, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 6, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 7, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 8, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 9, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 10, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 11, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 12, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 13, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 14, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 15, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 16, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 17, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 18, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 19, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 20, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 21, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 22, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 23, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 24, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 25, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 26, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 27, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 28, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 29, 0));
        centipedeBody.Add(new Point(Current.WindowWidth - 30, 0));
        var centipede = new Centipede(centipedeBody, DirectionEnum.Left);
        CentipedeCount = 1;
        GameObjects.Add(centipede);
    }
    #endregion

    #region Methods
    protected bool IsCollidingWithOtherMushrooms(Mushroom mushroom)
    {
        foreach (var gameObject in GameObjects)
        {
            if (gameObject is Mushroom)
            {
                var otherMushroom = (Mushroom)gameObject;
                if (mushroom.Body.IsCollidingAtLocation(mushroom.Location, otherMushroom.Body, otherMushroom.Location)) return true;
            }
        }
        return false;
    }
    #endregion

    #region Properties
    public Player Player { get; private set; }
    public int CentipedeCount { get; set; }
    #endregion
}