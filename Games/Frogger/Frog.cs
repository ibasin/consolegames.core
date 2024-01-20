using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FredFrogger
{
    public class Frog : TangibleGameObject
    {
        #region Constructors
        public Frog(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1,0), '*', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '*', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '*', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), '*', ConsoleColor.Black, ConsoleColor.DarkGreen));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            Cooldown--;
            if (Cooldown < 0) Cooldown=0; 

            var key = FredFroggerGame.KeyboardManager.ReadKey();

            if (key != null)
            {
                if (key.Value.Key == ConsoleKey.RightArrow)
                {
                    var location = Location.Move(DirectionEnum.Right);

                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                if (key.Value.Key == ConsoleKey.LeftArrow)
                {
                    var location = Location.Move(DirectionEnum.Left);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                if (key.Value.Key == ConsoleKey.UpArrow)
                {
                    var location = Location.Move(DirectionEnum.Up);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                if (key.Value.Key == ConsoleKey.DownArrow)
                {
                    var location = Location.Move(DirectionEnum.Down);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                while (FredFroggerGame.KeyboardManager.ReadKey() != null);
            }
        }
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; set; }

        protected int Cooldown { get; set; }
        #endregion
    }
}
