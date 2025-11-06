
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;

namespace CLLearnLiteAPI.Models;
public class Learner
{
    public int LearnerId { get; set; }

    [Required(ErrorMessage = "Please enter first name")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Please enter last name")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "Please enter email")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Email is invalid")]
    public string Email { get; set; }
    public string Password { get; set; }
    public string PhoneNumber { get; set; }
    public string Status { get; set; }
    public int Flag { get; set; }
    public string RowNum { get; set; }
    public string TotalRowCount { get; set; }
}