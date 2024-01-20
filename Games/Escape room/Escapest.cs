using Escape_room;
using LvivPK01GameEngine;
using Microsoft.CodeAnalysis;
using System.Drawing;
using Point = LvivPK01GameEngine.Point;

namespace Escape
{
    public class Escapest : TangibleGameObject
    {
        #region Constructors
        public Escapest()
        {
            Location = new Point(25, 0);
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(Point.Zero, '@', ConsoleColor.White));
            Velocity = 0;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var key = Game.KeyboardManager.ReadKey();
            if (key != null && JumpCooldownTimer > JumpCooldownCap)
            {
                if (key.Value.Key == ConsoleKey.Spacebar && Location.Y == 29)
                {
                    Velocity = 10;
                    JumpCooldownTimer = 0;
                }
                //if (key.Value.Key == ConsoleKey.DownArrow) Move(DirectionEnum.Down);
                //if (key.Value.Key == ConsoleKey.RightArrow) Move(DirectionEnum.Right);
                //if (key.Value.Key == ConsoleKey.LeftArrow) Move(DirectionEnum.Left);
            }

            Velocity -= Acceleration;
            Move(Velocity);
            JumpCooldownTimer++;
        }

        public override void Draw()
        {
            Body.Draw(Location);
        }

        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }

        public override bool ToDelete
        {
            get => base.ToDelete;
            set
            {
                if (value == base.ToDelete) return;
                if (value) throw new GameOverException("GameOver. You DIED ⍢");
                base.ToDelete = value;
            }
        }
        #endregion

        #region Private Methods
        private void Move(int distance)
        {
            SleepCount++;
            if (SleepCount > SleepCountCap)
            {
                Erase();
                if (distance <= Location.Y - Console.WindowHeight) distance = Location.Y - Console.WindowHeight + 1;

                var newLocation = Location.Move(DirectionEnum.Up, distance);
                if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
                Draw();
                SleepCount = 0;
            }
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; }
        protected int Velocity { get; set; }
        protected int Acceleration => 1;
        protected int SleepCount { get; set; }
        protected int SleepCountCap => 3;
        protected int JumpCooldownTimer { get; set; }
        protected int JumpCooldownCap => 15;
        #endregion
    }
}
