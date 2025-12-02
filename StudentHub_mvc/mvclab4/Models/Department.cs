using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace mvclab4.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        [Required(ErrorMessage = "Department name is required")]
        [MinLength(3, ErrorMessage = "Department name Min Length is 3")]
        [MaxLength(50, ErrorMessage = "Department name max Length is 50")]
        public string DeptName { get; set; }
        public List<Student> Students { get; set; }
    }
}

