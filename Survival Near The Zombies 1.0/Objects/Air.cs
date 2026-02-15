using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects
{
    class Air : IObject
    {
        public string[] art { get; set; }
        public int Id { get; set; } = 0;
        public int MaxCount { get; set; } = 0;
        public Air()
        {
            art = new string[] { "    ", "    " };
        }
    }
}
