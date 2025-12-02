using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace mvclab4.Models
{
    public class Student
    {
        [Key]
        public int stdId { get; set; }
        [Required]
        [DisplayName("Student name")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 20 characters")]
        public  string Name { get; set; }
        [Range(10,20,ErrorMessage ="required age between 10 and 20")]
        public int Age { get; set; }
        [StringLength(30, ErrorMessage = "Adress must be between 4 and 30", MinimumLength = 4)]
        public string Address { get; set; }
        [DataType(DataType.EmailAddress)]
        [StringLength(30, ErrorMessage = "Email must be between 4 and 30", MinimumLength = 4)] 
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [MinLength(3, ErrorMessage = "Password Min Length is 3")]
        [MaxLength(15, ErrorMessage = "Password max length is 15")]
        public string Password { get; set; }
        [NotMapped]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [ForeignKey("Department")]
        [Required(ErrorMessage = "Department is required")]
        public int DeptId { get; set; }
        public Department Department { get; set; }
    }
}

