using LvivPK01GameEngine;

namespace Bomber
{
    public class BomberGame : ConsoleGame
    {
        #region Constructors
        public BomberGame() : base("Bomber")
        {
            Current = this;
            
            //generate plane
            GameObjects.Add(new Plane());
            
            //generate the buildings
            for(var x = 20; x < Console.WindowWidth - 20; x += 3)
            {
                var building = new Building(x, ConsoleColor.Green, ConsoleColor.Green);
                Buildings.Add(building);
                GameObjects.Add(building);
            }
        }
        #endregion

        #region Properties
        public static BomberGame? Current { get; protected set; }
        public List<Building> Buildings { get; } = new();
        #endregion
    }
}
