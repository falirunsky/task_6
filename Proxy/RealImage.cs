using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Proxy
{
    public class RealImage : IImage
    {
        private string filename;

        public RealImage(string filename)
        {
            this.filename = filename;
            LoadFromDisk();
        }

        private void LoadFromDisk()
        {
            Console.WriteLine($"Загрузка изображения {filename}...");
        }

        public void Display()
        {
            Console.WriteLine($"Показываю {filename}");
        }
    }
}
