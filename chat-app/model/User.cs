using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace chat_app_c.model;

[Table("user")]
public class User
{
    public User()
    {

    }
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Column("full_name")]
    public string? Fullname { get; set; }

    [Column("user_name")]
    public required string Username { get; set; }

    [Column("password")]
    public required string Password { get; set; }

    public ICollection<UserGroup> UserGroup { get; set; } = [];

    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<UserMessage> UserMessages { get; set; } = new List<UserMessage>();
}
