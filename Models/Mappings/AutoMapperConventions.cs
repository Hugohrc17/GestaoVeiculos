using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;

namespace Mappings
{
    public class AutoMapperConventions : Profile
    {
        public AutoMapperConventions()
        {
            CreateMap<Fabricante, FabricanteDto>()
                .ForMember(dest => dest.Endereco, opt => opt.MapFrom(src => src.Endereco))
                .ReverseMap()
                .ForMember(dest => dest.Endereco, opt => opt.MapFrom(src => src.Endereco));

            CreateMap<Veiculo, VeiculoDto>()
                .ForMember(dest => dest.FabricanteNome, opt => opt.MapFrom(src => src.Fabricante != null ? src.Fabricante.Nome : ""))
                .ForMember(dest => dest.TipoNome, opt => opt.MapFrom(src => src.Tipo.HasValue ? ((GestãoCarros.Models.Enums.TipoVeiculo)src.Tipo.Value).ToString() : ""));
            CreateMap<VeiculoDto, Veiculo>()
                .ForMember(dest => dest.FabricanteId,
                           opt => opt.MapFrom(src => src.FabricanteId))
                .ForMember(dest => dest.Fabricante, opt => opt.Ignore());

            CreateMap<Usuario, UsuarioDto>().ReverseMap();

            CreateMap<Venda, VendaDto>()
                .ForMember(dest => dest.VeiculoModelo, opt => opt.MapFrom(src => src.Veiculo != null && !string.IsNullOrEmpty(src.Veiculo.Modelo) ? src.Veiculo.Modelo : "-"))
                .ForMember(dest => dest.UsuarioNome, opt => opt.MapFrom(src => src.Usuario != null && !string.IsNullOrEmpty(src.Usuario.Nome) ? src.Usuario.Nome : "-"))
                .ReverseMap();

            CreateMap<Concessionaria, ConcessionariaDto>().ReverseMap();
        }
    }
}
