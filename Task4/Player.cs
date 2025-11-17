using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Player
    {
        public string playerName = "";
        public int level = 0;
        public int health = 0;

        // Default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // Parameterized constructor
        public Player(string name, int lvl, int hp)
        {
            playerName = name;
            level = lvl;
            health = hp;
        }

    }
}
