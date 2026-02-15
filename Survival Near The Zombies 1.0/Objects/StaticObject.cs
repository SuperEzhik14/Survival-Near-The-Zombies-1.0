using Survival_Near_The_Zombies.AccountOpmizathions;
using Survival_Near_The_Zombies.Objects.Blocks;
using Survival_Near_The_Zombies.Objects.Food;
using Survival_Near_The_Zombies.PlayerOpmizathions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Objects
{
    static class RenderingObj
    {
        private static int time;
        public static void WhatObjectGivePerson(ref Map map,ref Player player)
        {
            int num = 0;
            time++;

            if (time % 2 == 0)
            {   
                player.cursor.art = '§';               
            }
            else
            {
                player.cursor.art = '%';
            }

                switch (player.cursor.obj)
                {
                    case '■':
                        player.inventory.GiveObjectAtInventory(new Apple());
                        time = 0;
                        map[player.cursor.Y, player.cursor.X] = ' ';
                        break;
                    case '#':
                        if (time >= Log.Second)
                        {
                            player.inventory.GiveObjectAtInventory(new Log());
                            time = 0;
                            map[player.cursor.Y, player.cursor.X] = ' ';
                        }
                        break;
                    case '(':
                        time = 0;
                        map[player.cursor.Y, player.cursor.X] = ' ';
                        break;
                }
        }
    }
}
