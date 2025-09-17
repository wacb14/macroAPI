using AutoMapper;
using macroAPI.Models;

namespace macroAPI.DTO
{
    public class DTOMappingProfile : Profile
    {
        public DTOMappingProfile()
        {
            CreateMap<User, UserDTO>();
            CreateMap<UserDTO, User>();
            CreateMap<User, CreateUserDTO>();
            CreateMap<CreateUserDTO, User>();
        }
    }
}