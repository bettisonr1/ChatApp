using chat_app_c;
using Moq;
using Microsoft.EntityFrameworkCore;


namespace chat_app_c__test;

public class MessageServiceTest
{
    MessageService _messageService;

    Mock<IDbContextFactory<AppDbContext>> _dbContextFactory;
    Mock<AppDbContext> _appDbContext;
    Mock<DbSet<User>> _mockUserSet;
    Mock<DbSet<Group>> _mockGroupSet;
    Mock<DbSet<Message>> _mockMessageSet;

    public MessageServiceTest()
    {
        _appDbContext = new Mock<AppDbContext>();
        _mockUserSet = new Mock<DbSet<User>>();
        _mockGroupSet = new Mock<DbSet<Group>>();
        _mockMessageSet = new Mock<DbSet<Message>>();
        _mockUserSet.Setup(s => s.Attach(It.IsAny<User>()));
        _mockGroupSet.Setup(s => s.Attach(It.IsAny<Group>()));

        _appDbContext.Setup(s => s.Messages).Returns(_mockMessageSet.Object);
        _appDbContext.Setup(s => s.Users).Returns(_mockUserSet.Object);
        _appDbContext.Setup(s => s.Groups).Returns(_mockGroupSet.Object);

        // _appDbContext.Setup(s => s.SaveChangesAsync()).Returns(Task);
        _dbContextFactory = new Mock<IDbContextFactory<AppDbContext>>();
        _dbContextFactory.Setup(s => s.CreateDbContext()).Returns(_appDbContext.Object);
        _messageService = new MessageService(_dbContextFactory.Object);
    }

    [Fact]
    public async Task MessageService_PersistMessage_MessageSaves()
    {
        Message message = new Message
        {
            Content = "This is a created message for testing",
            GroupId = 1,
            SenderId = 2
        };

        Message returnedMessage = await _messageService.PersistMessage(message);

        _dbContextFactory.Verify(s => s.CreateDbContext(), Times.Once);
        _mockUserSet.Verify(s => s.Attach(It.Is<User>(u => u.Id == 2)), Times.Once);
        _mockGroupSet.Verify(s => s.Attach(It.Is<Group>(g => g.Id == 1)), Times.Once);
        _mockMessageSet.Verify(s => s.AddAsync(message, It.IsAny<CancellationToken>()), Times.Once);
        _appDbContext.Verify(s => s.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

    }
}
