using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_05_EventAccesors
{
    class Worker
    {
        public event EventHandler WorkDone
        {
            add
            {
                if (handler == null)
                {
                    handler += value;
                }
                else
                {
                    throw new InvalidOperationException("Only one registration is allowed");
                }
            }
            remove { handler -= value; }
        }

        private EventHandler handler;

        //public void DoWork()
        public virtual void DoWork()
        {
            Console.WriteLine("Work");
            ////if (WorkDone != null)
            ////{
            ////    WorkDone(this, EventArgs.Empty);
            ////}
            //if (handler != null)
            //{
            //    handler(this, EventArgs.Empty);
            //}
            OnWorkDone(EventArgs.Empty);
        }

        protected virtual void OnWorkDone(EventArgs e)
        {
            if (handler != null)
            {
                handler(this, e);
            }
        }
    }
}
