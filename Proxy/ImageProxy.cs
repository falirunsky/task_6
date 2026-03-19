using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Proxy
{
    public class ImageProxy : IImage
    {
        private RealImage realImage;
        private string filename;

        public ImageProxy(string filename)
        {
            this.filename = filename;
        }

        public void Display()
        {
            if (realImage == null)
            {
                realImage = new RealImage(filename);
            }

            realImage.Display();
        }
    }
}
