using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{

    internal class clsViewAllTransactionsScreen
    {
        static void _DisplayTransactionRecord(clsGlobal.stTransaction transaction)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($"Transaction ID   : {transaction.TransactionID}");
            Console.WriteLine($"Card Number      : {transaction.CardNumber}");
            Console.WriteLine($"Transaction Type : {transaction.Type}");
            Console.WriteLine($"Amount           : {transaction.Amount}");
            Console.WriteLine("===========================================\n\n");
        }
        public static void ShowViewAllTransactionsScreen()
        {
            List<clsGlobal.stTransaction> lAllTransactions = clsGlobal.GetAllTransactions();

            foreach (clsGlobal.stTransaction transaction in lAllTransactions)
            {
                if (transaction.Type == "Recharge")
                {
                    Console.WriteLine("Recharge Transaction:");
                    _DisplayTransactionRecord(transaction);
                }
            }

            foreach (clsGlobal.stTransaction transaction in lAllTransactions)
            {
                if (transaction.Type == "Attendance")
                {
                    Console.WriteLine("Attendance Transaction:");
                    _DisplayTransactionRecord(transaction);
                }
            }

            foreach (clsGlobal.stTransaction transaction in lAllTransactions)
            {
                if (transaction.Type == "Payment")
                {
                    Console.WriteLine("Payment Transaction:");
                    _DisplayTransactionRecord(transaction);
                }
            }

        }
    }
}
