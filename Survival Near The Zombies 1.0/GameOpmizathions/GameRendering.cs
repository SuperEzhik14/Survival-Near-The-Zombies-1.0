using Survival_Near_The_Zombies.PlayerOpmizathions;
using Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.Games
{
    public partial class Game
    {
        private void Rendering()
        {
            time.second++;
            if (time.second >= 50)
            {
                time.second = 0;
            }


            //Перебор поле Видимости игрока

            //Перебор поле Видимости игрока



            //Это Штука сделана для того чтобы увеличить передвежение игрока
            bool bl = true;
            int num = -1;
            switch (playerCadr)
            {
                case PlayerCadrRigth:
                    if (player.X < map.masiv.GetLength(1) - 20)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if ((map[player.Y, player.X + i] == ' ' || map[player.Y, player.X + i] == '(') && (map[player.Y + 1, player.X + i] == ' ' || map[player.Y + 1, player.X + i] == '(') && (map[player.Y - 1, player.X + i] == ' ' || map[player.Y - 1, player.X + i] == '('))
                            {

                            }
                            else
                                bl = false;
                        }

                        if (bl == true)
                        {
                            player.X++;
                            player.cursor.X++;
                        }     
                    }
                    break;
                    case PlayerCadrLeft:
                    if (player.X > 20)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if ((map[player.Y, player.X - i] == ' ' || map[player.Y, player.X - i] == '(') && (map[player.Y + 1, player.X - i] == ' ' || map[player.Y + 1, player.X - i] == '(') && (map[player.Y - 1, player.X - i] == ' ' || map[player.Y - 1, player.X - i] == '('))
                            {

                            }
                            else
                                bl = false;
                        }

                        if (bl == true)
                        {
                            player.X--;
                            player.cursor.X--;
                        }
                    }
                    break;
                case PlayerCadrDown:
                    if (player.Y < map.masiv.GetLength(0) - 13)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            if ((map[player.Y + 2, player.X] == ' ' || map[player.Y + 2, player.X] == '(') && (map[player.Y + 2, player.X + i] == ' ' || map[player.Y + 2, player.X + i] == '(') && (map[player.Y + 2, player.X - i] == ' ' || map[player.Y + 2, player.X - i] == '('))
                            {

                            }
                            else
                                bl = false;
                        }

                        if (bl == true)
                        {
                            player.Y++;
                            player.cursor.Y++;
                        }
                    }
                    break;
                case PlayerCadrUp:
                    if (player.Y > 13)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            if ((map[player.Y - 2, player.X] == ' ' || map[player.Y - 2, player.X] == '(') && (map[player.Y - 2, player.X + i] == ' ' || map[player.Y - 2, player.X + i] == '(') && (map[player.Y - 2, player.X - i] == ' ' || map[player.Y - 2, player.X - i] == '('))
                            {

                            }
                            else
                                bl = false;
                        }

                        if (bl == true)
                        {
                            player.Y--;
                            player.cursor.Y--;
                        }
                    }
                    break;
            }

            player.cursor.obj = map[player.cursor.Y, player.cursor.X];

            //Это Штука сделана для того чтобы увеличить передвежение игрока
        }
    }
}
