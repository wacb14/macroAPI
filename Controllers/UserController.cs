using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using macroAPI.BusinessServices.Interfaces;
using macroAPI.DTO;

namespace macroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserBS userBS) : ControllerBase
    {
        private IUserBS _userBS = userBS;

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(long id)
        {
            var user = await _userBS.Get(id);

            if (user == null)
                return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserDTO>> Create([FromBody] CreateUserDTO user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userTemp = await _userBS.Create(user);
            return CreatedAtAction(nameof(Get), new { id = userTemp }, userTemp);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] CreateUserDTO user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userTemp = await _userBS.Update(id, user);
            if (userTemp == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var response = await _userBS.Delete(id);
            if (response == -1)
                return NotFound();

            return NoContent();
        }
    }
}