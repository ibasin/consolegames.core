using LvivPK01GameEngine;

namespace DungeonFighter
{
    public class EnemyType1 : TangibleGameObject
    {
        #region Constructors
        public EnemyType1(Point location) 
        {
            Location = location;
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '0', ConsoleColor.Yellow, ConsoleColor.Black));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '"', ConsoleColor.Red,ConsoleColor.Black));

            DungeonFighterGame.Current!.Enemies.Add(this);
        }
        #endregion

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
            var player = DungeonFighterGame.Current!.Player;
            if (Body.IsCollidingAtLocation(Location, player.Body, player.Location)) throw new GameOverException($"You defeated a total of {DungeonFighterGame.Current.EnemiesKilled} enemies before you perished.");

            Cooldown--;
            if (Cooldown <= 0)
            {
                Cooldown = 8;

                var stepAmount = Game.Rnd.Next(2,3);
                var randomizer = Game.Rnd.NextDouble();
                var dX = player.Location.X - Location.X;
                var dY = player.Location.Y - Location.Y;
                
                if (Math.Abs(dX) > Math.Abs(dY))
                {
                    if (dX >= 0) { Location = Location.Move(DirectionEnum.Right); }
                    else if (dX < 0) { Location = Location.Move(DirectionEnum.Left); }
                }
                else 
                {
                    if (dY >= 0) { Location = Location.Move(DirectionEnum.Down); }
                    else if (dY < 0) { Location = Location.Move(DirectionEnum.Up); }
                }

                if (Location.Violations.IsInViolation) Location = Location.CorrectViolations();
            }
        }
        #endregion

        #region Properties
        protected int Cooldown { get; set; } = 8;
        public Point Location { get; set; }
        public Sprite Body { get; set; }
        #endregion
    }
}
