using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FredFrogger
{
    public class Score : TangibleGameObject
    {
        #region Overrides
        public override void Erase()
        {
        }

        public override void Update()
        {
            Iteration++;
        }

        public override void Draw()
        {
            Point.Zero.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write($"Score: {Iteration}");
        }
        #endregion

        #region Properties
        public int Iteration { get; set; }
        #endregion
    }
}
