using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class ScoreKeeper : GameObject
{
    #region Overrides
    public override void Update()
    {
        Raylib.DrawText($"Score: {DeadEnemiesCount}", 5, 5, 20, Color.Gray);
    }
    #endregion

    #region Properties
    public static int DeadEnemiesCount { get; set; }
    #endregion
}