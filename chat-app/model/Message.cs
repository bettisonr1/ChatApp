using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace chat_app_c.model;

[Table("message")]
public class Message
{

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }
    public required string Content { get; set; }

    [ForeignKey("Group")]
    public required int GroupId { get; set; }
    public Group? Group { get; set; }

    [ForeignKey("User")]
    public required int SenderId { get; set; }
    public User? Sender { get; set; }

    public ICollection<UserMessage> UserMessages { get; set; } = [];

}