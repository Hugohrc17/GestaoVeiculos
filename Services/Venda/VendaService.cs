using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using ImobiFlow.Api.Core.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GestãoCarros.Services.Venda
{
    public class VendaService
    {
        private readonly IRepositorioGenerico _repositorioGenerico;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public VendaService(IRepositorioGenerico repositorioGenerico, IMapper mapper, IMemoryCache cache)
        {
            _repositorioGenerico = repositorioGenerico;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<Models.Venda?> ObterPorIdAsync(Guid vendaId)
        {
            var venda = await _repositorioGenerico.ObterPorIdAsync<Models.Venda>(vendaId)
                ?? throw new Exception("Venda não encontrada, tente novamente");

            return venda;
        }

        public async Task<IEnumerable<VendaDto>> ObterTodosAsync()
        {
            string cacheVendas = "Vendas";

            if (_cache.TryGetValue(cacheVendas, out var vendasCache) && vendasCache is IEnumerable<VendaDto> Vendas)
            {
                return Vendas;
            }

            var TodasVendas = await _repositorioGenerico.ObterTodosAsync<Models.Venda>(v => true)
                ?? throw new Exception("Erro ao obter todas vendas");

            var VendasDto = _mapper.Map<IEnumerable<VendaDto>>(TodasVendas);

            _cache.Set(cacheVendas, VendasDto, TimeSpan.FromMinutes(5));

            return VendasDto;
        }

        public async Task<IEnumerable<VendaDto>> ObterPorConcessionariaAsync(Guid concessionariaId)
        {
            var vendas = await _repositorioGenerico.ObterComFiltroEIncludeAsync<Models.Venda>(
                v => v.ConcessionariaId == concessionariaId,
                v => v.Veiculo!,
                v => v.Usuario!)
                ?? throw new Exception("Erro ao obter vendas da concessionária");

            var vendasDto = _mapper.Map<IEnumerable<VendaDto>>(vendas);

            return vendasDto;
        }

        public async Task<IEnumerable<VendaDto>> ObterPorUsuarioAsync(Guid usuarioId)
        {
            var vendas = await _repositorioGenerico.ObterTodosAsync<Models.Venda>(v => v.UsuarioId == usuarioId)
                ?? throw new Exception("Erro ao obter vendas do usuário");

            var vendasDto = _mapper.Map<IEnumerable<VendaDto>>(vendas);

            return vendasDto;
        }

        public async Task<Models.Venda> AdicionarAsync(VendaDto vendaDto, Guid concessionariaId)
        {

            var venda = new Models.Venda
            {
                VendaId = Guid.NewGuid(),
                ConcessionariaId = concessionariaId,
                VeiculoId = vendaDto.VeiculoId,
                UsuarioId = vendaDto.UsuarioId,
                ValorVenda = vendaDto.ValorVenda,
                ClienteNome = vendaDto.ClienteNome,
                ClienteCpf = vendaDto.ClienteCpf,
                DataVenda = DateTime.UtcNow
            };

            var resultado = await _repositorioGenerico.AdicionarAsync(venda)
                ?? throw new Exception("Erro ao adicionar a Venda, por favor tente novamente");

            _cache.Remove("Vendas");

            return resultado;
        }

        public async Task AtualizarAsync(Guid id, Models.Venda venda)
        {
            var vendaExistente = await _repositorioGenerico.ObterPorIdAsync<Models.Venda>(id)
                ?? throw new Exception("Venda não encontrada");

            await _repositorioGenerico.AtualizarAsync(venda);
            _cache.Remove("Vendas");
        }

        public async Task ExcluirAsync(Guid vendaId)
        {
            await _repositorioGenerico.ExcluirAsync<Models.Venda>(vendaId);
            _cache.Remove("Vendas");
        }
    }
}
