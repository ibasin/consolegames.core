using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace FredFrogger
{
    public class Car : TangibleGameObject
    {
        #region Constructors
        public Car(Point location)
        {
            #region Sprite
            MySprite = new Sprite();
            
            //Body of the car
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(5, 0), ' ', ConsoleColor.DarkRed, ConsoleColor.DarkRed));

            //Wheels of the car
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '@', ConsoleColor.Gray)); 
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '@', ConsoleColor.Gray));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '@', ConsoleColor.Gray));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 1), '@', ConsoleColor.Gray));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 1), '@', ConsoleColor.Gray));
            MySprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(5, 1), '@', ConsoleColor.Gray));
            #endregion

            #region Location
            Location = location;
            #endregion
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(DirectionEnum.Left);
            if (MySprite.IsFullyValidAtLocation(location)) Location = location;
            else ToDelete = true;

            var frog = FredFroggerGame.Current!.Frog;
            if (MySprite.IsCollidingAtLocation(Location, frog.Body, frog.Location)) throw new GameOverException("You lose");
        }

        public override void Draw()
        {
            MySprite.Draw(Location);
        }

        public override void Erase()
        {
            MySprite.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        protected Point Location { get; set; }
        protected Sprite MySprite { get; set; }
        public const int CarHeight = 3;
        #endregion
    }
}
