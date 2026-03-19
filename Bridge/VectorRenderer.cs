using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Bridge
{
    public class VectorRenderer : IRenderer
    {
        public void Render(string shape)
        {
            Console.WriteLine($"[Vector] РИсую {shape}");
        }
    }
}
