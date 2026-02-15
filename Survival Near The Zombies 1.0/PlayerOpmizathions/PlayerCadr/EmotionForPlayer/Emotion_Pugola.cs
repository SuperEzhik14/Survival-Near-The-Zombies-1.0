using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr.EmotionForPlayer
{
    class EmotionForPlayer_Pugola : IPlayerCadr
    {
        public char[,] masiv { get; set; }
        private int Time;
        public void GetCadr()
        {
            Time++;
            switch (Time)
            {
                // старт — на земле
                

                // начало подъёма — голова поднялась
                case 1:

                    masiv = new char[,]
            {
                {' ',' ','▄',' ',' '},
                {' ','▄','█','▄',' '},
                {' ',' ','█',' ',' '},
            };
                    break;

                // пик подъёма — ноги подтянуты
                case 2:
                    masiv = new char[,]
            {
                {' ',' ','▼',' ',' '},
                {' ','►','█','◄',' '},
                {' ',' ','█',' ',' '},
            };
                    break;

                // удержание вверху (легкая поза)
                case 11:

                    masiv = new char[,]
            {
                {' ',' ','▄',' ',' '},
                {' ','▄','█','▄',' '},
                {' ',' ','█',' ',' '},
            };
                    break;

                // начало спуска — ноги снова появляются
                
                case 12:
                    
                    Time = 0;
                    break;
            }
        }
        public EmotionForPlayer_Pugola()
        {
            GetCadr();
        }
    }
}
