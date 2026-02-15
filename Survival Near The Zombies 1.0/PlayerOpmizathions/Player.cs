using Survival_Near_The_Zombies.Objects;
using Survival_Near_The_Zombies.PlayerOpmizathions;
using Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.AccountOpmizathions
{
    struct Player
    {
        public string Name { get; set; }
        public int Y, X;
        public Inventory inventory;
        public Cursor cursor;
        private void Registr()
        {
            Name = "SuperEzhik16";
            return;
            //Мне пока Это не Нужно
            string name = "";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("       Регистрация");
                Console.WriteLine("  Survival With Zombies");
                Console.Write("Введите Никнейм: ");
                name = Console.ReadLine();
                if (name.Length > 20 || name.Length < 5)
                {
                    Console.WriteLine("Никнейм должен иметь от 5 до 20 символов");
                    Thread.Sleep(2500);
                    continue;
                }
                break;
            }
            Name = Name;
            Console.WriteLine("Вы Успешно Зарегистрировались!");
            Thread.Sleep(500);
            Console.Clear();
        }
        public Player(in Map map)
        {

            Y = new Random().Next(20, map.masiv.GetLength(0) - 20);
            X = new Random().Next(20, map.masiv.GetLength(1) - 20);
            inventory = new Inventory();
            cursor = new Cursor();
            cursor.Y = Y - 5;
            cursor.X = X;
            Registr(); 
        }
    }
}
