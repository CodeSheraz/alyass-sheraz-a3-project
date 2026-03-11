using System;
using System.Collections.Generic;
using System.Text;
using MohawkGame2D;

namespace alyass_sheraz_a3_project
{
    public class HidingHole
    {
        public Rat rat;

        public float x;
        public float y;

        public void DrawHidingHole(float drawX, float drawY)
        {
            // Code to draw the hiding hole goes here.
            Draw.Square(drawX, drawY, 100);
            x = drawX;
            y = drawY;
        }
    }
}
