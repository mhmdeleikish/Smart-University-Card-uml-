using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsRecordLectureAttendanceScreen
    {
        public static void ShowRecordLectureAttendanceScreen()
        {
            int _CourseNumber=0;
            List<string> lCourses= Student.GetAllCourses();

            Console.WriteLine("===================================");
            Console.WriteLine("     Current student course(s)     ");
            Console.WriteLine("===================================");
            foreach (string course in lCourses)
            {
                Console.WriteLine($"Cource number  [{++_CourseNumber}]  : {course}");
            }
            Console.WriteLine("===================================");


            Console.WriteLine("Enter the course ID to record attendance : ");
            string? courseID = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(courseID))
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            Console.WriteLine("\nEnter the date of Lecture (YYYY-MM-YY) : ");
            string? date = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(date))
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            Student.GenerateAttendanceRecord(courseID, date);

            Console.WriteLine("\nAttendance has been registered successfully");

            Console.WriteLine("\nPlease enter the transaction ID : ");
            int TransactionID = Convert.ToInt32(Console.ReadLine());

            clsGlobal.stTransaction transaction = new clsGlobal.stTransaction
            {
                TransactionID = TransactionID,
                CardNumber = clsGlobal.CurrentCard.Number,
                Type = "Attendance",
                Amount =0 
            };

            clsGlobal.SaveTransactionsToFile(transaction);
        }
    }
}
