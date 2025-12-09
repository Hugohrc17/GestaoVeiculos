using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using ImobiFlow.Api.Core.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GestãoCarros.Services.Veiculos
{
    public class VeiculoService
    {
        private readonly IRepositorioGenerico _repositorioGenerico;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public VeiculoService(IRepositorioGenerico repositorioGenerico, IMapper mapper, IMemoryCache cache)
        {
            _repositorioGenerico = repositorioGenerico;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<Veiculo?> ObterPorIdAsync(Guid veiculoId)
        {
            var veiculos = await _repositorioGenerico.ObterComFiltroEIncludeAsync<Veiculo>(
                v => v.VeiculoId == veiculoId,
                v => v.Fabricante!);
            var veiculo = veiculos?.FirstOrDefault() ?? throw new Exception("Veículo não encontrado, tente novamente");
            return veiculo;
        }

        public async Task<IEnumerable<VeiculoDto>> ObterTodosAsync(Guid concessionariaId)
        {
            string cacheVeiculos = "Veiculos";

            if (_cache.TryGetValue(cacheVeiculos, out var veiculosCache) && veiculosCache is IEnumerable<VeiculoDto> Veiculos)
            {
                return Veiculos;
            }

            var TodosVeiculos = await _repositorioGenerico.ObterComFiltroEIncludeAsync<Veiculo>(
                v => v.ConcessionariaId == concessionariaId,
                v => v.Fabricante!)
                ?? throw new Exception("Erro ao obter todos veículos");

            var VeiculosDto = _mapper.Map<IEnumerable<VeiculoDto>>(TodosVeiculos);

            _cache.Set(cacheVeiculos, VeiculosDto, TimeSpan.FromMinutes(5));

            return VeiculosDto;
        }

        public async Task<IEnumerable<VeiculoDto>> ObterPorConcessionariaAsync(Guid concessionariaId)
        {
            var veiculos = await _repositorioGenerico.ObterComFiltroEIncludeAsync<Veiculo>(
                v => v.ConcessionariaId == concessionariaId,
                v => v.Fabricante!)
                ?? throw new Exception("Erro ao obter veículos da concessionária");

            var veiculosDto = _mapper.Map<IEnumerable<VeiculoDto>>(veiculos);

            return veiculosDto;
        }

        public async Task<Veiculo> AdicionarAsync(VeiculoDto veiculoDto, Guid concessionariaId)
        {
            var concessionaria = await _repositorioGenerico.ObterPorIdAsync<Concessionaria>(concessionariaId);
            if (concessionaria == null)
                throw new Exception("Concessionária não encontrada");

            var veiculo = _mapper.Map<Veiculo>(veiculoDto);
            veiculo.ConcessionariaId = concessionariaId;

            var resultado = await _repositorioGenerico.AdicionarAsync(veiculo)
                ?? throw new Exception("Erro ao adicionar o Veículo, por favor tente novamente");

            _cache.Remove("Veiculos");

            return resultado;
        }

        public async Task AtualizarAsync(Guid id, Veiculo veiculo)
        {
            var veiculoExistente = await _repositorioGenerico.ObterPorIdAsync<Veiculo>(id)
                ?? throw new Exception("Veículo não encontrado");

            await _repositorioGenerico.AtualizarAsync(veiculo);
            _cache.Remove("Veiculos");
        }

        public async Task ExcluirAsync(Guid veiculoId)
        {
            await _repositorioGenerico.ExcluirAsync<Veiculo>(veiculoId);
            _cache.Remove("Veiculos");
        }
    }
}
