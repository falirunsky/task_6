using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Flyweight
{
    public class Character
    {
        private char symbol;

        public Character(char symbol)
        {
            this.symbol = symbol;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Символ '{symbol}' на ({x},{y})");
        }
    }
}
