using macroAPI.Models;
using macroAPI.DataServices.Interfaces;

namespace macroAPI.DataServices
{
    public class UserDS(GeneralContext generalContext) : IUserDS
    {
        private GeneralContext _context = generalContext;

        public async Task<User?> Get(long id)
        {
            return await _context.User.FindAsync(id);
        }
        public async Task<User?> Create(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User?> Update(long id, User user)
        {
            var userTemp = await _context.User.FindAsync(id);
            if (userTemp != null)
            {
                user.CreatedAt = userTemp.CreatedAt;
                _context.Entry(userTemp).CurrentValues.SetValues(user);
                await _context.SaveChangesAsync();
                return userTemp;
            }
            return null;
        }
        public async Task<long> Delete(long id)
        {
            var userTemp = await _context.User.FindAsync(id);
            if (userTemp != null)
            {
                _context.User.Remove(userTemp);
                await _context.SaveChangesAsync();
                return id;
            }
            return -1;
        }
    }
}