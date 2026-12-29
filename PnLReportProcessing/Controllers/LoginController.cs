using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PnL.Application.DTO;
using PnL.Application.Interfaces;

namespace PnLReportProcessing.Controllers
{
    [Route("api/Login")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly ITokenService _tokenService;

        public LoginController(ILoginService loginService, ITokenService tokenService)
        {
            _loginService = loginService;
            _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!await _loginService.ValidateUserAsync(request))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }
            var result = _tokenService.CreateToken(request.Username);
            return Ok(result);
        }
    }
}