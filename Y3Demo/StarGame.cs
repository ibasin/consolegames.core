using LvivPK01GameEngine;

namespace Y3Demo;

public class StarGame : Game
{
    #region Constrcutors
    public StarGame()
    {
        var star = new Star(new Point(0, Console.WindowHeight / 2 - 3/2));
        GameObjects.Add(star);
    }
    #endregion

    #region Properties
    public override string Name => "Star Game";
    #endregion
}