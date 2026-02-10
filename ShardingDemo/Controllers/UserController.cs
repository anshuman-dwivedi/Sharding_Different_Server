using Microsoft.AspNetCore.Mvc;
using ShardingDemo.Models;
using ShardingDemo.Services;

namespace ShardingDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IAuthService _authServices;

    public UserController(IAuthService authServices)
    {
        _authServices = authServices;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateUser(User user)
    {
        var result = await _authServices.CreateUser(user);
        return Ok(new { message = result });
    }

    [HttpPost("get")]
    public async Task<IActionResult> GetUser(User user)
    {
        var result = await _authServices.GetUser(user);

        if (result == null)
            return NotFound("User not found");

        return Ok(result);
    }
}
