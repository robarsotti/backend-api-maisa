using System.ComponentModel.DataAnnotations;

namespace ProjetoMaisA.Models
{
    public class Usuarios
    {
        [Key] // Primary Key on the table Usuarios
        public int Id { get; set; }


        [Required] // Mandatory property
        public string NomeUsuario { get; set; }


        [Required] // Mandatory property
        [EmailAddress(ErrorMessage = "O email fornecido não é válido.")]
        public string Email { get; set; }


        [Required] // Mandatory property
        [MinLength(11, ErrorMessage = "O CPF deve ter 11 caracteres.")] // Min 11
        [MaxLength(11, ErrorMessage = "O CPF deve ter 11 caracteres.")] // Max 11
        public string Cpf { get; set; }

        [Required] // Mandatory property
        public string RegistroAcademico { get; set; }
    }
}