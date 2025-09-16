using AutoMapper;
using macroAPI.Models;

namespace macroAPI.DTO
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //-- DTOs
            CreateMap<User, UserDTO>();
            CreateMap<UserDTO, User>();
        }
    }
}