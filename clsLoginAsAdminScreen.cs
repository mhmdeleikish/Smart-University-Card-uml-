using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsLoginAsAdminScreen
    {
        enum enLoginAsAdminMenuOptions
        {
            eIssueCard = 1,
            eBlockCard = 2,
            eUnblockCard = 3,
            eViewAllCards = 4,
            eViewAllTransactions = 5,
            eBackToMainMenu = 6
        }

        static int _ReadOption(string Message)
        {
            int option;
            do
            {
                Console.Write(Message);
                option = Convert.ToInt32(Console.ReadLine());

            } while (option < 0 || option > 6);

            return option;
        }

        static void _ShowIssueCardScreen()
        {
            //Console.WriteLine("Issue Card screen will be here...");
            clsIssueCardScreen.ShowIssueCardScreen();   
        }

        static void _ShowBlockCardScreen()
        {
            //Console.WriteLine("Block Card screen will be here...");
            clsBlockCardScreen.ShowBlcokCardScreen();
        }

        static void _ShowUnblockCardScreen()
        {
            //Console.WriteLine("Unblock Card screen will be here...");
            clsUnblockedCardScreen.ShowUnblockedCardScreen();
        }

        static void _ShowViewAllCardScreen()
        {
            //Console.WriteLine("View All Card screen will be here...");
            clsViewAllCardsScreen.ShowViewAllCardsScreen();
        }

        static void _ShowViewAllTransactionScreen()
        {
            //Console.WriteLine("View All Transactions screen will be here...");
            clsViewAllTransactionsScreen.ShowViewAllTransactionsScreen();
        }

        static void _GoBackToAdminMenue()
        {
            Console.WriteLine("\n\tPress any key to go back to Main Menue...\n");

            Console.ReadKey();
            ShowLoginAsAdminScreen();
        }

        static void _PerformMainMenuOption(enLoginAsAdminMenuOptions option)
        {
            switch (option)
            {
                case enLoginAsAdminMenuOptions.eIssueCard:
                    Console.Clear();

                    _ShowIssueCardScreen();
                    _GoBackToAdminMenue();

                    break;
                
                case enLoginAsAdminMenuOptions.eBlockCard:
                    Console.Clear();
                
                    _ShowBlockCardScreen();
                    _GoBackToAdminMenue();
                    
                    break;
                
                case enLoginAsAdminMenuOptions.eUnblockCard:
                    Console.Clear();
                
                    _ShowUnblockCardScreen();
                    _GoBackToAdminMenue();
                    
                    break;
                
                case enLoginAsAdminMenuOptions.eViewAllCards:
                    Console.Clear();
                
                    _ShowViewAllCardScreen();
                    _GoBackToAdminMenue();
                    
                    break;
                
                case enLoginAsAdminMenuOptions.eViewAllTransactions:
                    Console.Clear();
                
                    _ShowViewAllTransactionScreen();
                    _GoBackToAdminMenue();
                    
                    break;
                
                case enLoginAsAdminMenuOptions.eBackToMainMenu:
                    Console.Clear();
                    
                    clsMainMenuScreen.ShowMainMenuScreen();
                    
                    break;
            }
        }
        public static void ShowLoginAsAdminScreen()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("        Login As Admin             ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Issue Card .");
            Console.WriteLine("[2] Block Card .");
            Console.WriteLine("[3] Unblock Card .");
            Console.WriteLine("[4] View All Cards.");
            Console.WriteLine("[5] View All Transactions.");
            Console.WriteLine("[6] Back to main login screen . ");
            Console.WriteLine("===================================");
            _PerformMainMenuOption((enLoginAsAdminMenuOptions)_ReadOption("Enter your choice : "));
        }
    }
}
