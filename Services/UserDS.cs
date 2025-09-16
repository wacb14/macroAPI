using macroAPI.Models;
using macroAPI.Services.Interfaces;

namespace macroAPI.Services
{
    public class UserDS(GeneralContext generalContext) : IUserDS
    {
        private GeneralContext _context = generalContext;

        public List<User> GetAll()
        {
            return [.. _context.User];
        }
    }
}