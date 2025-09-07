using Arkitektur.Business.DTOs.TokenDtos;
using Arkitektur.Business.DTOs.UserDtos;
using Arkitektur.Business.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IUserService userService) : ControllerBase
{

    [HttpPost("register")]
    public async Task<IActionResult> CreateUser(CreateUserDto userDto)
    {
        var response = await userService.CreateUserAsync(userDto);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDto>> Login(LoginDto loginDto)
    {
        var response = await userService.LoginAsync(loginDto);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }
}