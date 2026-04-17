namespace LvivPK01GameEngine;

public class GameOverException : Exception
{
    public GameOverException() : base("") { }
    public GameOverException(string msg) : base(msg) { }
}