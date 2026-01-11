using Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Smart_University_Card.Card;

namespace Smart_University_Card
{
    internal class clsRechargeCard
    {
        static void _DisplayCardInfo(Card card)
        {
            Console.WriteLine("Card Information:");
            Console.WriteLine("*****************************************");
            Console.WriteLine($"Number  : {card.Number}");
            Console.WriteLine($"Balance : {card.Balance}");
            Console.WriteLine($"Type    : {card.Type}");
            Console.WriteLine($"Status  : {card.Status}");
            Console.WriteLine($"UserID  : {card.UserID}");
            Console.WriteLine("*****************************************");
        }

        public static void ShowRechargeCardScreen()
        {
            Console.Clear();

            if (Card.IsCardExist(clsGlobal.CurrentCard.Number))
            {
                _DisplayCardInfo(clsGlobal.CurrentCard);
            }
            else
            {
                Console.WriteLine("Card not found.");
                return;
            }

            Console.WriteLine("\nPlease enter a new balance : ");
            double newBalance = Convert.ToDouble(Console.ReadLine());

            clsGlobal.CurrentCard.RechargeCard(newBalance);

            Card.enSaveResults SaveResult;
            SaveResult = clsGlobal.CurrentCard.Save();


            if (SaveResult == enSaveResults.svSucceeded)
            {
                Console.WriteLine("The card has been recharged successfully.\n");
                Console.WriteLine($"The New Balance is  : {clsGlobal.CurrentCard.Balance}");
            }
            else
            {
                Console.WriteLine("Can not recgarge your card...:-(");
            }

            //if (clsGlobal.CurrentCard.Type == "Student")
           // {
                Console.WriteLine("Please enter the transaction ID : ");
                int TransactionID = Convert.ToInt32(Console.ReadLine());

                clsGlobal.stTransaction transaction = new clsGlobal.stTransaction
                {
                    TransactionID = TransactionID,
                    CardNumber = clsGlobal.CurrentCard.Number,
                    Type = "Recharge",
                    Amount = newBalance
                };

                clsGlobal.SaveTransactionsToFile(transaction);
           // }
        }
    }
}
