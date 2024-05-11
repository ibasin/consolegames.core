using LvivPK01GameEngine;

namespace Escape_room
{
    internal class Spike : TangibleGameObject
    {
        public Spike(int height, int xLocation)
        {
            Body = new Sprite();
            Height = height;
            for (int i = 0; i < height - 1; i++)
            {
                Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, -i), '|', ConsoleColor.Yellow));
            }
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, -height), '^', ConsoleColor.Yellow));

            Location = new Point(xLocation, Console.WindowHeight - 1);
        }

        #region Overrides
        public override void Draw()
        {
            Body.Draw(Location);
        }

        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }

        public override void Update()
        {
            if (EscapeRoomGame.Current!.Escapest.Location.X == Location.X && EscapeRoomGame.Current.Escapest.Location.Y >= Console.WindowHeight - Height)
            {
                 throw new GameOverException("You Lose!");
            }
            Location = Location.Move(DirectionEnum.Left);
            Erase();
            Draw();
        }
        #endregion

        #region 
        protected Point Location { get; set; }
        protected Sprite Body { get; }
        protected int Height { get;  }
        #endregion
    }
}
