using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsMainMenuScreen
    {
        enum enMainMenuOptions
        {
            LoginAsAdmin = 1,
            LoginAsCardHolder = 2,
            Exit = 3
        }
        static int _ReadOption(string Message)
        {
            int option;
            do
            {
                Console.Write(Message);
                option = Convert.ToInt32(Console.ReadLine());

            } while (option<0 || option>3);

            return option;
        }

        static void _ShowLoginAsAdminScreen()
        {
            //Console.WriteLine("Login As admin screen will be here...");
            clsLoginAsAdminScreen.ShowLoginAsAdminScreen();
        }

        static void _ShowLoginAsCardHolderScreen()
        {
            //Console.WriteLine("Login As card holder screen will be here...");
            clsLoginAsCardHolder.ShowLoginAsCardHolderScreen();
        }
        static void _Exit()
        {
            Environment.Exit(0);
        }

        static void _GoBackToMainMenue()
        {
            Console.WriteLine("\n\tPress any key to go back to Main Menue...\n");

            Console.ReadKey();
            ShowMainMenuScreen();
        }

        static void _PerformMainMenuOption(enMainMenuOptions option)
        {
            switch (option)
            {
                case enMainMenuOptions.LoginAsAdmin:
                    Console.Clear();

                    _ShowLoginAsAdminScreen();
                    _GoBackToMainMenue();

                    break;

                case enMainMenuOptions.LoginAsCardHolder:
                    Console.Clear();

                    _ShowLoginAsCardHolderScreen();
                    _GoBackToMainMenue();

                    break;

                case enMainMenuOptions.Exit:
                    _Exit();

                    break;
            }
        }
        public static void ShowMainMenuScreen()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("      Smart University Card       ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Login As Admin");
            Console.WriteLine("[2] Login As Card Holder");
            Console.WriteLine("[3] Exit");
            Console.WriteLine("===================================");
            _PerformMainMenuOption((enMainMenuOptions)_ReadOption("Enter your choice : "));
        }
    }
}
