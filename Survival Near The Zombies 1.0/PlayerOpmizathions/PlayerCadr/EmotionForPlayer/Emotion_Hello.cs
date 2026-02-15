using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr
{
    class EmotionForPlayer_Hello : IPlayerCadr
    {
        public char[,] masiv { get; set; }
        private int Time;
        public void GetCadr()
        {
            if (new Random().Next(2) == 0)
            {
                masiv = new char[,]
{
                {' ',' ','■','▐',' '},
                {' ','▀','█',' ',' '},
                {' ','▐',' ','▌',' '}
};
            }
            else
            {
                masiv = new char[,]
{
                {' ',' ','■','▀',' '},
                {' ','▀','█',' ',' '},
                {' ','▐',' ','▌',' '}
};
            }
        }
        public EmotionForPlayer_Hello()
        {
            GetCadr();
        }
    }
}
