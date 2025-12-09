using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace GestãoCarros.Models.Dtos
{
        public class VendaDto
        {
            // Propriedades para exibição na view
            public string? VeiculoModelo { get; set; }
            public string? UsuarioNome { get; set; }
        [Required(ErrorMessage = "Veículo é obrigatório")]
        public Guid VeiculoId { get; set; }

        [Required(ErrorMessage = "Usuário é obrigatório")]
        public Guid UsuarioId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Valor da venda deve ser maior que zero")]
        public decimal ValorVenda { get; set; }

        [Required(ErrorMessage = "Nome do cliente é obrigatório")]
        public string? ClienteNome { get; set; }

        [Required(ErrorMessage = "CPF do cliente é obrigatório")]
        public string? ClienteCpf { get; set; }

        public DateTime DataVenda { get; set; } = DateTime.Now;
    }
}