using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsUnblockedCardScreen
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
        public static void ShowUnblockedCardScreen()
        {
            List<Card> lBlockedCard = Administrator.GetBlockedCard();

            foreach (Card card in lBlockedCard)
            {
                _DisplayCardInfo(card);
            }

            int CardNumber = _ReadNumber("Please enter the card number to unblock: ");

            foreach (Card card in lBlockedCard)
            {
                if(card.Number==CardNumber)
                {
                    card.Status = "Unblocked";
                    card.Save();
                    break;
                }
            }

            Console.WriteLine("Card Unblocked Successfuly:-)");
        }
    }
}
