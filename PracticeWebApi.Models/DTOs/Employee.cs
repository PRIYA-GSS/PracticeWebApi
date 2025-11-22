using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWebApi.Models.DTOs
{
    public class EmployeeCreateDto
    {

        [Required,MaxLength(50)]
        public string? FName { get; set; }
        [Required, MaxLength(50)]
        public string? LName { get; set; }
        [Required,EmailAddress, MaxLength(100)]
        public string? OfficialEmail { get; set; }
        [Required,Range(1,double.MaxValue)]
        public decimal? Salary { get; set; }
        [Required]
        public int? DepartmentId { get; set; }
      
        public int? ManagerId { get; set; }
        [Required,MinLength(6)]
        public string? Password { get; set; }

    }
    public class EmployeeUpdateDto
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required,MaxLength(50)]
      
        public string? FName { get; set; }
        [Required, MaxLength(50)]
        public string? LName { get; set; }
        [Required,Range(1,double.MaxValue)]
        public decimal? Salary { get; set; }
        [Required]
        public int? DepartmentId { get; set; }

    }
    public class EmployeePatchDto
    {
        [Required]
        
        public int? EmployeeId { get; set; }
        
        public string? FName { get; set; }
        
        public string? LName { get; set; }


        public int? DepartmentId { get; set; }

    }
    public class EmployeeWithDepartmentDto
    {
        public int? EmployeeId { get; set; }

        public string? FullName { get; set; }
        
        public string? Email { get; set; }
        public string? DepartmentName { get; set; }
        public string? DepartmentCode { get; set; }


    }
    
}


