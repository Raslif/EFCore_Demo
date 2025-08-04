using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EFCore_Demo.Models
{
    public class EmployeeTest
    {
        [Key]
        public int EmployeeID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
    }
}
