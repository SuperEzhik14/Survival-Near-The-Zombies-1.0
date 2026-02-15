using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects.Blocks
{
    class Log : IBlock
    {
        public static int Second { get; set; } = 8;

        public int Id { get; } = 1;
        public string[] art { get; set; }
        public int MaxCount { get; set; } = 32;
        public Log()
        {
            art = new string[] { " ╥▄ ", " ▒╫ " };
        }
    }
}
