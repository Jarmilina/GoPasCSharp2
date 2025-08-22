using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab02_05_Interface
{
    class CardPayment : IPayment
    {
        private string status = "Payment not processed";

        void IPayment.ProcessPayment()
        {
            status = "Payment processed via card";
            Console.WriteLine("Processing card payment...");
        }

        string IPayment.GetPaymentStatus()
        {
            return status;
        }
    }
}
