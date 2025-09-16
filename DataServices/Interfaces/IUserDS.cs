using macroAPI.Models;

namespace macroAPI.DataServices.Interfaces
{
    public interface IUserDS
    {
        public List<User> GetAll();
    }
}