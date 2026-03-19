using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Bridge
{
    public class Square : Shape
    {
        public Square(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            renderer.Render("Square");
        }
    }
}
