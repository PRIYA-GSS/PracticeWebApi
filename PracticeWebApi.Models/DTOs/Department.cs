using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeWebApi.Models.DTOs
{
    public class DepartmentCreateDto
    {
       

        [Required, MaxLength(100)]
        public string? DeptName { get; set; }

        [Required, MaxLength(10)]
        public string? DeptCode { get; set; }

    }
    public class DepartmentUpdateDto
    {
        public int DepartmentId { get; set; }

        [Required, MaxLength(100)]
        public string? DeptName { get; set; }

        [Required, MaxLength(10)]
        public string? DeptCode { get; set; }

    }

    public class DepartmentResponseDto
    {
        public int? Id { get; set; }
        public string? DeptName { get; set; }
        public string? DeptCode { get; set; }
    }

}
