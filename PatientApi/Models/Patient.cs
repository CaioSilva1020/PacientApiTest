using System;
using System.Collections.Generic;

namespace PatientApi.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public List<string> Phones { get; set; } = new List<string>();
    }
}
