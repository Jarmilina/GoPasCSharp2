
using lab02_05_Interface;

//CardPayment cardPayment = new CardPayment();

//IPayment payment = (IPayment)cardPayment;
//payment.ProcessPayment();

//BankTransferPayment bankTransferPayment = new BankTransferPayment();
////payment = (IPayment)bankTransferPayment;
////payment.ProcessPayment();
//bankTransferPayment.ProcessPayment();

var paymentManager = new PaymentManager();
var cardPayment = new CardPayment();
var bankTransferPayment = new BankTransferPayment();

paymentManager.ProcessPayments(cardPayment);
paymentManager.ProcessPayments(bankTransferPayment);
paymentManager.ShowPaymentHistory();

paymentManager.ProcessPayments(new MobilePayment());