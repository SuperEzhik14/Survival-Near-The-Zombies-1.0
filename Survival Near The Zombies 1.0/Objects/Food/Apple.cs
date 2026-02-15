using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects.Food
{
    class Apple : IFood
    {
        public int Count { get; set; } = 5;
        public int Time { get;} = 5;
        public int Id { get; } = 10;
        public string[] art { get; set; }
        public int MaxCount { get; set; } = 16;
        public Apple()
        {
            art = new string[] { " ▐■▀", "(▒) " };
        }
    }
}
