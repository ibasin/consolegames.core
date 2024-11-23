using LvivPK01GameEngine;

namespace Y3Demo;

//  ᗑ
// ᗕ0ᗒ
//  ᗐ

public class Star : TangibleGameObject
{
    #region Constructors
    public Star(int x, int y)
    {
        X = x; 
        Y = y;
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        X++;
    }
    public override void Draw()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("0");
    }
    public override void Erase()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write(" ");
    }
    #endregion

    #region Properties
    public int X { get; set; }
    public int Y { get; set; }
    #endregion
}