using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;


namespace prueba.Models.Account
{
    public class RegisterUserViewModel
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MaxLength(20)]
        public string Phone { get; set; }

        [Required, MaxLength(200)]
        public string Direccion { get; set; }  // <-- NUEVO

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }

}
