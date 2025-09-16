using AutoMapper;
using macroAPI.BusinessServices.Interfaces;
using macroAPI.DataServices.Interfaces;
using macroAPI.DTO;

namespace macroAPI.BusinessServices
{
    public class UserBS(IUserDS userDS, IMapper mapper) : IUserBS
    {
        private IMapper _mapper = mapper;
        private IUserDS _userDS = userDS;
        public List<UserDTO> GetAll()
        {
            return _mapper.Map<List<UserDTO>>(_userDS.GetAll());
        }
    }
}