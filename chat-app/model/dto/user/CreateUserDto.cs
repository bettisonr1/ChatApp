namespace model.dto.user;
public class CreateUserDto
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string Fullname { get; set; }
}
