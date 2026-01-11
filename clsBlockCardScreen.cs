using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsBlockCardScreen
    {
        static int _ReadNumber(string Message)
        {
            int Number = 0;

            do
            {
                Console.WriteLine(Message);
                Number = Convert.ToInt32(Console.ReadLine());

            } while (Number < 0);

            return Number;
        }
        static void _DisplayCardInfo(Card card)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($"Number  : {card.Number}");
            Console.WriteLine($"Balance : {card.Balance}");
            Console.WriteLine($"Type    : {card.Type}");
            Console.WriteLine($"Status  : {card.Status}");
            Console.WriteLine($"User ID : {card.UserID}");
            Console.WriteLine("===========================================\n");
        }
        public static void ShowBlcokCardScreen()
        {
            List<Card> lUnblockedCards = Administrator.GetUnblockedCards();

            foreach (Card card in lUnblockedCards)
            {
                _DisplayCardInfo(card);
            }

            int CardNumber = _ReadNumber("Please enter the card number to block: ");

            foreach (Card card in lUnblockedCards)
            {
                if(card.Number==CardNumber)
                {
                    card.Status = "Blocked";
                    card.Save();
                    break;
                }
            }
           
            Console.WriteLine("Card Blocked Successfuly:-)");
        }
    }
}
