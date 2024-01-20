using LvivPK01GameEngine;
using System;
using System.Collections.Generic;

namespace Gun_Fight
{
    public class Cactus : TangibleGameObject
    {
        #region Constrcutors
        public Cactus(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 2), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 2), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 1), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 3), ' ', ConsoleColor.Black, ConsoleColor.DarkGreen));
        }
        
        public static Cactus CreateRandom()
        {
            var location = new Point(Game.Rnd.Next(Console.WindowWidth - 50 ) + 21, Game.Rnd.Next(Console.WindowHeight - 4) + 1);
            return new Cactus(location);
        }

        public static Cactus GrowFromLocation(Point location)
        {
            return new Cactus(location.Move(DirectionEnum.Left).Move(DirectionEnum.Up, 2));
        }
        #endregion


        #region Overrides
        public override void Draw()
        {
            if (!HasBeenDrawn)
            {
                Body.Draw(Location);
                HasBeenDrawn = true;
            }
        }

        public override void Erase()
        {
            if (ToDelete) Body.Erase(Location, ConsoleColor.Black);
        }

        public override void Update()
        {
           
        }
        #endregion
        
        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; }

        protected bool HasBeenDrawn { get; set; }
        #endregion
    }
}
