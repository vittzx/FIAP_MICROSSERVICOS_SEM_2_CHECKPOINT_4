using Microsoft.AspNetCore.Mvc;
using UserSessionApp.Api.Services;

namespace UserSessionApp.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;

    public AuthController(UserService userService)
    {
        _userService = userService;
    }

    public record LoginRequest(string Email);


    [HttpPost("/login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        ValidarEmail(request.Email)

        var user = await _userService.LoginAsync(request.Email);
        if (user == null) return NotFound("Usuário não encontrado");

        return Ok(user);
    }

    private async void ValidarEmail(String email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("Email é obrigatório");
    }
}
