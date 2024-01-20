using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gun_Fight
{
    public class Bullet : TangibleGameObject 
    {
        #region Contructors
        public Bullet(Point location, DirectionEnum direction)
        {
            Location = location;
            Direction = direction;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(Direction);
            if (location.Violations.IsInViolation) ToDelete = true;
            else Location = location;

            foreach (var gameObject in GunFightGame.Current!.GameObjects)
            {
                if (gameObject is Cactus && !gameObject.ToDelete)
                {
                    var cactus = (Cactus)gameObject;
                    if (cactus.Body.IsCollidingAtLocation(cactus.Location, Location))
                    {
                        cactus.ToDelete = true;

                        ToDelete = true;
                        return;
                    }
                }

                if (gameObject is LeftPlayer && !gameObject.ToDelete)
                {
                    var leftPlayer = (LeftPlayer)gameObject;
                    if (leftPlayer.Body.IsCollidingAtLocation(leftPlayer.Location, Location)) throw new GameOverException("Right player won.");
              
                }
                
                if (gameObject is RightPlayer && !gameObject.ToDelete)
                {
                    var rightPlayer = (RightPlayer)gameObject;
                    if (rightPlayer.Body.IsCollidingAtLocation(rightPlayer.Location, Location)) throw new GameOverException("Left player won.");
                }
            }
        }

        public override void Draw()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write('*');
        }

        public override void Erase()
        {
            Location.SetCursorPosition();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write(' ');
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public DirectionEnum Direction { get; }
        
        protected int Cooldown { get; set; }
        #endregion
    }
}
