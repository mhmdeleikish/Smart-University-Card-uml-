using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    public class clsGlobal
    {
        public static Card CurrentCard =null;

        public struct stTransaction
        {
            public int TransactionID { get; set; }
            public int CardNumber { get; set; }
            public string Type { get; set; }
            public double Amount { get; set; }
        }

        static List<stTransaction> _LoadTransactionsFromFile()
        {
            using (FileStream fs = new FileStream("transactions.json", FileMode.Open, FileAccess.Read))
            {
                List<stTransaction> transactions = JsonSerializer.Deserialize<List<stTransaction>>(fs) ?? new List<stTransaction>();
                return transactions;
            }
        }

        public static void SaveTransactionsToFile(stTransaction Transaction)
        {
            List<stTransaction> existingTransactions = _LoadTransactionsFromFile();

            existingTransactions.Add(Transaction);

            using (FileStream fs = new FileStream("transactions.json", FileMode.Create,FileAccess.Write))
            {
                JsonSerializer.Serialize(fs, existingTransactions);
            }
        }

        public static List<stTransaction> GetTransactionsByCardNumber(int CardNumber)
        {
            List<stTransaction> allTransactions = _LoadTransactionsFromFile();
            List<stTransaction> transactionsByCard = new List<stTransaction>();
            foreach (stTransaction st in allTransactions)
            {
                if (st.CardNumber == CardNumber)
                {
                    transactionsByCard.Add(st);
                }
            }
            return transactionsByCard;
        }

        public static List<stTransaction> GetAllTransactions()
        {
            return _LoadTransactionsFromFile();
        }
    }
}
