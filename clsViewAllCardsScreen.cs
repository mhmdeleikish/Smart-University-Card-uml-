using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsViewAllCardsScreen
    {
        static void _DisplayCardInfo(Card card)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($"Number  : {card.Number}");
            Console.WriteLine($"Balance : {card.Balance}");
            Console.WriteLine($"Type    : {card.Type}");
            Console.WriteLine($"Status  : {card.Status}");
            Console.WriteLine($"User ID : {card.UserID}");
            Console.WriteLine("===========================================\n\n");
        }

        public static void ShowViewAllCardsScreen()
        {
            List<Card> lAllCards = Administrator.GetAllCards();

            foreach (Card card in lAllCards)
            {
                if (card.Type == "Faculty member")
                {
                    Console.WriteLine("Faculty Members Card:");
                    _DisplayCardInfo(card);
                }
            }

            foreach (Card card in lAllCards)
            {
                if (card.Type == "Student")
                {
                    Console.WriteLine("Studnet Card:");
                    _DisplayCardInfo(card);
                }
            }
        }
    }
}
