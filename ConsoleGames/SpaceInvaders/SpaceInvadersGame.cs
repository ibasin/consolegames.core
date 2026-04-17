using LvivPK01GameEngine;

namespace SpaceInvaders;

public class SpaceInvadersGame : ConsoleGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders")
    {
        GameObjects.Add(new ScoreKeeper());
        GameObjects.Add(new InvaderGenerator());
        GameObjects.Add(new SpaceShip(new Point(Current.WindowWidth / 2, Current.WindowHeight - 2)));
    }
    #endregion

    #region Properties
    public static int InvadersKilled { get; set; }
    #endregion
}