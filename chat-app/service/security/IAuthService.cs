namespace chat_app_c
{
    public interface IAuthService
    {
        public Task<LoginResponseModel?> Authenticate(LoginRequestModel request);
    }
}