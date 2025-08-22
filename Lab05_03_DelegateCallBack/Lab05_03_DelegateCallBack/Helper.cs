using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_02_DelegateCallBack
{
    class Helper
    {
        public static event WorkCompletedCallBack CallBack;

        public static void DoWork()
        {
            Console.WriteLine("Doing my work");
            System.Threading.Thread.Sleep(3000);
            if (CallBack != null)
            {
                CallBack(string.Format("{0} [{1}]", "Hello world", DateTime.Now.ToLongTimeString()));
            }
        }
    }
}
