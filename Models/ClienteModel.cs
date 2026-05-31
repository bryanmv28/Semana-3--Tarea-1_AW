using System.ComponentModel.DataAnnotations;

namespace Web_Clientes.Models
{
    public class ClienteModel
    {
        public int id { get; set; }

        [Display(Name = "Nombres del Cliente")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombres_Cliente { get; set; }

        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(17, ErrorMessage = "El máximo número de caracteres es 17")]
        [MinLength(9, ErrorMessage = "El mínimo de caracteres es 9")]
        public string Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string Correo { get; set; }

        // ── CAMPOS NUEVOS ──────────────────────────────────────────

        [Display(Name = "Fecha de Nacimiento")]
        [Required(ErrorMessage = "El campo es requerido")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Cédula / RUC")]
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(13, ErrorMessage = "Máximo 13 caracteres")]
        [MinLength(10, ErrorMessage = "Mínimo 10 caracteres")]
        public string Cedula { get; set; }

        [Display(Name = "Ciudad")]
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(100)]
        public string Ciudad { get; set; }

        [Display(Name = "Género")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Genero { get; set; }   // "Masculino" / "Femenino" / "Otro"

        [Display(Name = "Estado")]
        public bool Activo { get; set; } = true;   // Activo / Inactivo
    }
}