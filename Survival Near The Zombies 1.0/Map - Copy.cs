
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies
{
    struct Map
    {
        public char[,] masiv { get; set; } = new char[1500, 2000];

        public char this[int index, int index2]
        {
            get
            {
                return masiv[index, index2];
            }
            set
            {
                masiv[index, index2] = value;
            }
        }

        public Map()
        {
            Console.WriteLine("Генерация Мира...");
            for(int i = 0; i < masiv.GetLength(0); i++)
            {
                for (int f = 0; f < masiv.GetLength(1); f++)
                {
                    masiv[i, f] = ' ';
                    if (new Random().Next(50) == 1)
                        if (i > 15 && i < masiv.GetLength(0) - 15 && f > 15 && f < masiv.GetLength(1) - 15)
                        masiv[i, f] = '#';
                }
            }

            // Заполнение Границы Карты
            for (int i = 0; i < masiv.GetLength(0); i++)
            {
                for (int f = 0; f < masiv.GetLength(1); f++)
                {
                    if (i < 10 || f < 10 || i > masiv.GetLength(0) - 10 || f > masiv.GetLength(1) - 10)
                    {
                        masiv[i, f] = '.';
                    }
                }
            }
            // Заполнение Границы Карты

            for (int i = 0; i < masiv.GetLength(0); i++)
            {
                for (int f = 0; f < masiv.GetLength(1); f++)
                {
                    if (masiv[i, f] == '#')
                    {
                        if (new Random().Next(5) == 1)
                        {
                            masiv[i + 1, f + 1] = '(';
                            masiv[i - 1, f - 1] = '(';
                            masiv[i + 1, f + 1] = '(';
                            masiv[i - 1, f - 1] = '(';
                            masiv[i + 1, f - 1] = '(';
                            masiv[i - 1, f + 1] = '(';
                            masiv[i + 1, f - 1] = '(';
                            masiv[i - 1, f + 1] = '(';

                            masiv[i + 1, f] = '(';
                            masiv[i - 1, f] = '(';
                            masiv[i, f + 1] = '(';
                            masiv[i, f - 1] = '(';
                            masiv[i + 2, f] = '(';
                            masiv[i - 2, f] = '(';
                            masiv[i, f + 2] = '(';
                            masiv[i, f - 2] = '(';

                            
                        }
                        else
                        {
                            masiv[i + 1, f] = '(';
                            masiv[i - 1, f] = '(';
                            masiv[i, f + 1] = '(';
                            masiv[i, f - 1] = '(';
                        }
                        //Спавн Яблок на Деревьях
                        if (new Random().Next(50) == 0)
                        {
                            switch (new Random().Next(4))
                            {
                                case 0: masiv[i + 1, f] = '■'; break;
                                case 1: masiv[i - 1, f] = '■'; break;
                                case 2: masiv[i, f + 1] = '■'; break;
                                case 3: masiv[i, f - 1] = '■'; break;
                            }

                        }
                    }
                }
            }
            Console.Clear();
        }
    }
}
