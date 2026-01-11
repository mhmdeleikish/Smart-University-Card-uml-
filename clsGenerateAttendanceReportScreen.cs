using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class clsGenerateAttendanceReportScreen
    {
        public static void ShowGenerateAttendanceReportScreen()
        {
            int _CourseNumber = 0;
            List<string> lTaughtCourses = Faculty.GetTaughtCourses();

            Console.WriteLine("===================================");
            Console.WriteLine("   Current Doctor Taught Courses   ");
            Console.WriteLine("===================================");
            foreach (string course in lTaughtCourses)
            {
                Console.WriteLine($"Cource number  [{++_CourseNumber}]  : {course}");
            }
            Console.WriteLine("===================================");


            Console.WriteLine("Enter the course ID to view attendance : ");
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

            List<string> lAttendees= Faculty.GetAllAttendees(courseID, date);

            Console.WriteLine("\n\n===================================");
            Console.WriteLine("All Lecture Attendees in Current Date");
            Console.WriteLine("===================================");

            if (lAttendees.Count > 0)
            {
                foreach (string at in lAttendees)
                {
                    Console.WriteLine(at);
                }
            }
            else
            {
                Console.WriteLine("There is no attendance for this course at the current date.");
            }

            Console.WriteLine("===================================");
        }
    }
}
