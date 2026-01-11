using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsFacultyMenuScreen
    {
        enum enFacultyMenuOptions
        {
            eRechargeCard = 1,
            eAccessCarParking = 2,
            eGenerateAttendanceReport = 3,
            eLogout = 4
        }

        static int _ReadOption(string Message)
        {
            int option;
            do
            {
                Console.Write(Message);
                option = Convert.ToInt32(Console.ReadLine());

            } while (option < 0 || option > 4);

            return option;
        }

        static void _ShowRechargeCardScreen()
        {
            //Console.WriteLine("Recharge Card Screen will be here...");
            clsRechargeCard.ShowRechargeCardScreen();
        }

        static void _ShowAccessCarParkingScreen()
        {
            //Console.WriteLine("Access Car Parking screen will be here...");
            clsAccessCarParkingScreen.ShowAccessCarParkingScreen();
        }

        static void _ShowGenerateAttendanceReportScreen()
        {
            //Console.WriteLine("Generate Attendance Report screen will be here...");
            clsGenerateAttendanceReportScreen.ShowGenerateAttendanceReportScreen();
        }

        static void _GoBackToFacultyMenue()
        {
            Console.WriteLine("\n\tPress any key to go back to Main Menue...\n");

            Console.ReadKey();
            ShowFacultyMenuScreen();
        }

        static void _PerformFacultyMenuOption(enFacultyMenuOptions option)
        {
            switch (option)
            {
                case enFacultyMenuOptions.eRechargeCard:
                    Console.Clear();
                   
                    _ShowRechargeCardScreen();
                    _GoBackToFacultyMenue();
                    
                    break;
                
                case enFacultyMenuOptions.eAccessCarParking:
                    Console.Clear();
                
                    _ShowAccessCarParkingScreen();
                    _GoBackToFacultyMenue();
                    
                    break;
                
                case enFacultyMenuOptions.eGenerateAttendanceReport:
                    Console.Clear();
                
                    _ShowGenerateAttendanceReportScreen();
                    _GoBackToFacultyMenue();
                    
                    break;
                
                case enFacultyMenuOptions.eLogout:
                    Console.Clear();
                
                    clsLoginAsCardHolder.ShowLoginAsCardHolderScreen();
                    
                    break;
            }
        }
        public static void ShowFacultyMenuScreen()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("         Faculty Menu              ");
            Console.WriteLine("===================================");
            Console.WriteLine("[1] Recharge card .");
            Console.WriteLine("[2] Access car parking .");
            Console.WriteLine("[3] Generate attendance report .");
            Console.WriteLine("[4] Logout . ");
            Console.WriteLine("===================================");
            _PerformFacultyMenuOption((enFacultyMenuOptions)_ReadOption("Enter your choice : "));
        }
    }
}
