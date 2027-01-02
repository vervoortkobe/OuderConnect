using Application.CQRS.Afspraken;
using Application.CQRS.Kinderen;
using Application.CQRS.Leerkrachten;
using Application.CQRS.Ouders;
using AutoMapper;
using Domain.Model.Afspraken;
using Domain.Model.Kinderen;
using Domain.Model.Leerkrachten;
using Domain.Model.Ouders;

namespace Application;

public class Mappings : Profile
{
    public Mappings()
    {
        CreateMap<Ouder, OuderDTO>();
        CreateMap<Kind, KindDTO>();
        CreateMap<Leerkracht, LeerkrachtDTO>();
        CreateMap<Afspraak, AfspraakDTO>()
            .ForMember(dest => dest.KindNaam,
                opt => opt.MapFrom(src => src.Kind != null ? src.Kind.Naam : null))
            .ForMember(dest => dest.Klas,
                opt => opt.MapFrom(src => src.Kind != null ? src.Kind.Klas : null))
            .ForMember(dest => dest.OuderId,
                opt => opt.MapFrom(src => src.Kind != null ? src.Kind.OuderId : 0))
            .ForMember(dest => dest.OuderNaam,
                opt => opt.MapFrom(src => src.Kind != null && src.Kind.Ouder != null ? src.Kind.Ouder.Naam : null))
            .ForMember(dest => dest.OuderEmail,
                opt => opt.MapFrom(src => src.Kind != null && src.Kind.Ouder != null ? src.Kind.Ouder.Email : null))
            .ForMember(dest => dest.LeerkrachtNaam,
                opt => opt.MapFrom(src => src.Leerkracht != null ? src.Leerkracht.Naam : string.Empty));
    }
}
