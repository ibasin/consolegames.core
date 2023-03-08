using LvivPK01GameEngine;

namespace Snake
{
    public class Rabbit
    {
        #region Constructors
        public Rabbit(Point location)
        {
            Location = location;

            Location.SetCursorPosition();
            Console.BackgroundColor = ConsoleColor.Red;
            Console.Write(" ");
            Console.BackgroundColor = ConsoleColor.Black;
        }
        public static Rabbit CreateAtRandomLocation()
        {
            Point location;
            do
            {
                location = Point.CreateRandom();
            }
            //This is to make sure the new rabbit is not inside the snake or where we write score
            while (SnakeGame.Current!.Snake.IsPartOfSnake(location) || location.Y == 0 && location.X <= 10); 

            return new Rabbit(location); 
        }
        #endregion

        #region Proeprties
        public Point Location { get; }
        #endregion
    }
}
