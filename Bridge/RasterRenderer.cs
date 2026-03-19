using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Bridge
{
    public class RasterRenderer : IRenderer
    {
        public void Render(string shape)
        {
            Console.WriteLine($"[Raster] Рисую {shape}");
        }
    }
}
