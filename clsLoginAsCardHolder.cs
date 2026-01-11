using Smart_University_Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsLoginAsCardHolder
    {
        enum enLoginAsCardHolderMenuOptions
        {
            eLoginAsStudent = 1,
            eLoginAsFacultyMember = 2,
            eBackToMainMenu = 3
        }

        static void _ShowLoginAsStudentScreen()
        {
            //Console.WriteLine("Login As student screen will be here...");
            clsStudentMenuScreen.ShowStudentMenuScreen();
        }

        static void _ShowLoginAsFacultyMemberScreen()
        {
            //Console.WriteLine("Login As Faculty Member screen will be here...");
            clsFacultyMenuScreen.ShowFacultyMenuScreen();
        }

        static void _PerformMainMenuOption(enLoginAsCardHolderMenuOptions option)
        {
            switch (option)
            {
                case enLoginAsCardHolderMenuOptions.eLoginAsStudent:
                    Console.Clear();
                   
                    _ShowLoginAsStudentScreen();
                    
                    break;

                case enLoginAsCardHolderMenuOptions.eLoginAsFacultyMember:
                    Console.Clear();
                    
                    _ShowLoginAsFacultyMemberScreen();
                    
                    break;
                
                case enLoginAsCardHolderMenuOptions.eBackToMainMenu:
                    Console.Clear();
                
                    clsMainMenuScreen.ShowMainMenuScreen();
                    
                    break;
            }
        }
        public static void ShowLoginAsCardHolderScreen()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("            Card Holder            ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Login as Student .");
            Console.WriteLine("[2] Login as Faculty Member .");
            Console.WriteLine("[3] Back to main login screen . ");
            Console.WriteLine("===================================");
            Console.WriteLine("Enter your choice : ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Hmm , you'r tying to login as student\n\n");

                Console.Write("Please enter avalid card number : ");
                int cardnumber = Convert.ToInt32(Console.ReadLine());

                clsGlobal.CurrentCard = Card.Find(cardnumber,"Student");

                if (clsGlobal.CurrentCard != null)
                {
                    if (clsGlobal.CurrentCard.IsBlocked())
                    {
                        Console.WriteLine("Your card is blocked. Please contact the administration.");
                        return;
                    }
                    _PerformMainMenuOption((enLoginAsCardHolderMenuOptions)1);
                }
                else
                {
                    Console.WriteLine("Invalid card number or card type.");
                }
            }

            else if (choice == 2)
            {
                Console.WriteLine("Hmm , you'r tying to login as Faculty member\n\n");

                Console.Write("Please enter avalid card number : ");
                int cardnumber = Convert.ToInt32(Console.ReadLine());

                clsGlobal.CurrentCard = Card.Find(cardnumber, "Faculty member");

                if (clsGlobal.CurrentCard != null)
                {
                    if (clsGlobal.CurrentCard.IsBlocked())
                    {
                        Console.WriteLine("Your card is blocked. Please contact the administration.");
                        return;
                    }
                    _PerformMainMenuOption((enLoginAsCardHolderMenuOptions)2);
                }
                else
                {
                    Console.WriteLine("Invalid card number or card type.");
                }
            }

            else 
            {
                _PerformMainMenuOption((enLoginAsCardHolderMenuOptions)3);
            }
        }
    }
}
