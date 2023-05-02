using LvivPK01GameEngine;

namespace Robotron2084
{
    public class RobotronGame : Game
    {
        #region Constructors
        public RobotronGame()
        {
            Current = this;
            
            Player = new Player(new Point(Console.WindowWidth / 2 - 1, Console.WindowHeight/2 - 1));
            GameObjects.Add(Player);

            for (var i = 0; i < 30; i++)
            {
                GameObjects.Add(Grunt.CreateAtRandomLocationAwayFromPlayer());
            }
        }
        #endregion

        #region Properties
        public static RobotronGame? Current { get; private set; }

        public Player Player { get; }

        public override string Name => "RobotronGame 2084";
        #endregion
    }
}
