using System;
using System.Collections.Generic;
using System.Text;

namespace StoredProceduresInEntityFrameworkCore.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Department { get; set; }
        public decimal Salary { get; set; }
    }
}
