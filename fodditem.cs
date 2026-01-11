using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Smart_University_Card
{
    internal class fodditem
    {
        static private string FileName = "fooditem1.json";
        public string description { get; set; }
        public string type { get; set; }
        public int price  { get; set; }
        public fodditem( string description, string type, int price)
        {
            this.description = description;
            this.type = type;
            this.price = price;
        }

        static void _SaveStudntInfoToFile(List<Student> fooditem1)
        {
            using (FileStream fs = new FileStream(FileName, FileMode.Create))
            {
                JsonSerializer.Serialize(fs,fooditem1);
            }
        }

    }
}
