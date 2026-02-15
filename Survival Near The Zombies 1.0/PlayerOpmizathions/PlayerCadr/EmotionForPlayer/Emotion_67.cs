using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr.EmotionForPlayer
{
    class EmotionForPlayer_67 : IPlayerCadr
    {
        public char[,] masiv { get; set; }
        private int Time;
        public void GetCadr()
        {
            Time++;
            switch (Time)
            {
                // старт — на земле
                case 1:
                    masiv = new char[,]
                    {
            {' ',' ',' ',' ',' '},
            {' ','6','■','7',' '},
            {' ','▄','█','▄',' '},
                    };
                    
                    break;

                // начало подъёма — голова поднялась
                case 3:

                    masiv = new char[,]
                    {
            {' ',' ',' ',' ',' '},
            {' ','6','■','7',' '},
            {' ','▀','█','▄',' '},
                    };
                    break;

                // пик подъёма — ноги подтянуты
                case 5:
                    masiv = new char[,]
                   {
            {' ','6',' ',' ',' '},
            {' ','▄','■','7',' '},
            {' ',' ','█','▄',' '},
                   };
                    break;

                // удержание вверху (легкая поза)
                case 8:

                    masiv = new char[,]
                   {
            {' ',' ',' ',' ',' '},
            {' ','6','■','7',' '},
            {' ','▀','█','▀',' '},
                   };
                    break;

                // начало спуска — ноги снова появляются
                case 10:
                    masiv = new char[,]
                   {
            {' ',' ',' ','7',' '},
            {' ','6','■','▄',' '},
            {' ','▄','█',' ',' '},
                   };
                    break; 
                case 12:
                    
                    Time = 0;
                    break;
            }
        }
        public EmotionForPlayer_67()
        {
            GetCadr();
        }
    }
}
