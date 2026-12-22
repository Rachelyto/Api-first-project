using DTO;
using Entity;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration
{
    public class UsersApiTests : IntegrationTestBase
    {
        private const string WeakPassword = "1234";

        public UsersApiTests(IntegrationTestFactory factory) : base(factory) { }

        private static UserDTORequest CreateUserRequest(string password = StrongPassword) =>
            new UserDTORequest("Dana", "Levi", "dana@example.com", password);

        [Fact]
        public async Task PostUser_ValidUser_ReturnsCreatedWithLocationAndNoPassword()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users", CreateUserRequest());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            UserDTOResponse? createdUser = await response.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.Equal(new UserDTOResponse(createdUser!.Id, "Dana", "Levi", "dana@example.com"), createdUser);
            Assert.EndsWith($"/api/Users/{createdUser.Id}", response.Headers.Location!.ToString());
            Assert.DoesNotContain("password", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task PostUser_ThenGetByLocation_ReturnsSameUser()
        {
            HttpResponseMessage createResponse = await Client.PostAsJsonAsync("api/Users", CreateUserRequest());
            UserDTOResponse? createdUser = await createResponse.Content.ReadFromJsonAsync<UserDTOResponse>();

            HttpResponseMessage getResponse = await Client.GetAsync(createResponse.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.Equal(createdUser, await getResponse.Content.ReadFromJsonAsync<UserDTOResponse>());
        }

        [Fact]
        public async Task PostUser_WeakPassword_ReturnsBadRequestAndSavesNothing()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users", CreateUserRequest(WeakPassword));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            await using var dbContext = Factory.CreateDbContext();
            Assert.Empty(dbContext.Users);
        }

        // [ApiController] validates the DTO's [Required]/[EmailAddress] before the action runs.
        [Fact]
        public async Task PostUser_MissingPasswordAndBadEmail_ReturnsValidationProblem()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users",
                new { firstName = "Dana", lastName = "Levi", email = "not-an-email" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            string body = await response.Content.ReadAsStringAsync();
            Assert.Contains("Password", body);
            Assert.Contains("Email", body);
        }

        [Fact]
        public async Task GetUser_WhenMissing_ReturnsNoContent()
        {
            HttpResponseMessage response = await Client.GetAsync("api/Users/999999");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            User existingUser = await SeedUserAsync();

            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users/login",
                new LoginUser { Email = existingUser.Email, Password = StrongPassword });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            UserDTOResponse? loggedInUser = await response.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.Equal(existingUser.Id, loggedInUser!.Id);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNoContent()
        {
            User existingUser = await SeedUserAsync();

            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users/login",
                new LoginUser { Email = existingUser.Email, Password = "wrong" });

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task PutUser_ValidUpdate_ReturnsOkAndSavesChanges()
        {
            User existingUser = await SeedUserAsync();
            UserDTORequest userToUpdate = new UserDTORequest("Rivka", "Levi", "rivka@example.com", StrongPassword);

            HttpResponseMessage response = await Client.PutAsJsonAsync($"api/Users/{existingUser.Id}", userToUpdate);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            await using var dbContext = Factory.CreateDbContext();
            User? storedUser = await dbContext.Users.FindAsync(existingUser.Id);
            Assert.Equal("Rivka", storedUser!.FirstName);
            Assert.Equal("rivka@example.com", storedUser.Email);
        }

        [Fact]
        public async Task PutUser_WeakPassword_ReturnsBadRequestAndKeepsUser()
        {
            User existingUser = await SeedUserAsync();

            HttpResponseMessage response = await Client.PutAsJsonAsync($"api/Users/{existingUser.Id}",
                new UserDTORequest("Rivka", "Levi", "rivka@example.com", WeakPassword));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            await using var dbContext = Factory.CreateDbContext();
            Assert.Equal("Dana", (await dbContext.Users.FindAsync(existingUser.Id))!.FirstName);
        }

        [Fact]
        public async Task CheckPassword_ReturnsStrengthScore()
        {
            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Users/checkPassword", StrongPassword);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.InRange(await response.Content.ReadFromJsonAsync<int>(), 3, 4);
        }
    }
}
