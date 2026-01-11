using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Smart_University_Card
{
    internal class clsPayForCafeteriaScreen
    {
        static int TotalPrice = 0;

        enum enMenuOptions
        {
            eStack = 1,eSoup = 2,eSandwich = 3,eSalad = 4,
            eTea = 5,eJuice = 6,eCake = 7,eWater = 8,
        }
        
        static void _DisplayFoodItem()
        {
            Console.WriteLine("===================================");
            Console.WriteLine("         Food Menu              ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Stack (8 JD)   [2] Soup  (2 JD)    [3] Sandwich (3 JD)   [4] Salad (4 JD).");
            Console.WriteLine("[5] Tea   (2 JD)   [6] Juice (3 JD)    [7] Cake     (5 JD)   [8] Water (1 JD).");
            Console.WriteLine("===================================");
        }

        static void _CalculatePrice(enMenuOptions option)
        {
            switch (option)
            {
                case enMenuOptions.eStack:
                    TotalPrice+=8;

                    break;
                
                case enMenuOptions.eSoup:
                    TotalPrice+=2;
                
                    break;
                
                case enMenuOptions.eSandwich:
                    TotalPrice+=3;
                
                    break;
                
                case enMenuOptions.eSalad:
                    TotalPrice+=4;
                
                    break;
                
                case enMenuOptions.eTea:
                    TotalPrice+=2;
                
                    break;
                
                case enMenuOptions.eJuice:
                    TotalPrice+=3;
                    break;
                case enMenuOptions.eCake:
                    TotalPrice+=5;
                
                    break;
                
                case enMenuOptions.eWater:
                    TotalPrice+=1;
                
                    break;
            }
        }

        static void _CheckCardBalance()
        {
            if (clsGlobal.CurrentCard.CheckBalance(TotalPrice))
            {
                clsGlobal.CurrentCard.DeductAmount(TotalPrice);

                Card.enSaveResults SaveResult;
                SaveResult = clsGlobal.CurrentCard.Save();

                if (SaveResult == Card.enSaveResults.svSucceeded)
                {
                    Console.WriteLine($"\nPayment of {TotalPrice} JD successful. Your new balance is {clsGlobal.CurrentCard.Balance} JD.");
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

        public static void ShowPayForCafeteriaScreen()
        {
            _DisplayFoodItem();
            
            int option = 0;
            char AddMore= 'y';

            while (AddMore == 'y' || AddMore == 'Y')
            {
                do
                {
                    Console.Write("Please select an item by entering the corresponding number (1-8): ");
                    option = Convert.ToInt32(Console.ReadLine());

                } while (option < 1 || option > 8);

                _CalculatePrice((enMenuOptions)option);

                Console.Write("Do you want to order more items? (y/n): ");
                AddMore = Convert.ToChar(Console.ReadLine());

                Console.WriteLine();
            }

            _CheckCardBalance();

            Console.WriteLine("Please enter the transaction ID : ");
            int TransactionID = Convert.ToInt32(Console.ReadLine());

            clsGlobal.stTransaction transaction = new clsGlobal.stTransaction
            {
                TransactionID = TransactionID,
                CardNumber = clsGlobal.CurrentCard.Number,
                Type = "Payment",
                Amount = TotalPrice
            };

            clsGlobal.SaveTransactionsToFile(transaction);
        }
    }
}
