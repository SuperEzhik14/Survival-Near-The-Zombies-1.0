using Survival_Near_The_Zombies.Objects.Food;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies
{
    internal class Regeniration
    {
        public int HeartCount { get; set; } = 20;
    }
    class Eating
    {
        public int EatCount { get; set; } = 20;
        private int Time;
        private IFood MyFood { get; set; } = null;

        public void RegenirationEating(Regeniration regeniration, IFood food = null)
        {
            Time++;

            if (MyFood == null || MyFood.Count <= 0)
            {
                if (food != null)
                {
                    MyFood = food;
                }
            }

            switch (MyFood)
            {
                case Apple:
                    if (Time >= MyFood.Time)
                    {
                        if (regeniration.HeartCount < 20)
                            regeniration.HeartCount++;
                        MyFood.Count--;
                        Time = 0;
                        if (MyFood.Count <= 0)
                            MyFood = null;
                    }
                    break;
                default: break;
            }
        }
    }
}
