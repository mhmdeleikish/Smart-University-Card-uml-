using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    public class Attendance
    {
        static private string FileName = "attendance.json";
        public string CourceID { get; set; }
        public string Date { get; set; }
        public List<string> Attendees { get; set; } = new List<string>();
        public Attendance()
        {

        }

        public Attendance(string CourseID,string Date,string Attendance)
        {
            this.CourceID = CourseID;
            this.Date = Date;
            this.Attendees.Add(Attendance);
        }

        public static void _SaveAttendanceInfoToFile(List<Attendance> lAttendance)
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Create))
            {
                JsonSerializer.Serialize(fs, lAttendance);
            }
        }

        static List<Attendance> _LoadAttendanceInfoFromFile()
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Read))
            {
                List<Attendance> lAttendance = JsonSerializer.Deserialize<List<Attendance>>(fs) ?? new List<Attendance>();
                return lAttendance;
            }
        }

        public static void AddNewAttendanceToFile(Attendance newattendance)
        {
            List<Attendance> lAttendance = _LoadAttendanceInfoFromFile();

            lAttendance.Add(newattendance);
            _SaveAttendanceInfoToFile(lAttendance);
        }

        public static List<Attendance> GetAttendanceRecords()
        {
            return _LoadAttendanceInfoFromFile();
        }
    }
}
