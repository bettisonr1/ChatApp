using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace chat_app_c.model;

[Table("group")]
public class Group
{
    public Group(int id)
    {
        Id = id;
    }

    public Group()
    {
        
    }

    public Group(int id, List<User> members, User admin)
    {
        Id = id;
        this.members = members;
        this.admin = admin;
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }


    public List<User>? members;

    public User? admin;

    [Column("group_name")]
    public string? Groupname { get; set; }

    public ICollection<User> Users { get; set; } = [];
    public ICollection<UserGroup> UserGroup { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];

}
