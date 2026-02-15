using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Games
{
    public partial class Game
    {
        private void PrintGame()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Управлние [W,A,S,D]  |  Y:{player.Y} X:{player.X}      ");
            for (int i = 0; i < 20; i++)
            {
                for (int f = 0; f < 40; f++)
                {
                    // Координаты текущей точки на карте
                    int mapY = player.Y - 10 + i;
                    int mapX = player.X - 20 + f;

                    // Размеры игрока
                    int playerHeight = playerCadr.masiv.GetLength(0);
                    int playerWidth = playerCadr.masiv.GetLength(1);

                    // Левая верхняя точка игрока
                    int startY = player.Y - playerHeight / 2;
                    int startX = player.X - playerWidth / 2;

                    // Прицел
                    if (mapY == player.cursor.Y && mapX == player.cursor.X)
                    {
                        if (map[player.cursor.Y, player.cursor.X] == ' ')
                        {
                            Console.Write('▒');
                        }
                        else
                        {
                            Console.Write(player.cursor.art);
                        }
                            
                        continue;
                    }

                    // Проверяем: попадает ли точка в область игрока
                    if (mapY >= startY && mapY < startY + playerHeight &&
                        mapX >= startX && mapX < startX + playerWidth)
                    {
                        int pi = mapY - startY;
                        int pf = mapX - startX;

                        Console.Write(playerCadr.masiv[pi, pf]);
                    }
                    else
                    {
                        Console.Write(map[mapY, mapX]);
                    }
                }
                Console.WriteLine();
            }


            //Рисует Инвентарь Игрока
            for (int i = 0; i < 2; i++)
            {
                for (int f = 0; f < 7; f++)
                {
                    if (i == 0)
                    {
                        if (f == player.inventory.Index)
                        {
                            Console.Write("╦");
                            Console.Write($"{player.inventory[0, f][0].art[i]}╦");
                        }
                        else
                        {
                            Console.Write("┬");
                            Console.Write($"{player.inventory[0, f][0].art[i]}┬");
                        }
                    }
                    else
                    {
                        if (f == player.inventory.Index)
                        {
                            Console.Write("║");
                            Console.Write($"{player.inventory[0, f][0].art[i]}║");
                        }
                        else
                        {
                            Console.Write("│");
                            Console.Write($"{player.inventory[0, f][0].art[i]}│");
                        }
                    }     
                }
                Console.WriteLine();
            }
            for (int f = 0; f < 7; f++)
            {
                if (f == player.inventory.Index)
                {
                    Console.Write("╩");
                    if (player.inventory[0, f][0].Id == 0)
                    {
                        Console.Write($"    ╩");
                    }
                    else
                    {
                        Console.Write($"{Text.ConvertNum4(player.inventory[0, f].Count)}╩");
                    }
                    
                }
                else
                {
                    Console.Write("┴");
                    if (player.inventory[0, f][0].Id == 0)
                    {
                        Console.Write($"    ┴");
                    }
                    else
                    {
                        Console.Write($"{Text.ConvertNum4(player.inventory[0, f].Count)}┴");
                    }               
                }
            }
            Console.WriteLine("                                   ");
        }
    }
}
