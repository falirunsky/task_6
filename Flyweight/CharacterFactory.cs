using System;
using System.Collections.Generic;
using System.Text;

namespace task_6.Flyweight
{
    public class CharacterFactory
    {
        private Dictionary<char, Character> cache = new();

        public Character GetCharacter(char c)
        {
            if (!cache.ContainsKey(c))
            {
                cache[c] = new Character(c);
            }
            return cache[c];
        }
    }
}
