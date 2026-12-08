using System.ComponentModel.DataAnnotations;

namespace University
{
    public class student
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string group_name { get; set; } = "";
    }

    public class course
    {
        [Key]
        public int id { get; set; }
        public string title { get; set; } = "";
        public short credits { get; set; }
        public string teacher { get; set; } = "";
    }

    public class enrollment
    {
        [Key]
        public int id { get; set; }
        public int student_id { get; set; }
        public int course_id { get; set; }
        public short? grade { get; set; }
    }
}