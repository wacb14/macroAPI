using macroAPI.DTO;

namespace macroAPI.BusinessServices.Interfaces
{
    public interface IUserBS
    {
        public List<UserDTO> GetAll();
    }
}