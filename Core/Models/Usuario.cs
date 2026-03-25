using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Boleteria.Core.Models
{
    public class Usuario
    {
        [Required(ErrorMessage = "El Id del usuario es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50, ErrorMessage = "El usuario no puede exceder 50 caracteres")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol del usuario es obligatorio")]
        public string Rol { get; set; } = string.Empty; // ADMIN
    }
}
