using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using CodeFirst.Controllers;
using CodeFirst.DTOs;
using CodeFirst.Models;
using CodeFirst.Repositories;
using CodeFirst.Services;

namespace CodeFirst.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IUserRepository> _repository;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _repository = new Mock<IUserRepository>();

            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] = new string('a', 64),
                ["Jwt:Issuer"] = "TestAPI",
                ["Jwt:Audience"] = "TestClient",
                ["Jwt:ExpiryInMinutes"] = "60"
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var tokenService = new TokenService(configuration);

            _controller = new AuthController(
                _repository.Object,
                tokenService
            );
        }

        [Fact]
        public void Register_ValidUser_ReturnsOk()
        {
            var dto = new RegisterDto
            {
                Name = "Test Teacher",
                DateOfBirth = new DateTime(1990, 5, 15),
                Designation = "Teacher",
                Email = "teacher@example.com",
                Password = "Teacher@123"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns((User?)null);

            User? savedUser = null;

            _repository.Setup(r => r.Register(It.IsAny<User>()))
                .Callback<User>(u => savedUser = u)
                .Returns(true);

            var result = _controller.Register(dto);

            Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(savedUser);

            Assert.True(BCrypt.Net.BCrypt.Verify(
                dto.Password, savedUser!.PasswordHash));
        }

        [Fact]
        public void Register_DuplicateEmail_ReturnsBadRequest()
        {
            var dto = new RegisterDto
            {
                Email = "teacher@example.com"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns(new User());

            var result = _controller.Register(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Login_ValidCredentials_ReturnsOk()
        {
            var dto = new LoginDto
            {
                Email = "teacher@example.com",
                Password = "Teacher@123"
            };

            var user = new User
            {
                UserId = 1,
                Name = "Test Teacher",
                Email = dto.Email,
                Designation = "Teacher",
                PasswordHash = BCrypt.Net.BCrypt
                    .HashPassword(dto.Password)
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns(user);

            var result = _controller.Login(dto);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void Login_InvalidCredentials_ReturnsUnauthorized()
        {
            var dto = new LoginDto
            {
                Email = "unknown@example.com",
                Password = "WrongPassword"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Returns((User?)null);

            var result = _controller.Login(dto);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public void Login_RepositoryException_Returns500()
        {
            var dto = new LoginDto
            {
                Email = "teacher@example.com",
                Password = "Teacher@123"
            };

            _repository.Setup(r => r.GetByEmail(dto.Email))
                .Throws(new Exception("Database error"));

            var result = _controller.Login(dto);

            var response = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, response.StatusCode);
        }
    }
}