using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CodeFirst.DTOs;
using CodeFirst.Models;
using CodeFirst.Repositories;
using CodeFirst.Services;

namespace CodeFirst.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly TokenService _tokenService;

        public AuthController(
            IUserRepository repository,
            TokenService tokenService)
        {
            _repository = repository;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                var existing = _repository.GetByEmail(dto.Email);

                if (existing != null)
                {
                    return BadRequest(new
                    {
                        message = "Email already registered"
                    });
                }

                var user = new User
                {
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Designation = dto.Designation,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt
                        .HashPassword(dto.Password)
                };

                if (!_repository.Register(user))
                {
                    return StatusCode(500, new
                    {
                        message = "Registration failed"
                    });
                }

                return Ok(new
                {
                    message = "Registration successful"
                });
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, new
                {
                    message = "Unable to save user details"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred during registration"
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var user = _repository.GetByEmail(dto.Email);

                if (user == null ||
                    !BCrypt.Net.BCrypt.Verify(
                        dto.Password, user.PasswordHash))
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });
                }

                var token = _tokenService.GenerateToken(user);

                return Ok(new
                {
                    message = "Login successful",
                    token = token,
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Designation
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred during login"
                });
            }
        }
    }
}