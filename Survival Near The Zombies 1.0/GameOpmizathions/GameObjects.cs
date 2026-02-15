
using Survival_Near_The_Zombies.AccountOpmizathions;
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
        private Map map;
        private Player player;
        private Random r;
        private Time time;
        private IPlayerCadr playerCadr;
        public Game()
        {
            playerCadr = new PlayerCadrStop();
            map = new Map();
            player = new Player(in map);
        }
    }
}
