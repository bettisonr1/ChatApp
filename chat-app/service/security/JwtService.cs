
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using chat_app_c.data;
using chat_app_c.model;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace chat_app_c.service.security;
public class JwtService(AppDbContext appDbContext,
    IConfiguration configuration, IPasswordHashService passwordHashService,
    ILogger<JwtService> logger) : IAuthService
{
    private readonly AppDbContext _dbContext = appDbContext;
    private readonly IConfiguration _configuration = configuration;
    private readonly IPasswordHashService _passwordHashService = passwordHashService;
    private readonly ILogger<JwtService> _logger = logger;

    public async Task<LoginResponseModel?> 
        Authenticate(LoginRequestModel request)
    {
        // 1. Perform some validation of the request - for now just on the Username
        // but here is where we would add password verification too
        // *****************
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            _logger.LogError("Username or password empty or null");
            return null;
        }

        User? u = await _dbContext.Users.SingleOrDefaultAsync(u => u.Username == request.Username) ?? throw new Exception("User was not found.");
        if (!_passwordHashService.VerifyPassword(request.Password, u.Password))
        {
            _logger.LogError("User {Username} failed password attempt", u.Username);
            throw new Exception("The password failed verification.");
        }
        // *****************

        // 2. We assemble the different parts of the token
        // issuer is the url issuing authority of the token - i.e us
        var issuer = _configuration["JwtConfig:Issuer"];
        // audience is the intended website for the claims we will add
        // -- the claims are the things we want to have in the token -- commonly username
        var audience = _configuration["JwtConfig:Audience"];
        // the secret key we use to hash the JWT
        var key = _configuration["JwtConfig:Key"];
        var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
        var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

        // 3. Using the parts above, we use C# libraries to assemble the tokenDescriptor
        // before creating and writing it
        var tokenDescriptior = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Name, request.Username)
            ]),
            Expires = tokenExpiryTimeStamp,
            Issuer = issuer,
            Audience = audience,
            // here we select HMA(...) as the algorithm to use to secure the key
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                SecurityAlgorithms.HmacSha512Signature
            )
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptior);
        var accessToken = tokenHandler.WriteToken(securityToken);

        _logger.LogInformation("JWT Access Token supplied to User {Username}. Expires at {expiryTimestamp}", u.Username, tokenExpiryTimeStamp);
        return new LoginResponseModel
        {
            AccessToken = accessToken,
            Username = request.Username,
            ExpiresIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds
        };
    }
}