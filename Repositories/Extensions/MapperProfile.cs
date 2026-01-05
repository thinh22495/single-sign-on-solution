using AutoMapper;
using Models.Entities;
using Repositories.Contracts;

namespace Repositories.Extensions
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<AspNetRoles, AspNetRolesResponse>();
            CreateMap<AspNetRolesResponse, AspNetRoles>()
                .ForMember(x => x.NormalizedName, opt => opt.MapFrom(src => src.Name));

            CreateMap<AspNetUsers, AspNetUsersResponse>();
        }
    }
}
