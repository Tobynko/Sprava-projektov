using System.ComponentModel.DataAnnotations;

namespace Zadanie.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Používateľské meno je povinné.")]
        [Display(Name = "Používateľské meno")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Heslo je povinné.")]
        [DataType(DataType.Password)]
        [Display(Name = "Heslo")]
        public string Password { get; set; } = string.Empty;
    }
}