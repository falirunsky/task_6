using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Bridge
{
    public abstract class Shape
    {
        public IRenderer renderer;

        protected Shape(IRenderer renderer)
        {
            this.renderer = renderer;
        }

        public abstract void Draw();
    }
}
