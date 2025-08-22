using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_04_UsingEvents
{
    class ChangedEventArgs : EventArgs
    {
        public ChangedEventState ChangedState { get; set; }

        public ChangedEventArgs(ChangedEventState changedState)
        {
            this.ChangedState = changedState;
        }
    }
}
