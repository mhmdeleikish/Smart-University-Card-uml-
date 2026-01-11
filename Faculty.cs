using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class Faculty
    {
        private static string FileName = "Faculty.json";

        public string UserID { get; set; }
        public string Name { get; set; }

        public Card CardInfo { get; set; }
        public List<string> Taught_Courses { get; set; } = new List<string>();

        public Faculty()
        {

        }

        public Faculty(string UserID, string name, string initialCourse)
        {
            this.UserID = UserID;
            Name = name;
            Taught_Courses.Add(initialCourse);
        }
        public Faculty(string userID, string name, string initialCourse, int number, double balance, string type, string status)
        {
            UserID = userID;
            Name = name;
            Taught_Courses.Add(initialCourse);
            CardInfo = new Card(number, balance, type, status, userID);
        }

        public static void _SaveFacultyInfoToFile(List<Faculty> lfaculties)
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Create))
            {
                JsonSerializer.Serialize(fs, lfaculties);
            }
        }

        static List<Faculty> _LoadFacultyInfoFromFile()
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Read))
            {
                List<Faculty> faculties= JsonSerializer.Deserialize<List<Faculty>>(fs) ?? new List<Faculty>();
                return faculties;
            }
        }

        void _Update()
        {
            List<Faculty> lfaculties = _LoadFacultyInfoFromFile();

            for (int i = 0; i < lfaculties.Count; i++)
            {
                if (lfaculties[i].CardInfo.Number == this.CardInfo.Number)
                {
                    lfaculties[i] = this;
                    break;
                }
            }

            _SaveFacultyInfoToFile(lfaculties);
        }

        public static List<string> GetTaughtCourses()
        {
            List<Faculty> lfaculties= _LoadFacultyInfoFromFile();

            List<string> lAllTaughtCourses = new List<string>();

            foreach(Faculty fc in lfaculties)
            {
                foreach(string course in fc.Taught_Courses)
                {
                    if(fc.UserID==clsGlobal.CurrentCard.UserID)
                    {
                        lAllTaughtCourses.Add(course);
                    }
                }
            }
            return lAllTaughtCourses;
        }

        public static List<string> GetAllAttendees(string CourseID,string Date)
        {
            List<Attendance> lattendancesRecords = Attendance.GetAttendanceRecords();

            List<string> lAttendees=new List<string>();

            foreach (Attendance att in lattendancesRecords)
            {
                if(att.CourceID==CourseID && att.Date==Date)
                {
                    lAttendees=att.Attendees;
                }
            }

            return lAttendees;
        }
    }
}
