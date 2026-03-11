using System;
using System.Collections.Generic;
using System.Text;

using MohawkGame2D;


namespace alyass_sheraz_a3_project
{
    public class Rat
    {
        public void DrawRat(float x, float y)
        {
            // Code to draw the rat goes here.
            Draw.FillColor = Color.Red;
            Draw.Ellipse(x, y, 50, 30);
        }
    }
}
