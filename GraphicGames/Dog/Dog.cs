using LvivPK01GameEngine;
using Raylib_cs;

namespace Dog;

public class Dog : TangibleGameObject
{
    #region Constructors
    public Dog(Point location)
    {
        Location = location;
        Texture2D texture = Raylib.LoadTexture("Resources/dog.png");
        Body = new GraphicSprite(texture, 0.1f);
    }
    #endregion
    
    #region Overrides
    public override void Update()
    {
        var key = GraphicGame.KeyboardManager.ReadKey();

        if (key == KeyboardKey.Up) Location = Location.Move(Go.Up);
        if (key == KeyboardKey.Down) Location = Location.Move(Go.Down);
        if (key == KeyboardKey.Left) Location = Location.Move(Go.Left);
        if (key == KeyboardKey.Right) Location = Location.Move(Go.Right);
    }
    public override void Draw()
    {
        Body.Draw(Location);
    }
    public override void Erase()
    {
        Body.Erase(Location, Color.DarkGreen);
    }
    #endregion

    #region Properties
    public Point Location { get; set; }
    public GraphicSprite Body { get; set; }
    #endregion
}