using LvivPK01GameEngine;

namespace Minesweeper
{
    public class Score : TangibleGameObject
    {
        #region Constructors
        public Score()
        {
            Location = new Point(0,20);

            var numberOfFlagsLeft = 50 - MinesweeperGame.NumberOfFlagsPlaced;
            var tensPlace = numberOfFlagsLeft / 10;
            var onesPlace = numberOfFlagsLeft % 10;
            var tensPlaceString = tensPlace.ToString();
            var onesPlaceString = onesPlace.ToString();
            var tensPlaceChar = tensPlaceString.ToCharArray();
            var onesPlaceChar = onesPlaceString.ToCharArray();
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(Point.Zero, 'N', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), 'u', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), 'm', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), 'b', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), 'e', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(5, 0), 'r', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(6, 0), ' ', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(7, 0), 'o', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(8, 0), 'f', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(9, 0), ' ', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(10, 0), 'f', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(11, 0), 'l', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(12, 0), 'a', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(13, 0), 'g', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(14, 0), 's', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(15, 0), ' ', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(16, 0), 'l', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(17, 0), 'e', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(18, 0), 'f', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(19, 0), 't', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(20, 0), ':', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(21, 0), ' ', ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(22, 0), tensPlaceChar[0], ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(23, 0), onesPlaceChar[0], ConsoleColor.White));

        }
        #endregion

        #region Overrides
        public override void Draw()
        {
            FlagSprite.PointsWithCharAndColor.RemoveRange(22, 2);

            var numberOfFlagsLeft = MinesweeperGame.ListOfFlags.Length - MinesweeperGame.NumberOfFlagsPlaced;
            var tensPlace = numberOfFlagsLeft / 10;
            var onesPlace = numberOfFlagsLeft % 10;
            var tensPlaceString = tensPlace.ToString();
            var onesPlaceString = onesPlace.ToString();
            var tensPlaceChar = tensPlaceString.ToCharArray();
            var onesPlaceChar = onesPlaceString.ToCharArray();
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(22, 0), tensPlaceChar[0], ConsoleColor.White));
            FlagSprite.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(23, 0), onesPlaceChar[0], ConsoleColor.White));
            FlagSprite.Draw(Location);
        }
        public override void Erase(){ }
        public override void Update(){ }
        #endregion

        #region Properties
        public Sprite FlagSprite { get; } = new();
        public Point Location { get; }
        #endregion
    }

}