using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineStore
{
    public class customer
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string city { get; set; } = "";
    }

    public class product
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string category { get; set; } = "";
        public decimal price { get; set; }
    }

    public class order
    {
        [Key]
        public int id { get; set; }
        public int customer_id { get; set; }
        public DateTime order_date { get; set; }
    }

    public class order_item
    {
        [Key]
        public int id { get; set; }
        public int order_id { get; set; }
        public int product_id { get; set; }
        public int qty { get; set; }
    }
}