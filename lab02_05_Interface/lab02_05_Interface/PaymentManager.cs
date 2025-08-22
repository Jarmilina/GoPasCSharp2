using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab02_05_Interface
{
    class PaymentManager
    {
        private readonly List<IPayment> _paymentHistory = new List<IPayment>();
        public void ProcessPayments(IPayment payment)
        {
            payment.ProcessPayment();
            Console.WriteLine("Payment Status: " + payment.GetPaymentStatus());
            _paymentHistory.Add(payment);
        }
        public void ShowPaymentHistory()
        {
            Console.WriteLine("\nPayment History: ");
            foreach (var payment in _paymentHistory)
            {
                Console.WriteLine(payment.GetPaymentStatus());
            }
        }
    }
}
