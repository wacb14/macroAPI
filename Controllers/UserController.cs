using macroAPI.Models;
using macroAPI.Services.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace macroAPI.Controllers
{
    [Route("api/[controller]")]
    [EnableCors("_myAllowSpecificOrigins")]
    [ApiController]
    public class UserController(IUserDS userDS) : ControllerBase
    {
        private IUserDS _UserDS = userDS;

        [HttpGet("[action]")]
        public List<User> GetAll()
        {
            return _UserDS.GetAll();
        }
    }
}