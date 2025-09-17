using AutoMapper;
using macroAPI.BusinessServices.Interfaces;
using macroAPI.DataServices.Interfaces;
using macroAPI.DTO;
using macroAPI.Models;

namespace macroAPI.BusinessServices
{
    public class UserBS(IUserDS userDS, IMapper mapper) : IUserBS
    {
        private IMapper _mapper = mapper;
        private IUserDS _userDS = userDS;

        public async Task<UserDTO?> Get(long id)
        {
            return _mapper.Map<UserDTO>(await _userDS.Get(id));
        }
        public async Task<UserDTO?> Create(CreateUserDTO user)
        {
            var userTemp = _mapper.Map<User>(user);
            userTemp.IdUser = 0;
            userTemp.CreatedAt = DateTime.Now;
            userTemp.UpdatedAt = DateTime.Now;

            return _mapper.Map<UserDTO>(await _userDS.Create(userTemp));
        }

        //TODO In account service verify if the username's not taken
        public async Task<UserDTO?> Update(long id, CreateUserDTO user)
        {
            var userTemp = _mapper.Map<User>(user);
            userTemp.IdUser = id;
            userTemp.UpdatedAt = DateTime.Now;

            return _mapper.Map<UserDTO>(await _userDS.Update(id, userTemp));
        }
        public async Task<long> Delete(long id)
        {
            return await _userDS.Delete(id);
        }
    }
}