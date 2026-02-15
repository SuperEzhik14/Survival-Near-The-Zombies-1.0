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
        public void GetGame()
        {
            while (true)
            {
                player.cursor.art = '▓';
                if (Console.KeyAvailable)
                {
                    GamePlayer();
                    time.second = 0;
                }
                playerCadr.GetCadr();
                Rendering();
                PrintGame();
                if (!(playerCadr is PlayerCadrStop) && time.second >= 12)
                {
                    playerCadr = new PlayerCadrStop();
                }

            }
        }
    }
}
