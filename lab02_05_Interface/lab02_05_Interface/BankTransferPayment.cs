using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab02_05_Interface
{
    class BankTransferPayment : IPayment
    {
        private string status = "Payment not processed";
        public void ProcessPayment()
        {
            status = "Payment processed via bank transfer";
            Console.WriteLine("Processing bank transfer paymnent...");
        }

        public string GetPaymentStatus()
        {
            return status;
        }
    }
}
