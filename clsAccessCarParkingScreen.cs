using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsAccessCarParkingScreen
    {
        static int _totalFee = 0;
       
        static void _DisplayCarParkingService()
        {
            Console.WriteLine("===================================");
            Console.WriteLine("       Car Parking Service         ");
            Console.WriteLine("===================================");
            Console.WriteLine("1st hour : 5JD .");
            Console.WriteLine("2nd hour : 4JD .");
            Console.WriteLine("3rd hour : 3JD .");
            Console.WriteLine("4th hour : 2JD .");
            Console.WriteLine("5th hour : 1JD .");
            Console.WriteLine("===================================");
        }

        static void _CheckBalance()
        {
            if (clsGlobal.CurrentCard.CheckBalance(_totalFee))
            {
                clsGlobal.CurrentCard.DeductAmount(_totalFee);

                Card.enSaveResults SaveResult;
                SaveResult = clsGlobal.CurrentCard.Save();
                
                if (SaveResult == Card.enSaveResults.svSucceeded)
                {
                    Console.WriteLine();
                    Console.WriteLine($"\nPayment of {_totalFee} JD successful. Your new balance is {clsGlobal.CurrentCard.Balance} JD.");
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

        static void _CalculateParkingFee(int hours)
        {
            switch(hours)
            {
                case 1:
                    _totalFee  = 5;

                    break;
                case 2:
                    _totalFee  = 5+4;
                    
                    break;
                case 3:
                    _totalFee  = 5+4+3;
                    
                    break;
                case 4:
                    _totalFee  = 5+4+3+2;
                    
                    break;
                case 5:
                    _totalFee  = 5+4+3+2+1;
                    
                    break;

            }
        }

        public static void ShowAccessCarParkingScreen()
        {
            Console.Clear();

            _DisplayCarParkingService();

            Console.WriteLine("\nPlease enter the number of hours you want to park your car : ");
            int hours = Convert.ToInt32(Console.ReadLine());

            if (hours > 0 && hours < 6)
            {
                _CalculateParkingFee(hours);

                Console.WriteLine($"a {hours}-hour parking costs {_totalFee} JD");

                _CheckBalance();
            }
            else
            {
                Console.WriteLine("Above 5 hours for free.");

                _CheckBalance();
            }

            Console.WriteLine("\nPlease enter the transaction ID : ");
            int TransactionID = Convert.ToInt32(Console.ReadLine());

            clsGlobal.stTransaction transaction = new clsGlobal.stTransaction
            {
                TransactionID = TransactionID,
                CardNumber = clsGlobal.CurrentCard.Number,
                Type = "Payment",
                Amount = _totalFee
            };

            clsGlobal.SaveTransactionsToFile(transaction);
        }
    }
}
