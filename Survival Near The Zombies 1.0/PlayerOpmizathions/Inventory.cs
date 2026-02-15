using Survival_Near_The_Zombies.Objects;
using Survival_Near_The_Zombies.Objects.Food;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.PlayerOpmizathions
{
    class Inventory
    {
        private List<List<IObject>> line1 = new List<List<IObject>>();
        private List<List<IObject>> line2 = new List<List<IObject>>();
        private List<List<IObject>> line3 = new List<List<IObject>>();
        public int Index = 3;

        public List<IObject> this[int index1, int index2]
        {
            get
            {
                switch (index1)
                {
                    case 0:
                        return line1[index2];
                        break;
                    case 1:
                        return line2[index2];
                        break;
                    case 2:
                        return line3[index2];
                        break;
                    default: throw new Exception("Ошибка, Неправиьная Индексация"); break;
                }
            }
            set
            {
                switch (index1)
                {
                    case 0:
                        line1[index2] = value;
                        break;
                    case 1:
                        line2[index2] = value;
                        break;
                    case 2:
                        line3[index2] = value;
                        break;
                    default: throw new Exception("Ошибка, Неправиьная Индексация"); break;
                }
            }
        }

        public Inventory()
        {
            for (int i = 0; i < 7; i++)
            {
                line1.Add(new List<IObject>() { new Air() });
                line2.Add(new List<IObject>() { new Air() });
                line3.Add(new List<IObject>() { new Air() });
            }


        }

        public void GiveObjectAtInventory(IObject obj)
        {
            //Давайте проверим может уже есть Яблочко в инв,которое можно положить яблочко, как в майнкрафте) 64 | 32))
            for (int i = 0; i < 7; i++)
            {
                if (line1[i][0].Id == obj.Id && line1[i].Count < line1[i][0].MaxCount)
                {
                    line1[i].Add(obj);
                    return;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                if (line2[i][0].Id == obj.Id && line2[i].Count < line2[i][0].MaxCount)
                {
                    line2[i].Add(obj);
                    return;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                if (line3[i][0].Id == obj.Id && line3[i].Count < line3[i][0].MaxCount)
                {
                    line3[i].Add(obj);
                    return;
                }
            }




            //Это Алгоритм который ищет свободное место, чтобы положить обьект в него.

            for (int i = 0;i < 7;i++)
            {
                if (line1[i][0].Id == 0)
                {
                    line1[i].Clear();
                    line1[i].Add(obj);
                    return;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                if (line2[i][0].Id == 0)
                {
                    line2[i].Clear();
                    line2[i].Add(obj);
                    return;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                if (line3[i][0].Id == 0)
                {
                    line3[i].Clear();
                    line3[i].Add(obj);
                    return;
                }
            }

            //Если места нет то обьект не будет в инвинтаре;
            
        }
    }
}
