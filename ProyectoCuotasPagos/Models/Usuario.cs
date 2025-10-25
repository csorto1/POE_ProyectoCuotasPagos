using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoCuotasPagos.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Correo { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public string Salt { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Rol { get; set; } = string.Empty;
    }
}
