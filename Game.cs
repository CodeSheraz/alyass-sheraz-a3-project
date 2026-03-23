// Include the namespaces (code libraries) you need below.

using System;
using System.Numerics;
using alyass_sheraz_a3_project;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:
        HidingHole[] holes = new HidingHole[9];

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("whack the Mouse");
            for (int i = 0; i < holes.Length; i++)
            {
                holes[i] = new HidingHole();
            }

            holes[3].rat = new Rat();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.White);
            for (int i = 0; i < holes.Length; i++)
            {
                Draw.FillColor = new Color(139, 69, 19);
                if (i < 3)
                {
                    holes[i].DrawHidingHole(100 + i * 200, 100);
                }

                else if (i < 6)
                {
                    holes[i].DrawHidingHole(100 + (i - 3) * 200, 250);
                }

                else if (i < 9)
                {
                    holes[i].DrawHidingHole(100 + (i - 6) * 200, 400);
                }

                if (holes[i].rat != null)
                {
                    //holes[i].rat.DrawRat(holes[i].x, holes[i].y);
                }
            }
            {
                // draw cat paw
                Draw.FillColor = Color.Gray;
                Draw.Ellipse(Input.GetMouseX(), Input.GetMouseY(), 100, 75);
                Draw.Ellipse(Input.GetMouseX() + 10 , Input.GetMouseY() - 40, 30, 25);
                Draw.Ellipse(Input.GetMouseX() + 35, Input.GetMouseY() - 25, 30, 25);
                Draw.Ellipse(Input.GetMouseX() - 20, Input.GetMouseY() - 35, 30, 25);
                Draw.Ellipse(Input.GetMouseX() - 40, Input.GetMouseY() - 25, 30, 25);
            }

        }
    }

}

         