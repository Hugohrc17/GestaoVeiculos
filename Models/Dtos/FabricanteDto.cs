using System;
using System.ComponentModel.DataAnnotations;

namespace GestãoCarros.Models.Dtos
{
    public class FabricanteDto
    {
        public Guid FabricanteId { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O país de origem é obrigatório.")]
        public string? PaisOrigem { get; set; }

        [MaxLength(100)]
        public string? Endereco { get; set; }  // Antes era "Rua"

        [MaxLength(50)]
        public string? Cidade { get; set; }

        [MaxLength(50)]
        public string? Estado { get; set; }

        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [MaxLength(20)]
        public string? CEP { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string? Email { get; set; }

        [Range(1900, 2025, ErrorMessage = "Ano inválido.")]
        public int AnoFundacao { get; set; }

        [Url]
        public string? Site { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
