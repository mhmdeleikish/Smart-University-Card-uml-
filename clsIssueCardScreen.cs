using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsIssueCardScreen
    {
        static int _ReadNumber(string Message)
        {
            int Number = 0;

            do
            {
                Console.WriteLine(Message);
                Number=Convert.ToInt32(Console.ReadLine());

            } while (Number<0);

            return Number;
        }

        static string _ReadTextMessage(string Message)
        {
            string Text = "";
            
            do
            {
                Console.WriteLine(Message);
                Text = Console.ReadLine();

            } while (Text == "");

            return Text;
        }
        public static void ShowIssueCardScreen()
        {

            
            int CardNumber = _ReadNumber("Please enter the card number: ");

            while(Card.IsCardExist(CardNumber))
            {
                Console.WriteLine("Card Number already exists, please enter a different card number.");
                CardNumber = _ReadNumber("Please enter the card number: ");
            }

            string CardType = _ReadTextMessage("Please enter the card type : ");

            string UserID = _ReadTextMessage("Please enter the User ID");

            Card NewCard = new Card(CardNumber,50,CardType,"Unblocked",UserID);

            Administrator Administrator = new Administrator();
            Administrator.IssueCard(NewCard);

            Console.WriteLine("Card Added Successfuly:-)");

        }
    }
}
