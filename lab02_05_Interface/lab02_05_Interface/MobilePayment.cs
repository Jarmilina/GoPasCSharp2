using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab02_05_Interface
{
    class MobilePayment : IPayment
    {
        private string status = "Payment not processed";

        public void ProcessPayment()
        {
            status = "Payment processed via mobile app";
            Console.WriteLine("Processing mobile payment...");
        }

        public string GetPaymentStatus()
        {
            return status;
        }
    }
}
