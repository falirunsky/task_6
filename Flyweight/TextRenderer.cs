using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Flyweight
{
    public class TextRenderer
    {
        private CharacterFactory factory = new();

        public void Render(string text)
        {
            int x = 0;

            foreach (char c in text)
            {
                var ch = factory.GetCharacter(c);
                ch.Draw(x++, 0);
            }
        }
    }
}
