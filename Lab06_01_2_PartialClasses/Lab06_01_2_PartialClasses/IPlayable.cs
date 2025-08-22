using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_01_2_PartialClasses
{
    partial interface IPlayable
    {
        void Play();
    }

    partial interface IPlayable
    {
        void Stop();
    }
}
