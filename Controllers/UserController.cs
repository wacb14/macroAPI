using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using macroAPI.BusinessServices.Interfaces;
using macroAPI.DTO;

namespace macroAPI.Controllers
{
    [Route("api/[controller]")]
    [EnableCors("_myAllowSpecificOrigins")]
    [ApiController]
    public class UserController(IUserBS userBS) : ControllerBase
    {
        private IUserBS _userBS = userBS;

        [HttpGet("[action]")]
        public List<UserDTO> GetAll()
        {
            return _userBS.GetAll();
        }
    }
}