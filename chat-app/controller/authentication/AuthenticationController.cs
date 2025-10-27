using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace chat_app_c
{
    [Route("api/{controller}")]
    [ApiController]
    public class AuthenticationController(IAuthService authService, ILogger<AuthenticationController> logger) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly ILogger<AuthenticationController> _logger = logger;

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            _logger.LogInformation("Authentication process started for {}", request.Username);
            var result = await _authService.Authenticate(request);
            if (result == null)
            {
                return Unauthorized();
            }
            return result;
        }
    }
}