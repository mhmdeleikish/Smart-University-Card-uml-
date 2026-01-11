using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsPayForBusRideScreen
    {
        static int _TripPrice= 0;
        static void _DisplayAvailableTracks()
        {
            Console.WriteLine("===================================");
            Console.WriteLine("         Bus Tracks                ");
            Console.WriteLine("===================================");
            Console.WriteLine("Track1 --> [origin]: main gate  [destination]: Northern buildings (cost: 3 JD).");
            Console.WriteLine("Track2 --> [origin]: main gate  [destination]: Southern buildings (cost: 4 JD).");
            Console.WriteLine("Track3 --> [origin]: main gate  [destination]: Library            (cost: 5 JD).");
            Console.WriteLine("===================================");
        }

        static void _CheckCardBalance()
        {
            if (clsGlobal.CurrentCard.CheckBalance(_TripPrice))
            {
                clsGlobal.CurrentCard.DeductAmount(_TripPrice);

                Card.enSaveResults SaveResult;
                SaveResult = clsGlobal.CurrentCard.Save();

                if (SaveResult == Card.enSaveResults.svSucceeded)
                {
                    Console.WriteLine($"\nPayment of {_TripPrice} JD successful. Your new balance is {clsGlobal.CurrentCard.Balance} JD.");
                }
                else
                {
                    Console.WriteLine("\nPayment failed. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("\nInsufficient balance on your card. Please recharge your card and try again.");
                return;
            }
        }

        static void _CalculateTotalPrice(string DesChoice)
        {
            switch (DesChoice)
            {
                case "NB":
                    _TripPrice += 3;
                    break;
                case "SB":
                    _TripPrice += 4;
                    break;
                case "Library":
                    _TripPrice += 5;
                    break;
                default:
                    Console.WriteLine("Invalid destination selected.");
                    return;
            }
        }

        public static void ShowPayForBusRideScreen()
        {
            _DisplayAvailableTracks();

            Console.WriteLine("\nEnter a destination : ");
            string? DesChoice = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(DesChoice))
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            _CalculateTotalPrice(DesChoice);

            _CheckCardBalance();

            Console.WriteLine("\nPlease enter the transaction ID : ");
            int TransactionID = Convert.ToInt32(Console.ReadLine());

            clsGlobal.stTransaction transaction = new clsGlobal.stTransaction
            {
                TransactionID = TransactionID,
                CardNumber = clsGlobal.CurrentCard.Number,
                Type = "Payment",
                Amount = _TripPrice
            };

            clsGlobal.SaveTransactionsToFile(transaction);
        }
    }
}
