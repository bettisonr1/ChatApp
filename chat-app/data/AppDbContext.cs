using chat_app_c.model;
using Microsoft.EntityFrameworkCore;

namespace chat_app_c.data;
public class AppDbContext : DbContext
{

    public AppDbContext()
    {
        
    }
    public AppDbContext(DbContextOptions options) : base(options)
    {

    }
    public virtual DbSet<Message> Messages { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Group> Groups { get; set; }
    public virtual DbSet<UserMessage> UserMessages { get; set; }
    public virtual DbSet<UserGroup> UserGroups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserGroup>()
            .HasKey(gu => new { gu.UserId, gu.GroupId });

        modelBuilder.Entity<UserGroup>()
            .HasOne(gu => gu.Group)
            .WithMany(g => g.UserGroup)
            .HasForeignKey(gu => gu.GroupId);

        modelBuilder.Entity<UserGroup>()
            .HasOne(gu => gu.User)
            .WithMany(u => u.UserGroup)
            .HasForeignKey(gu => gu.UserId);


        modelBuilder.Entity<UserMessage>()
            .HasKey(um => new { um.UserId, um.MessageId });

        modelBuilder.Entity<UserMessage>()
            .HasOne(um => um.User)
            .WithMany(u => u.UserMessages)
            .HasForeignKey(um => um.UserId);

        modelBuilder.Entity<UserMessage>()
            .HasOne(um => um.Message)
            .WithMany(m => m.UserMessages)
            .HasForeignKey(um => um.MessageId);


        base.OnModelCreating(modelBuilder);
    }


}
