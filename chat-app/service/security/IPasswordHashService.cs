using chat_app_c.model;

namespace chat_app_c.service.security;
public interface IPasswordHashService
{
    public bool VerifyPassword(string password, string passwordHash);
    public string Hash(string password);

}