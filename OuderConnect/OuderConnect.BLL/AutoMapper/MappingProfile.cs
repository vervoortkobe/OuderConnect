using AutoMapper;
using OuderConnect.BLL.DTO;
using OuderConnect.DAL;

namespace OuderConnect.BLL.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Ouder mappings
            CreateMap<DAL.Ouder, OuderDTO>().ReverseMap();
            CreateMap<CreateOuderRequest, DAL.Ouder>();
            CreateMap<OuderDTO, CreateOuderRequest>();

            // Kind mappings
            CreateMap<DAL.Kind, KindDTO>().ReverseMap();
            CreateMap<CreateKindRequest, DAL.Kind>();
            CreateMap<KindDTO, CreateKindRequest>();

            // Afspraak mappings
            CreateMap<DAL.Afspraak, AfspraakDTO>().ReverseMap();
            CreateMap<CreateAfspraakRequest, DAL.Afspraak>();
            CreateMap<AfspraakDTO, CreateAfspraakRequest>();
            CreateMap<UpdateAfspraakRequest, DAL.Afspraak>();
        }
    }
}