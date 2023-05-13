using LvivPK01GameEngine;

namespace Robotron2084
{
    public class RobotronGame : Game
    {
        #region Constructors
        public RobotronGame()
        {
            Current = this;

            LevelManifests.Add(new LevelManifest(1, 30));
            LevelManifests.Add(new LevelManifest(2, 25));
            LevelManifests.Add(new LevelManifest(3, 20));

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
            }

            for (var i = 0; i < LevelManifests[CurrentLevel].NumberOfGrunts; i++)
            {
                GameObjects.Add(Grunt.CreateAtRandomLocationAwayFromPlayer(LevelManifests[CurrentLevel].MinSpawnDistance));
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
