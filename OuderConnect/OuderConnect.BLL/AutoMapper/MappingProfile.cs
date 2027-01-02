using AutoMapper;
using OuderConnect.BLL.DTO;
using OuderConnect.DAL;

namespace OuderConnect.BLL.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Ouder, OuderDTO>();
            CreateMap<Kind, KindDTO>();
            CreateMap<Afspraak, AfspraakDTO>();
        }
    }
}
