using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    public class Student
    {
        static private string FileName = "students.json";
        public string UserID { get; set; }
        public string Name { get; set; }
        public Card Cardinfo { get; set; }
        public List<string> Registered_Courses { get; set; } = new List<string>();

        public Attendance AttendanceInfo { get; set; }

        public Student()
        {
        }

        public Student(string UserID,string name,string initialCourse)
        {
            this.UserID = UserID;
            Name = name;
            Registered_Courses.Add(initialCourse);
        }

        public Student(string userID,string name, string initialCourse,int number,double balance,string type,string status)
        {
            UserID = userID;
            Name = name;
            Registered_Courses.Add(initialCourse);
            Cardinfo = new Card(number, balance, type, status, userID);

        }

        static void _SaveStudntInfoToFile(List<Student> lStudents)
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Create))
            {
                JsonSerializer.Serialize(fs, lStudents);
            }
        }

        static List<Student> _LoadStudentInfoFromFile()
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Open))
            {
                List<Student> lstudents = JsonSerializer.Deserialize<List<Student>>(fs) ?? new List<Student>();
                return lstudents;
            }
        }

        void _Update()
        {
            List<Student> lStudents = _LoadStudentInfoFromFile();

            for (int i = 0; i < lStudents.Count; i++)
            {
                if (lStudents[i].Cardinfo.Number == this.Cardinfo.Number)
                {
                    lStudents[i] = this;
                    break;
                }
            }
            _SaveStudntInfoToFile(lStudents);
        }

        public static List<String> GetAllCourses()
        {
            List<Student> lstudents = _LoadStudentInfoFromFile();
            List<String> allCourses = new List<string>();

            foreach(Student st in lstudents)
            {
                foreach(string course in st.Registered_Courses)
                {
                    if (st.UserID== clsGlobal.CurrentCard.UserID)
                    {
                        allCourses.Add(course);
                    }
                }
            }

            return allCourses;
        }

        public static void GenerateAttendanceRecord(string courseID,string date)
        {
            List<Attendance> lAttendances= Attendance.GetAttendanceRecords();

            foreach(Attendance attendance in lAttendances)
            {
                if(attendance.CourceID== courseID && attendance.Date== date)
                {
                    attendance.Attendees.Add(clsGlobal.CurrentCard.UserID);
                    Attendance._SaveAttendanceInfoToFile(lAttendances);
                    return;
                }
                else
                {
                    Attendance newAttendance = new Attendance(courseID, date, clsGlobal.CurrentCard.UserID);
                    Attendance.AddNewAttendanceToFile(newAttendance);
                    return;
                }
            }
        }
    }
}