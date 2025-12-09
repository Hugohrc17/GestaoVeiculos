using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestãoCarros.Models.Dtos
{
    public class ConcessionariaDto
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        public string? Nome { get; set; }

        public string? Rua { get; set; }

        public string? Cidade { get; set; }

        public string? Estado { get; set; }

        public string? CEP { get; set; }
    }
}