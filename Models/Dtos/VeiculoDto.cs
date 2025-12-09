using GestãoCarros.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestãoCarros.Models.Dtos
{
    public class VeiculoDto
    {
        public Guid VeiculoId { get; set; }

        [Required(ErrorMessage = "Modelo é obrigatório")]
        public string? Modelo { get; set; }

        public int AnoFabricacao { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "Fabricante é obrigatório")]
        public Guid FabricanteId { get; set; }

        [Required(ErrorMessage = "Tipo é obrigatório")]
        public TipoVeiculo Tipo { get; set; }

        public string? Descricao { get; set; }

        [Required(ErrorMessage = "Concessionária é obrigatória")]
        public Guid ConcessionariaId { get; set; }

        // Novos campos para exibição
        public string? FabricanteNome { get; set; }
        public string? TipoNome { get; set; }
    }
}