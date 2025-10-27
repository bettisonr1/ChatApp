namespace chat_app_c
{
    public class LoginResponseModel {
        public string? Username { get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
    }
    
}