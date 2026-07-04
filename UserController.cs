using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService=userService;
        }
        [HttpPost]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto dto)
        {
            
            var userResponse = await _userService.RegisterUserAsync(dto);

            return Ok(userResponse);
        }
    }
}
