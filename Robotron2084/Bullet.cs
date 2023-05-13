using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Bullet :TangibleGameObject
    {
        #region Constrcutors
        public Bullet(Point location, DirectionEnum direction1, DirectionEnum? direction2 = null)
        {
            Location = location;
            Direction1 = direction1;
            Direction2 = direction2;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(Direction1);
            if (Direction2 != null) location = location.Move(Direction2.Value);

            if (!location.Violations.IsInViolation) Location = location;
            else ToDelete = true;

            var levelDone = false;
            foreach (var gameObject in RobotronGame.Current!.GameObjects)
            {
                if (gameObject is Grunt)
                {
                    var grunt = (Grunt)gameObject;
                    if (grunt.Body.IsCollidingAtLocation(grunt.Location, Location))
                    {
                        RobotronGame.Current.ScoreKeeper.KilledEnemiesCount++;
                        grunt.ToDelete = true;
                        ToDelete = true;
                        if (!AnyGruntsAlive()) levelDone = true;
                    }
                }
            }

            if (levelDone)
            {
                RobotronGame.Current.CurrentLevel++;
                if (RobotronGame.Current.LevelManifests.Count == RobotronGame.Current.CurrentLevel) throw new GameOverException("You won!");
                RobotronGame.Current.ResetLevel();
            }
        }
        public override void Draw()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            if (!Location.Violations.IsInViolation)
            {
                Location.SetCursorPosition();
                Console.Write('*');
            }
        }
        public override void Erase()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            if (!Location.Violations.IsInViolation)
            {
                Location.SetCursorPosition();
                Console.Write(' ');
            }
        }
        #endregion

        #region Methods
        protected bool AnyGruntsAlive()
        {
            foreach (var gameObject in RobotronGame.Current!.GameObjects)
            {
                if (gameObject is Grunt && !gameObject.ToDelete) return true;
            }
            return false;
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public DirectionEnum Direction1 { get; set; }
        public DirectionEnum? Direction2 { get; set; }
        #endregion
    }
}
