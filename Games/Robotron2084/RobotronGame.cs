using LvivPK01GameEngine;

namespace Robotron2084
{
    public class RobotronGame : Game
    {
        #region Constructors
        public RobotronGame()
        {
            Current = this;

            LevelManifests.Add(new LevelManifest(3, 1, 0, 0, 30));
            LevelManifests.Add(new LevelManifest(5, 2, 0, 1, 25));
            LevelManifests.Add(new LevelManifest(7, 3, 1, 1, 20));
            LevelManifests.Add(new LevelManifest(7, 4, 1, 2, 20));

            ScoreKeeper = new ScoreKeeper();
            GameObjects.Add(ScoreKeeper);
            
            Player = new Player(new Point(Console.WindowWidth / 2 - 1, Console.WindowHeight/2 - 1));
            GameObjects.Add(Player);

            ResetLevel();
        }
        #endregion

        #region Methods
        public void ResetLevel()
        {
            Player.Erase();
            Player.Location = new Point(Console.WindowWidth / 2 - 1, Console.WindowHeight / 2 - 1);

            foreach (var gameObject in GameObjects)
            {
                if (gameObject is Bullet) gameObject.ToDelete = true;
                if (gameObject is InanimateEnemy)
                {
                    var inanimateEnemy = (InanimateEnemy) gameObject;
                    inanimateEnemy.InternalErase();
                    gameObject.ToDelete = true;
                }
                if (gameObject is AnimateEnemy)
                {
                    var animateEnemy = (AnimateEnemy)gameObject;
                    if (!animateEnemy.IsDestructible) gameObject.ToDelete = true;
                }
            }

            for (var i = 0; i < LevelManifests[CurrentLevel].NumberOfGrunts; i++)
            {
                GameObjects.Add(Grunt.CreateAtRandomLocationAwayFromPlayer(LevelManifests[CurrentLevel].MinSpawnDistance));
            }

            for (var i = 0; i < LevelManifests[CurrentLevel].NumberOfEnforcers; i++)
            {
                GameObjects.Add(Enforcer.CreateAtRandomLocationAwayFromPlayer(LevelManifests[CurrentLevel].MinSpawnDistance));
            }

            for (var i = 0; i < LevelManifests[CurrentLevel].NumberOfHulks; i++)
            {
                GameObjects.Add(Hulk.CreateAtRandomLocationAwayFromPlayer(LevelManifests[CurrentLevel].MinSpawnDistance));
            }

            for (var i = 0; i < LevelManifests[CurrentLevel].NumberOfElectrodes; i++)
            {
                GameObjects.Add(Electrode.CreateAtRandomLocationAwayFromPlayer(LevelManifests[CurrentLevel].MinSpawnDistance));
            }
        }
        #endregion

        #region Properties
        public static RobotronGame? Current { get; private set; }

        public Player Player { get; }
        public ScoreKeeper ScoreKeeper { get; }

        public int CurrentLevel { get; set; }
        public List<LevelManifest> LevelManifests { get; } = new List<LevelManifest>();

        public override string Name => "RobotronGame 2084";
        #endregion
    }
}
