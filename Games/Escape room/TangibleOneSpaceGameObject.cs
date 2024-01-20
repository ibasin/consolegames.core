using LvivPK01GameEngine;

namespace Escape_room
{
    public abstract class TangibleOneSpaceGameObject : TangibleGameObject
    {
        #region Constructors
        public TangibleOneSpaceGameObject(Point location) => Location = location;
        #endregion

        #region Methods

        #endregion

        #region Properties
        public Point Location { get; set; }
        #endregion
    }
}
