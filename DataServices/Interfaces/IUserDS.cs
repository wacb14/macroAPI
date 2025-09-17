using macroAPI.Models;

namespace macroAPI.DataServices.Interfaces
{
    public interface IUserDS
    {
        public Task<User?> Get(long id);
        public Task<User?> Create(User user);
        public Task<User?> Update(long id, User user);
        public Task<long> Delete(long id);
    }
}