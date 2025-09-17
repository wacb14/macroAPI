using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace macroAPI.DTO
{
    public class CreateUserDTO
    {
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}