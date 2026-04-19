using LvivPK01GameEngine;
using Raylib_cs;

namespace Dog;

public class DogGame : GraphicGame<DogGame>
{
    public DogGame() : base("Obedient Dog", 2000, 1000, Color.DarkGreen)
    {
        var dog = new Dog(new Point(300, 300));
        GameObjects.Add(dog);
    }
}