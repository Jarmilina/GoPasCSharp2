using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_04_UsingEvents
{
    class IntListWithChangedEvent : List<int>
    {
        //public EventHandler Changed;
        //public event EventHandler Changed;
        public event ChangedEventHandler Changed;

        public delegate void ChangedEventHandler(object sender, ChangedEventArgs e);

        //public delegate void EventHandler(Object sender, EventArgs e);

        new public void Add(int value)
        {
            base.Add(value);
            //OnChanged(EventArgs.Empty);
            OnChanged(new ChangedEventArgs(ChangedEventState.Added));
        }

        new public void Clear(int value)
        {
            base.Clear();
            //OnChanged(EventArgs.Empty);
            OnChanged(new ChangedEventArgs(ChangedEventState.Cleared));
        }

        new public int this[int index]
        {
            set
            {
                base[index] = value;
                //OnChanged(EventArgs.Empty);
                OnChanged(new ChangedEventArgs(ChangedEventState.Added));
            }
        }

        //void OnChanged(EventArgs e)
        void OnChanged(ChangedEventArgs e)
        {
            if (Changed != null)
            {
                Changed(this, e);
            }
        }
    }
}
