using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWebApi.DataAccess.Entities
{
    public class Department
    {
        public int? DepartmentId { get; set; }
        public string? Name { get; set; }
        public string? Code  { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public IList<Employee> Employees { get; set; } = new List<Employee>();
    }
}
