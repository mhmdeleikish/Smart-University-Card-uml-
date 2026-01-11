using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace Smart_University_Card
{
    public class Card
    {
        static  private string FileName = "cards.json";

        public int Number { get; set; }
        public double Balance { get; set; }
        public string Status { get; set; }
        public string UserID { get; set; }
        public string Type { get; set; }

        public Card(int Number, double Balance, string Type, string Status, string UserID)
        { 

            this.Number = Number;
            this.Balance = Balance;
            this.Status = Status;
            this.UserID = UserID;
            this.Type = Type;
        }

        static void _SaveCardInfoToFile(List<Card> lCards)
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Create))
            {
                JsonSerializer.Serialize(fs, lCards);
            }
        }

        static List<Card> _LoadCardInfoFromFile()
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Open,FileAccess.Read))
            {
                List<Card> cards = JsonSerializer.Deserialize<List<Card>>(fs) ?? new List<Card>();
                return cards;
            }
        }

        void _Update()
        {
            List<Card> lCards = _LoadCardInfoFromFile();

            for (int i = 0; i < lCards.Count; i++)
            {
                if (lCards[i].Number == this.Number)
                {
                    lCards[i]= this;
                   

                    break;
                }
            }

            _SaveCardInfoToFile(lCards);
        }

        public static void AddNewCardToFile(Card newcard)
        {
            List<Card> lCards = _LoadCardInfoFromFile();

            lCards.Add(newcard);

            using (FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Write))
            {
                JsonSerializer.Serialize(fs, lCards);
            }
        }

        public static Card Find(int CardNumber, string Type)
        {

            using (FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Read))
            {

                List<Card> lCards = JsonSerializer.Deserialize<List<Card>>(fs) ?? new List<Card>();

                foreach (Card card in lCards)
                {
                    if (card.Number == CardNumber && card.Type.ToLower() == Type.ToLower())
                    {
                        return card;
                    }
                }

                return new Card(0,0,"","","");
            }
        }

        public static Card Find(int CardNumber)
        {

            using (FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Read))
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                List<Card> lCards = JsonSerializer.Deserialize<List<Card>>(fs, options) ?? new List<Card>();

                foreach (Card card in lCards)
                {
                    if (card.Number == CardNumber)
                    {
                        return card;
                    }
                }

                return new Card(0, 0, "", "", "");
            }
        }

        bool IsEmpty()
        {
            return Number==0;
        }

        public bool IsBlocked()
        {
            return Status.ToLower() == "blocked";
        }

        public static bool IsCardExist(int CardNumber)
        {
            return Card.Find(CardNumber) != null;
        }

        public static List<Card> GetCardList()
        {
            return _LoadCardInfoFromFile();
        }

        public enum enSaveResults { svFaildEmptyObject = 0, svSucceeded = 1};
        public enSaveResults Save()
        {
            if (IsEmpty())
            {
                return enSaveResults.svFaildEmptyObject;
            }

            else
            {
                _Update();
                return enSaveResults.svSucceeded;
            }
        }

        public Card RechargeCard(double Amount)
        {
            Balance += Amount;

            return this;
        }

        public bool CheckBalance(double Amount)
        {
            return Balance >= Amount;
        }

        public Card DeductAmount(double Amount)
        {
            Balance -= Amount;

            return this;
        }
    }
}
