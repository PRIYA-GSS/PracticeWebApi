using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWebApi.Models.DTOs
{
   

        public class EmployeeFilterRequest
        {
            public int? DepartmentId { get; set; }
            public decimal? MinSalary { get; set; }
            public decimal? MaxSalary { get; set; }
            public bool? IsActive { get; set; }
            public string? Search { get; set; }
            public int? ManagerId { get; set; }
        }

    
}
