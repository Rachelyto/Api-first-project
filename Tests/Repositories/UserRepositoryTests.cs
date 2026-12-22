using Entity;
using Repository;
using Tests.Helpers;

namespace Tests.Repositories
{
    public class UserRepositoryTests
    {
        private readonly string _databaseName = TestDbContextFactory.CreateDatabaseName();

        private static User CreateUser(string email = "dana@example.com", string password = "Secret-Pass-123") => new User
        {
            FirstName = "Dana",
            LastName = "Levi",
            Email = email,
            Password = password
        };

        private async Task<User> SeedUserAsync(User user)
        {
            using MyStoreDBContext seedContext = TestDbContextFactory.CreateContext(_databaseName);
            seedContext.Users.Add(user);
            await seedContext.SaveChangesAsync();
            return user;
        }

        private UserRepository CreateRepository() => new UserRepository(TestDbContextFactory.CreateContext(_databaseName));

        [Fact]
        public async Task GetUsers_ReturnsEveryUser()
        {
            await SeedUserAsync(CreateUser("a@example.com"));
            await SeedUserAsync(CreateUser("b@example.com"));

            IEnumerable<User> users = await CreateRepository().GetUsers();

            Assert.Equal(2, users.Count());
        }

        [Fact]
        public async Task GetUserById_WhenUserExists_ReturnsUser()
        {
            User existingUser = await SeedUserAsync(CreateUser());

            User foundUser = await CreateRepository().GetUserById(existingUser.Id);

            Assert.NotNull(foundUser);
            Assert.Equal("dana@example.com", foundUser.Email);
        }

        [Fact]
        public async Task GetUserById_WhenUserMissing_ReturnsNull()
        {
            User foundUser = await CreateRepository().GetUserById(999);

            Assert.Null(foundUser);
        }

        [Fact]
        public async Task AddUser_SavesUserAndAssignsId()
        {
            User createdUser = await CreateRepository().AddUser(CreateUser());

            Assert.NotEqual(0, createdUser.Id);
            using MyStoreDBContext verifyContext = TestDbContextFactory.CreateContext(_databaseName);
            Assert.NotNull(await verifyContext.Users.FindAsync(createdUser.Id));
        }

        [Fact]
        public async Task GetUserByEmailAndPassword_WhenCredentialsMatch_ReturnsUser()
        {
            User existingUser = await SeedUserAsync(CreateUser());
            LoginUser loginUser = new LoginUser { Email = existingUser.Email, Password = existingUser.Password };

            User foundUser = await CreateRepository().GetUserByEmailAndPassword(loginUser);

            Assert.NotNull(foundUser);
            Assert.Equal(existingUser.Id, foundUser.Id);
        }

        [Fact]
        public async Task GetUserByEmailAndPassword_WhenPasswordWrong_ReturnsNull()
        {
            User existingUser = await SeedUserAsync(CreateUser());
            LoginUser loginUser = new LoginUser { Email = existingUser.Email, Password = "wrong" };

            User foundUser = await CreateRepository().GetUserByEmailAndPassword(loginUser);

            Assert.Null(foundUser);
        }

        [Fact]
        public async Task GetUserByEmailAndPassword_WhenEmailUnknown_ReturnsNull()
        {
            User existingUser = await SeedUserAsync(CreateUser());
            LoginUser loginUser = new LoginUser { Email = "nobody@example.com", Password = existingUser.Password };

            User foundUser = await CreateRepository().GetUserByEmailAndPassword(loginUser);

            Assert.Null(foundUser);
        }

        [Fact]
        public async Task UpdateUser_SetsIdFromRouteAndSavesChanges()
        {
            User existingUser = await SeedUserAsync(CreateUser());
            User userToUpdate = CreateUser("new@example.com");
            userToUpdate.FirstName = "Rivka";

            User updatedUser = await CreateRepository().UpdateUser(existingUser.Id, userToUpdate);

            Assert.Equal(existingUser.Id, updatedUser.Id);
            using MyStoreDBContext verifyContext = TestDbContextFactory.CreateContext(_databaseName);
            User? storedUser = await verifyContext.Users.FindAsync(existingUser.Id);
            Assert.NotNull(storedUser);
            Assert.Equal("Rivka", storedUser.FirstName);
            Assert.Equal("new@example.com", storedUser.Email);
        }
    }
}
