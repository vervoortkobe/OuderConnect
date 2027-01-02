using Application.CQRS.Afspraken;
using Application.CQRS.Kinderen;
using Application.CQRS.Leerkrachten;
using Application.CQRS.Ouders;
using Application.CQRS.Vakken;
using AutoMapper;
using Domain.Model.Afspraken;
using Domain.Model.Kinderen;
using Domain.Model.Leerkrachten;
using Domain.Model.Ouders;
using Domain.Model.Vakken;

namespace Application;

public class Mappings : Profile
{
    public Mappings()
    {
        CreateMap<Ouder, OuderDTO>();
        CreateMap<Kind, KindDTO>();
        CreateMap<Vak, VakDTO>();
        CreateMap<Leerkracht, LeerkrachtDTO>()
            .ForMember(dest => dest.VakId,
                opt => opt.MapFrom(src => src.VakId))
            .ForMember(dest => dest.Vak,
                opt => opt.MapFrom(src => src.Vak != null ? src.Vak.Naam : string.Empty));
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
                opt => opt.MapFrom(src => src.Leerkracht != null ? src.Leerkracht.Naam : string.Empty))
            .ForMember(dest => dest.VakId,
                opt => opt.MapFrom(src => src.Leerkracht != null ? src.Leerkracht.VakId : 0))
            .ForMember(dest => dest.VakNaam,
                opt => opt.MapFrom(src => src.Leerkracht != null && src.Leerkracht.Vak != null
                    ? src.Leerkracht.Vak.Naam
                    : null));
    }
}
