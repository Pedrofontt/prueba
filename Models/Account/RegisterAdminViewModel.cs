using System.ComponentModel.DataAnnotations;

namespace prueba.Models.Account
{
    public class RegisterAdminViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Nombre completo")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "Código de Administrador")]
        public string AdminCode { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }
}
