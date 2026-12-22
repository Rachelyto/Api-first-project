using Entity;
using Moq;
using Repository;
using Service;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private const string WeakPassword = "1234";
        private const string StrongPassword = "Gr8-Lemon-Tractor-Window!";

        private readonly Mock<IUserRepository> _repositoryMock = new Mock<IUserRepository>();
        private readonly UserService _service;

        public UserServiceTests()
        {
            _service = new UserService(_repositoryMock.Object);
        }

        private static User CreateUser(string password) => new User
        {
            FirstName = "Dana",
            LastName = "Levi",
            Email = "dana@example.com",
            Password = password
        };

        [Fact]
        public void ValidatePassword_WeakPassword_ScoresBelowThree()
        {
            int score = _service.ValidatePassword(WeakPassword);

            Assert.InRange(score, 0, 2);
        }

        [Fact]
        public void ValidatePassword_StrongPassword_ScoresAtLeastThree()
        {
            int score = _service.ValidatePassword(StrongPassword);

            Assert.InRange(score, 3, 4);
        }

        [Fact]
        public async Task GetUserById_ReturnsUserFromRepository()
        {
            User user = CreateUser(StrongPassword);
            _repositoryMock.Setup(r => r.GetUserById(5)).ReturnsAsync(user);

            User result = await _service.GetUserById(5);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task AddUser_StrongPassword_SavesUser()
        {
            User user = CreateUser(StrongPassword);
            _repositoryMock.Setup(r => r.AddUser(user)).ReturnsAsync(user);

            User result = await _service.AddUser(user);

            Assert.Same(user, result);
            _repositoryMock.Verify(r => r.AddUser(user), Times.Once);
        }

        [Fact]
        public async Task AddUser_WeakPassword_ReturnsNullWithoutSaving()
        {
            User result = await _service.AddUser(CreateUser(WeakPassword));

            Assert.Null(result);
            _repositoryMock.Verify(r => r.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            LoginUser loginUser = new LoginUser { Email = "dana@example.com", Password = StrongPassword };
            User user = CreateUser(StrongPassword);
            _repositoryMock.Setup(r => r.GetUserByEmailAndPassword(loginUser)).ReturnsAsync(user);

            User result = await _service.Login(loginUser);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetUserByEmailAndPassword(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            User result = await _service.Login(new LoginUser { Email = "dana@example.com", Password = "wrong" });

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_StrongPassword_SavesUser()
        {
            User user = CreateUser(StrongPassword);
            _repositoryMock.Setup(r => r.UpdateUser(5, user)).ReturnsAsync(user);

            User result = await _service.UpdateUser(5, user);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task UpdateUser_WeakPassword_ReturnsNullWithoutSaving()
        {
            User result = await _service.UpdateUser(5, CreateUser(WeakPassword));

            Assert.Null(result);
            _repositoryMock.Verify(r => r.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
