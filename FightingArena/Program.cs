using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FightingArena
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameManager game = new GameManager();

            game.StartGame();
        }
    }
}
