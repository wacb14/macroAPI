using macroAPI.Models;
using macroAPI.DataServices.Interfaces;

namespace macroAPI.DataServices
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