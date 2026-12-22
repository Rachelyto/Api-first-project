using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Service;
using Tests.Helpers;
using webAPI.Controllers;

namespace Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _serviceMock = new Mock<IUserService>();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _controller = new UsersController(
                _serviceMock.Object,
                new ConfigurationBuilder().Build(),
                NullLogger<UsersController>.Instance,
                TestMapper.Create());
        }

        private static User CreateSavedUser() => new User
        {
            Id = 5,
            FirstName = "Dana",
            LastName = "Levi",
            Email = "dana@example.com",
            Password = "Gr8-Lemon-Tractor-Window!"
        };

        private static UserDTORequest CreateUserRequest() =>
            new UserDTORequest("Dana", "Levi", "dana@example.com", "Gr8-Lemon-Tractor-Window!");

        private static readonly UserDTOResponse ExpectedUserResponse = new UserDTOResponse(5, "Dana", "Levi", "dana@example.com");

        [Fact]
        public async Task GetById_WhenUserExists_ReturnsOkWithoutPassword()
        {
            _serviceMock.Setup(s => s.GetUserById(5)).ReturnsAsync(CreateSavedUser());

            ActionResult result = await _controller.Get(5);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(ExpectedUserResponse, okResult.Value);
        }

        // Legacy behaviour: a missing user returns 204, not the 404 the coding rules ask for.
        [Fact]
        public async Task GetById_WhenUserMissing_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.GetUserById(It.IsAny<int>())).ReturnsAsync((User)null!);

            ActionResult result = await _controller.Get(999);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void PasswordCheck_ReturnsScoreFromService()
        {
            _serviceMock.Setup(s => s.ValidatePassword("abc")).Returns(1);

            int score = _controller.PasswordCheck("abc");

            Assert.Equal(1, score);
        }

        [Fact]
        public async Task Post_WhenUserSaved_ReturnsCreatedAtNewUserId()
        {
            _serviceMock
                .Setup(s => s.AddUser(It.Is<User>(u => u.Email == "dana@example.com" && u.Password == "Gr8-Lemon-Tractor-Window!")))
                .ReturnsAsync(CreateSavedUser());

            ActionResult<UserDTOResponse> result = await _controller.Post(CreateUserRequest());

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            Assert.Equal(5, createdResult.RouteValues!["id"]);
            Assert.Equal(ExpectedUserResponse, createdResult.Value);
        }

        [Fact]
        public async Task Post_WhenPasswordRejected_ReturnsBadRequest()
        {
            _serviceMock.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _controller.Post(CreateUserRequest());

            Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            LoginUser loginUser = new LoginUser { Email = "dana@example.com", Password = "Gr8-Lemon-Tractor-Window!" };
            _serviceMock.Setup(s => s.Login(loginUser)).ReturnsAsync(CreateSavedUser());

            ActionResult<UserDTOResponse> result = await _controller.Post(loginUser);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(ExpectedUserResponse, okResult.Value);
        }

        // Legacy behaviour: failed login returns 204.
        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _controller.Post(new LoginUser { Email = "dana@example.com", Password = "wrong" });

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Put_WhenUserUpdated_ReturnsOkWithUser()
        {
            _serviceMock
                .Setup(s => s.UpdateUser(5, It.Is<User>(u => u.Email == "dana@example.com")))
                .ReturnsAsync(CreateSavedUser());

            ActionResult<UserDTOResponse> result = await _controller.Put(5, CreateUserRequest());

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(ExpectedUserResponse, okResult.Value);
        }

        [Fact]
        public async Task Put_WhenPasswordRejected_ReturnsBadRequest()
        {
            _serviceMock.Setup(s => s.UpdateUser(It.IsAny<int>(), It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _controller.Put(5, CreateUserRequest());

            Assert.IsType<BadRequestResult>(result.Result);
        }
    }
}
