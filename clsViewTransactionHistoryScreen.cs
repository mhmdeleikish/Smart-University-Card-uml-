using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsViewTransactionHistoryScreen
    {
        static void _DisplayTransaction(clsGlobal.stTransaction transaction)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($"Transaction ID   : {transaction.TransactionID}");
            Console.WriteLine($"Card Number      : {transaction.CardNumber}");
            Console.WriteLine($"Transaction Type : {transaction.Type}");
            Console.WriteLine($"Amount           : {transaction.Amount}");
            Console.WriteLine("===========================================\n");
        }

        public static void ShowViewTransactionHistoryScreen()
        {
            Console.Clear();

            List<clsGlobal.stTransaction> transactions = clsGlobal.GetTransactionsByCardNumber(clsGlobal.CurrentCard.Number);

            Console.WriteLine($"Number of Transaction related to the currently logged-in student ( {transactions.Count} ) transaction(s)\n\n");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found for this card.");
                return;
            }

            Console.WriteLine("Transaction History: \n");
            foreach (clsGlobal.stTransaction st in transactions)
            {
                _DisplayTransaction(st);
            }
        }
    }
}
