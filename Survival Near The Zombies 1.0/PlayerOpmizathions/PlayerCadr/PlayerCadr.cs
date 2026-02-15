using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_Near_The_Zombies.PlayerOpmizathions.PlayerCadr
{
    interface IPlayerCadr
    {
        char[,] masiv { get; set; }
        void GetCadr();
    }
    class PlayerCadrStop : IPlayerCadr
    {
        public char[,] masiv { get; set; }
        private int Time;
        public void GetCadr()
        {
            Time++;
            if (Time == 1)
            {
                masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▀','█','▀',' '},
                {' ','▐',' ','▌',' '},
            };
            }
            else if (Time >= 300)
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


                if (Time >= 350)
                    {
                        Time = 0;
                    }
                
            }
        }
        public PlayerCadrStop()
        {
            GetCadr();
        }
    }
    class PlayerCadrRigth : IPlayerCadr
    {
        public char[,] masiv { get; set; }
        private int Time;
        public void GetCadr()
        {
            Time++;
            switch (Time)
            {
                case 1:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▄','█','▀',' '},
                {' ',' ','▌','▐',' '},
            };
                    break;
                case 2:
                    masiv = new char[,]
            {
                {' ',' ','■','▄',' '},
                {' ',' ','█','▐',' '},
                {' ','▀','▐',' ',' '},
            };
                    break;
                case 3:
                    masiv = new char[,]
            {
                {' ',' ','■','▀',' '},
                {' ',' ','█','▌',' '},
                {' ','▄','▐',' ',' '},
            };

                    break;
                case 5:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ',' ','█',' ',' '},
                {' ',' ','▄','▌',' '},
            };
                    break;
                case 6:
                    masiv = new char[,]
            {
                {' ','▀','■',' ',' '},
                {' ','▌','█',' ',' '},
                {' ',' ','▄','▐',' '},
            };

                    break;
                case 8:
                    masiv = new char[,]
            {
                {' ','▄','■',' ',' '},
                {' ',' ','█','▌',' '},
                {' ','▌',' ','▄',' '},
            };

                    break;
                case 9:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▀','█',' ',' '},
                {' ','▐',' ','▀',' '},
            };

                    break;
                case 10:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▐','█','▄',' '},
                {' ',' ','▌',' ',' '},
            };
                    break;
                case 11:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▌','█','▄',' '},
                {' ',' ','▐',' ',' '},
            };
                    break;
                case 12:
                    masiv = new char[,]
            {
                {' ',' ','■',' ',' '},
                {' ','▀','█','▀',' '},
                {' ','▐',' ','▌',' '},
            };
                    Time = 0;
                    break;
                
            }
        }
        public PlayerCadrRigth()
        {
            GetCadr();
        }
    }
    class PlayerCadrLeft : IPlayerCadr
    {
        public char[,] masiv { get; set; }

        private int Time;
        public void GetCadr()
        {
            Time++;
            switch (Time)
            {
                case 1:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▀','█','▄',' '},
            {' ','▌','▐',' ',' '},
                    };
                    break;
                case 2:
                    masiv = new char[,]
                    {
            {' ','▄','■',' ',' '},
            {' ','▌','█',' ',' '},
            {' ',' ','▌','▀',' '},
                    };
                    break;
                case 3:
                    masiv = new char[,]
                    {
            {' ','▀','■',' ',' '},
            {' ','▐','█',' ',' '},
            {' ',' ','▌','▄',' '},
                    };
                    break;
                case 5:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ',' ','█',' ',' '},
            {' ','▐','▄',' ',' '},
                    };
                    break;
                case 6:
                    masiv = new char[,]
                    {
            {' ',' ','■','▀',' '},
            {' ',' ','█','▐',' '},
            {' ','▌','▄',' ',' '},
                    };
                    break;
                case 8:
                    masiv = new char[,]
                    {
            {' ',' ','■','▄',' '},
            {' ','▐','█',' ',' '},
            {' ','▄',' ','▐',' '},
                    };
                    break;
                case 9:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ',' ','█','▀',' '},
            {' ','▀',' ','▌',' '},
                    };
                    break;
                case 10:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▄','█','▌',' '},
            {' ',' ','▐',' ',' '},
                    };
                    break;
                case 11:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▄','█','▐',' '},
            {' ',' ','▌',' ',' '},
                    };
                    break;
                case 12:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▀','█','▀',' '},
            {' ','▐',' ','▌',' '},
                    };
                    Time = 0;
                    break;
            }

        }
        public PlayerCadrLeft()
        {
            GetCadr();
        }
    }
    class PlayerCadrUp : IPlayerCadr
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
            {' ',' ','■',' ',' '},
            {' ','▄','█','▀',' '},
                    };
                    break;

                // начало подъёма — голова поднялась
                case 2:

                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▄','█','▀',' '},
            {' ',' ','▌','▐',' '},
                    };
                    break;

                // пик подъёма — ноги подтянуты
                case 3:

                    masiv = new char[,]
                    {
            {' ',' ',' ',' ',' '},
            {' ',' ','■',' ',' '},
            {' ','▀','█','▄',' '},
                    };
                    break;
                case 4:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▀','█','▄',' '},
            {' ','▌','▐',' ',' '},
                    };
                    break;

                // удержание вверху (легкая поза)
                case 5:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ',' ','█',' ',' '},
            {' ',' ','▌',' ',' '},
                    };
                    break;

                // начало спуска — ноги снова появляются
                case 6:
                    masiv = new char[,]
                    {
            {' ','▄','■','▀',' '},
            {' ',' ','█',' ',' '},
            {' ','▐','▌',' ',' '},
                    };
                    break;
                case 8:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▄','█','▀',' '},
            {' ',' ','▌','▐',' '},
                    };
                    break;

                // возвращаемся в старт и сбрасываем таймер
                case 10:
                    masiv = new char[,]
                    {
            {' ','▀','■','▄',' '},
            {' ',' ','█',' ',' '},
            {' ',' ','▐','▌',' '},
                    };
                    Time = 0;
                    break;
            }

        }
        public PlayerCadrUp()
        {
            GetCadr();
        }
    }
    class PlayerCadrDown : IPlayerCadr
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
            {' ',' ','■',' ',' '},
            {' ','▀','█','▄',' '},
            {' ',' ','▌','▌',' '},
                    };
                    break;

                // начало подъёма — голова поднялась
                case 2:

                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▄','█','▀',' '},
            {' ',' ','▌','▐',' '},
                    };
                    break;

                // пик подъёма — ноги подтянуты
                case 3:
                    masiv = new char[,]
                    {
            {' ',' ','■','▄',' '},
            {' ',' ','█',' ',' '},
            {' ','▀','▌','▌',' '},
                    };
                    break;

                // удержание вверху (легкая поза)
                case 6:

                    masiv = new char[,]
                    {
            {' ',' ',' ',' ',' '},
            {' ',' ','■','▄',' '},
            {' ','▄','█',' ',' '},
                    };
                    
                    break;

                // начало спуска — ноги снова появляются
                case 7:
                    masiv = new char[,]
                    {
            {' ',' ','■',' ',' '},
            {' ','▀','█','▄',' '},
            {' ','▌','▐',' ',' '},
                    };
                    
                    break;
                case 8:
                    masiv = new char[,]
                    {
            {' ','▄','■',' ',' '},
            {' ',' ','█',' ',' '},
            {' ','▌','▐','▀',' '},
                    };
                    break;

                // возвращаемся в старт и сбрасываем таймер
                case 11:
                    masiv = new char[,]
                    {
            {' ',' ',' ',' ',' '},
            {' ','▄','■',' ',' '},
            {' ',' ','█','▄',' '},
                    };
                    break;
                case 12:
                    
                    Time = 0;
                    break;
            }
        }
        public PlayerCadrDown()
        {
            GetCadr();
        }
    }
}
