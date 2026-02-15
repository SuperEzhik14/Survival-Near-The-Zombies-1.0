using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects
{
    interface IObject
    {
        string[] art { get; set; }
        int MaxCount { get; set; }
        int Id { get; }
    }
}
