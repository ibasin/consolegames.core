using LvivPK01GameEngine;
using System.Runtime.ExceptionServices;

namespace FlappyBird
{
    public class Barrier : TangibleGameObject
    {
        #region constructors
        public Barrier()
        {
            Location = Point.Zero;
            Body = new Sprite();

            const int holeSize = 5;
            var topOfTheHole = Game.Rnd.Next(2, Console.WindowHeight - 3 - holeSize);
            
            for(var i = 0; i < Console.WindowHeight - 1; i++)
            {
                if (i >= topOfTheHole && i <= topOfTheHole + holeSize) continue;
                Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(134, i), ' ', ConsoleColor.Blue, ConsoleColor.Blue));
                Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(135, i), ' ', ConsoleColor.Blue, ConsoleColor.Blue));
           

            }

        }
        #endregion

        #region methods
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Update() 
        {
            Location = Location.Move(DirectionEnum.Left);
            var bird = FlappyBirdGame.Current!.Bird;
            if (Body.IsCollidingAtLocation(Location, bird.Body, bird.Location)) throw new GameOverException($"Game Over! Your score was {FlappyBirdGame.Current.Score.Iteration}. Better luck next time!!");

        }
        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region properties
        public Point Location { get; protected set; }
        public Sprite Body { get; protected set; }
        #endregion

    }

}
