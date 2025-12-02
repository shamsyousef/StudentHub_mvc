using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace mvclab4.Models
{
    public class User
    {
    public int Id { get; set; }
    [Required]
    [MinLength(3, ErrorMessage = "name Min Length is 3")]
    [MaxLength(15, ErrorMessage = "name max length is 15")]
     public string FirstName { get; set; }
    [MinLength(3, ErrorMessage = "name Min Length is 3")]
    [MaxLength(15, ErrorMessage = "name max length is 15")]
     public string LastName { get; set; }
    [Required]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }
    [Required, DataType(DataType.Password)]
    [MinLength(3, ErrorMessage = "Password Min Length is 3")]
    [MaxLength(15, ErrorMessage = "Password max length is 15")]
    public string Password { get; set; }
    [Required, DataType(DataType.Password)]
    [NotMapped]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmedPassword { get; set; }

    }
}
