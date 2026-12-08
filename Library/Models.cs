using System;
using System.ComponentModel.DataAnnotations;

namespace Library
{
    public class author
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string country { get; set; } = "";
    }

    public class book
    {
        [Key]
        public int id { get; set; }
        public string title { get; set; } = "";
        public int author_id { get; set; }
        public short year { get; set; }
        public decimal price { get; set; }
        public string genre { get; set; } = "";
    }

    public class loan
    {
        [Key]
        public int id { get; set; }
        public int book_id { get; set; }
        public string reader { get; set; } = "";
        public DateOnly loan_date { get; set; }
        public DateOnly? return_date { get; set; }
    }
}