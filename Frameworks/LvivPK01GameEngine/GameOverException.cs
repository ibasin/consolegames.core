namespace LvivPK01GameEngine;

public class GameOverException : Exception
{
    #region Constrcutors
    public GameOverException(int delayIterations = 0) : this("", delayIterations) { }
    public GameOverException(string msg, int delayIterations = 0) : base(msg)
    {
        DelayIterations = delayIterations;
    }
    #endregion

    #region Properties
    public int DelayIterations { get; protected set; }
    #endregion
}