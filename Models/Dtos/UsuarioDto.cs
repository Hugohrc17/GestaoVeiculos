using System.ComponentModel.DataAnnotations;

namespace GestãoCarros.Models.Dtos
{
    public class UsuarioDto
    {
        public Guid Id { get; set; }
        public Guid ConcessionariaId { get; set; }
        [Required(ErrorMessage = "Nome é obrigatório")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email em formato inválido")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Senha é obrigatória")]
        public string? Senha { get; set; }
    }
}