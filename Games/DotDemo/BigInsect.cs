using LvivPK01GameEngine;

namespace DotDemo
{
    public abstract class BigInsect : TangibleGameObject
    {
        #region Constructors
        protected BigInsect(Point location)
        {
            Location = location;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var oldLocation = Location;

            var directionValue = ConsoleGame.Rnd.Next(4);
            if (directionValue == 0) Location = Location.Move(DirectionEnum.Right);
            else if (directionValue == 1) Location = Location.Move(DirectionEnum.Left);
            else if (directionValue == 2) Location = Location.Move(DirectionEnum.Down);
            else if (directionValue == 3) Location = Location.Move(DirectionEnum.Up);

            if (!Body.IsFullyValidAtLocation(Location)) Location = oldLocation;
        }
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public abstract Sprite Body { get; }
        #endregion
    }
}
