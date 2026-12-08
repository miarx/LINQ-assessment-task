using System;
using System.ComponentModel.DataAnnotations;

namespace Clinic
{
    public class doctor
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string specialty { get; set; } = "";
    }

    public class patient
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public short birth_year { get; set; }
    }

    public class appointment
    {
        [Key]
        public int id { get; set; }
        public int doctor_id { get; set; }
        public int patient_id { get; set; }
        public DateTime appointment_date { get; set; }
        public decimal? cost { get; set; }
    }
}