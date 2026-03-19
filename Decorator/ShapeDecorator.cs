using System;
using System.Collections.Generic;
using System.Text;
using task_6.Bridge;

namespace task_6.Decorator
{
    public abstract class ShapeDecorator : Shape
    {
        protected Shape shape;

        protected ShapeDecorator(Shape shape) : base(shape.renderer)
        {
            this.shape = shape;
        }
    }
}
