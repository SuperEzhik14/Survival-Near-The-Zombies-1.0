using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects.Food
{
    interface IFood : IObject
    {
        int Count { get; set; }
        int Time { get; }
    }
}
