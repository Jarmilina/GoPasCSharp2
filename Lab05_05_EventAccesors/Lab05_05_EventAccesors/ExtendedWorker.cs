using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_05_EventAccesors
{
    class ExtendedWorker : Worker
    {
        public override void DoWork()
        {
            //base.DoWork();
            Console.WriteLine("My extended work");
            base.OnWorkDone(EventArgs.Empty);
        }
    }
}
