using System;
using System.Collections.Generic;
using System.Text;
using task_6.Bridge;

namespace task_6.Decorator
{
    public class ShadowDecorator : ShapeDecorator
    {
        public ShadowDecorator(Shape shape) : base(shape) { }

        public override void Draw()
        {
            shape.Draw();
            Console.WriteLine(" + тень");
        }
    }
}
