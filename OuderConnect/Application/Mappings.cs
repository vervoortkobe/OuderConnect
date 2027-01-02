using Application.CQRS.Afspraken;
using Application.CQRS.Kinds;
using Application.CQRS.Ouders;
using AutoMapper;
using Domain.Model.Afspraken;
using Domain.Model.Kinds;
using Domain.Model.Ouders;

namespace Application;

public class Mappings : Profile
{
    public Mappings()
    {
        CreateMap<Ouder, OuderDTO>();
        CreateMap<Kind, KindDTO>();
        CreateMap<Afspraak, AfspraakDTO>();
    }
}
