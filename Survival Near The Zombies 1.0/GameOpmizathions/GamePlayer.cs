
using Survival_Near_The_Zombies.AccountOpmizathions;
using Survival_Near_The_Zombies.Objects;
using Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr;
using Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr.EmotionForPlayer;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Games
{
    public partial class Game  
    {
        private void GamePlayer()
        {
            ConsoleKey key = Console.ReadKey().Key;


            switch (key)
            {
                case ConsoleKey.W:
                    playerCadr = new PlayerCadrUp();
                    break;
                case ConsoleKey.S:
                    playerCadr = new PlayerCadrDown();
                    break;
                case ConsoleKey.A:
                    playerCadr = new PlayerCadrLeft();
                    break;
                case ConsoleKey.D:
                    playerCadr = new PlayerCadrRigth();
                    break;
                    case ConsoleKey.Spacebar:

                    RenderingObj.WhatObjectGivePerson(ref map, ref player);
                    break;
                case ConsoleKey.C:
                    if (player.inventory.Index < 6)
                    {
                        player.inventory.Index++;
                    }
                    else
                    {
                        player.inventory.Index = 0;
                    }
                        break;
                case ConsoleKey.D1:
                    playerCadr = new EmotionForPlayer_Hello();
                    break;
                case ConsoleKey.D2:
                    playerCadr = new EmotionForPlayer_Pugola();
                    break;
                case ConsoleKey.D6:
                    playerCadr = new EmotionForPlayer_67(); 
                    break;
                
                case ConsoleKey.RightArrow:
                    if (player.cursor.X < player.X + 19)
                    {
                        player.cursor.X++;
                    }
                    break;
                case ConsoleKey.LeftArrow:
                    if (player.cursor.X > player.X - 19)
                    {
                        player.cursor.X--;
                    }
                    break;
                case ConsoleKey.UpArrow:
                    if (player.cursor.Y > player.Y - 9)
                    {
                        player.cursor.Y--;
                    }
                    break;
                case ConsoleKey.DownArrow:
                    if (player.cursor.Y < player.Y + 9)
                    {
                        player.cursor.Y++;
                    }
                    break;
            }
        }
    }
}
