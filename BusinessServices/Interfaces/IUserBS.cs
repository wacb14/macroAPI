using macroAPI.DTO;

namespace macroAPI.BusinessServices.Interfaces
{
    public interface IUserBS
    {
        public Task<UserDTO?> Get(long id);
        public Task<UserDTO?> Create(CreateUserDTO user);
        public Task<UserDTO?> Update(long id, CreateUserDTO user);
        public Task<long> Delete(long id);
    }
}