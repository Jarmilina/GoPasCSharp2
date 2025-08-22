using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_01_2_PartialClasses
{
    //class Player : IPlayable
    //{
    //    public void Play()
    //    {

    //    }

    //    public void Stop()
    //    {

    //    }
    //}

    partial class Player : IPlayable
    {
        public void Play()
        {
            onPlayBegin();
            //playing
            onPlayEnd();
        }
        partial void onPlayBegin();
        partial void onPlayEnd();
    }
    //partial class Player : IPlayable
    partial class Player : GenericPlayer
    {
        public void Stop()
        {

        }
    }

    partial class Player
    {
        partial void onPlayBegin()
        {
            Console.WriteLine("Play Begin");
        }
        partial void onPlayEnd()
        {
            Console.WriteLine("Play End");
        }
    }
}
