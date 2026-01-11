using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsStudentMenuScreen
    {
        enum enStudentMenuOptions
        {
            eRechargeCard = 1,
            eRecordLectureAttendance = 2,
            ePayForCafeteria = 3,
            ePayForBusRide = 4,
            eViewTransactionHistory = 5,
            eLogout = 6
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

        static void _ShowRechargeCardScreen()
        {
            //Console.WriteLine("Recharge Card Screen will be here...");
            clsRechargeCard.ShowRechargeCardScreen();
        }

        static void _ShowRecordLectureAttendanceScreen()
        {
            //Console.WriteLine("Record Lecture Attendance  screen will be here...");
            clsRecordLectureAttendanceScreen.ShowRecordLectureAttendanceScreen();
        }

        static void _ShowPayForCafeteriaScreen()
        {
            //Console.WriteLine("Pay For Cafeteria  screen will be here...");
            clsPayForCafeteriaScreen.ShowPayForCafeteriaScreen();
        }

        static void _ShowPayForBusRideScreen()
        {
            //Console.WriteLine("Pay For Bus Ride screen will be here...");
            clsPayForBusRideScreen.ShowPayForBusRideScreen();
        }

        static void _ShoweViewTransactionHistoryScreen()
        {
            //Console.WriteLine("View Transaction History screen will be here...");
            clsViewTransactionHistoryScreen.ShowViewTransactionHistoryScreen();
        }

        static void _GoBackToStudentMenue()
        {
            Console.WriteLine("\n\tPress any key to go back to Main Menue...\n");

            Console.ReadKey();
            ShowStudentMenuScreen();
        }

        static void _PerformStudentMenuOption(enStudentMenuOptions option)
        {
            switch (option)
            {
                case enStudentMenuOptions.eRechargeCard:
                    Console.Clear();
                  
                    _ShowRechargeCardScreen();
                    _GoBackToStudentMenue();
                    
                    break;
                
                case enStudentMenuOptions.eRecordLectureAttendance:
                    Console.Clear();
                
                    _ShowRecordLectureAttendanceScreen();
                    _GoBackToStudentMenue();
                    
                    break;
                
                case enStudentMenuOptions.ePayForCafeteria:
                    Console.Clear();
                
                    _ShowPayForCafeteriaScreen();
                    _GoBackToStudentMenue();
                    
                    break;
                
                case enStudentMenuOptions.ePayForBusRide:
                    Console.Clear();
                
                    _ShowPayForBusRideScreen();
                    _GoBackToStudentMenue();
                    
                    break;
                
                case enStudentMenuOptions.eViewTransactionHistory:
                    Console.Clear();
                
                    _ShoweViewTransactionHistoryScreen();
                    _GoBackToStudentMenue();
                    
                    break;
                
                case enStudentMenuOptions.eLogout:
                    Console.Clear();
                
                    clsLoginAsCardHolder.ShowLoginAsCardHolderScreen();
                    
                    break;
            }
        }
        public static void ShowStudentMenuScreen()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("         Student Menu              ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Recharge card .");
            Console.WriteLine("[2] Record lecture attendance .");
            Console.WriteLine("[3] Pay for cafeteria .");
            Console.WriteLine("[4] Pay for bus ride . ");
            Console.WriteLine("[5] View transaction history . ");
            Console.WriteLine("[6] Logout . ");
            Console.WriteLine("===================================");
            _PerformStudentMenuOption((enStudentMenuOptions)_ReadOption("Enter your choice : "));
        }
    }
}

