using AutoMapper;
using PetshopBackend.DTOs;
using PetshopBackend.Models;

namespace PetshopBackend.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Usuario
            CreateMap<Usuario, UsuarioResponseDTO>()
                .ForMember(dest => dest.Papel, opt => opt.MapFrom(src => src.Papel.Nome));
            CreateMap<UsuarioRequestDTO, Usuario>()
                .ForMember(dest => dest.SenhaHash, opt => opt.Ignore()) // Será gerada no Service
                .ForMember(dest => dest.EmailVerificado, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.TelefoneVerificado, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CodigoVerificacaoEmail, opt => opt.Ignore())
                .ForMember(dest => dest.CodigoVerificacaoSms, opt => opt.Ignore());

            // Pet
            CreateMap<Pet, PetResponseDTO>()
                .ForMember(dest => dest.NomeCliente, opt => opt.MapFrom(src => src.Cliente.Nome));
            CreateMap<PetRequestDTO, Pet>();

            // Agendamento
            CreateMap<Agendamento, AgendamentoResponseDTO>()
                .ForMember(dest => dest.NomePet, opt => opt.MapFrom(src => src.Pet.Nome))
                .ForMember(dest => dest.NomeCriador, opt => opt.MapFrom(src => src.CriadoPor.Nome))
                .ForMember(dest => dest.NomeTosador, opt => opt.MapFrom(src => src.Tosador != null ? src.Tosador.Nome : null))
                .ForMember(dest => dest.NomeGerenteTosador, opt => opt.MapFrom(src => src.GerenteTosador != null ? src.GerenteTosador.Nome : null));
            CreateMap<AgendamentoRequestDTO, Agendamento>();
        }
    }
}
