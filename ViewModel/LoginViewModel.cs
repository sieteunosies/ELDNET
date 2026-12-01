using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_and_Overtime_Management_System.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Employee number or email is required.")]
        [StringLength(256)]
        public string LoginIdentifier { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
