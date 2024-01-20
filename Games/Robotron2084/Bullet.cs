using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Bullet :TangibleGameObject
    {
        #region Constructors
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
                        RobotronGame.Current.ScoreKeeper.Score += 10;
                        grunt.ToDelete = true;
                        ToDelete = true;
                        if (!AnyDestructibleAnimateEnemiesAlive()) levelDone = true;
                    }
                }
                if (gameObject is Enforcer)
                {
                    var enforcer = (Enforcer)gameObject;
                    if (enforcer.Body.IsCollidingAtLocation(enforcer.Location, Location))
                    {
                        RobotronGame.Current.ScoreKeeper.Score += 10;
                        enforcer.ToDelete = true;
                        ToDelete = true;
                        if (!AnyDestructibleAnimateEnemiesAlive()) levelDone = true;
                    }
                }
                else if (gameObject is Hulk)
                {
                    var hulk = (Hulk)gameObject;
                    if (hulk.Body.IsCollidingAtLocation(hulk.Location, Location))
                    {
                        RobotronGame.Current.ScoreKeeper.Score += 5;

                        hulk.Erase();
                        hulk.Location = hulk.Location.Move(Direction1, 3);
                        if (Direction2 != null) hulk.Location.Move((DirectionEnum)Direction2, 3);
                        hulk.Draw();

                        ToDelete = true;
                    }
                }
                else if (gameObject is Electrode)
                {
                    var electrode = (Electrode)gameObject;
                    if (electrode.Body.IsCollidingAtLocation(electrode.Location, Location))
                    {
                        RobotronGame.Current.ScoreKeeper.Score += 5;
                        electrode.ToDelete = true;
                        ToDelete = true;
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
        protected bool AnyDestructibleAnimateEnemiesAlive()
        {
            foreach (var gameObject in RobotronGame.Current!.GameObjects)
            {
                if (gameObject is AnimateEnemy)
                {
                    var animateEnemy = (AnimateEnemy)gameObject;
                    if (animateEnemy.IsDestructible == true)
                    { 
                        if (!gameObject.ToDelete) return true;
                    }
                }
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
