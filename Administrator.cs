using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class Administrator
    {
        public static Card card=null;

        public static void IssueCard(Card card)
        {
            Card.AddNewCardToFile(card);
        }

        public static List<Card> GetUnblockedCards()
        {
            List<Card> lCards = Card.GetCardList();

            List<Card> lUnblockedCard=new List<Card>();

            foreach(Card card in lCards)
            {
                if (card.Status.ToLower() == "unblocked")
                {
                    lUnblockedCard.Add(card);
                }
            }
            return lUnblockedCard;
        }

        public static List<Card> GetBlockedCard()
        {
            List<Card> lCards = Card.GetCardList();

            List<Card> lBlockedCard=new List<Card>();

            foreach(Card card in lCards)
            {
                if (card.Status.ToLower() == "blocked")
                {
                    lBlockedCard.Add(card);
                }
            }
            return lBlockedCard;
        }

        public static List<Card> GetAllCards()
        {
            return Card.GetCardList();
        }

        public static List<clsGlobal.stTransaction> GetAllTransactions()
        {
            return clsGlobal.GetAllTransactions();
        }
    }
}
