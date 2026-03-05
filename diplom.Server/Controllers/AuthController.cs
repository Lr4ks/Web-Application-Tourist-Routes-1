using Microsoft.AspNetCore.Mvc;
using diplom.Server.Repositories;
using diplomServer.Models;
using diplom.Server.Algorithms;
using diplom.Server.DTO;
using BCrypt.Net;

namespace diplom.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUserRepository userRepository,
        ILogger<AuthController> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            _logger.LogInformation($"Attempting to verify password for {loginDto.UserEmail}");
            _logger.LogInformation($"Input password: {loginDto.UserPassword}");
            _logger.LogInformation($"Stored hash: {loginDto.UserPassword}");

            var user = await _userRepository.GetByEmailAsync(loginDto.UserEmail);

            if (user == null)
            {
                _logger.LogWarning($"User not found: {loginDto.UserEmail}");
                return Unauthorized("Invalid credentials");
            }

            bool isPasswordValid = PasswordHash.Verify(loginDto.UserPassword, user.UserPassword);

            if (!isPasswordValid)
            {
                _logger.LogWarning($"Invalid password for: {loginDto.UserEmail}");
                _logger.LogWarning($"Input password: {loginDto.UserPassword}");
                _logger.LogWarning($"Stored password/hash: {user.UserPassword}");
                return Unauthorized("Invalid credentials");
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);

            _logger.LogInformation($"Successful login: {user.UserEmail}");

            return Ok(new
            {
                user.UserId,
                user.UserEmail,
                user.FIO
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login error");
            return StatusCode(500, new
            {
                Message = "Internal server error",
                Details = ex.Message
            });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrDto dto)
    {
        try
        {
            if (await _userRepository.ExistsAsync(dto.UserEmail))
            {
                return Conflict("User with this email already exists");
            }
            var hashedPassword = PasswordHash.HashPassword(dto.UserPassword);
            var user = new User
            {
                FIO = dto.FIO,
                UserEmail = dto.UserEmail,
                UserPassword = hashedPassword,
                UserPhone  = dto.UserPhone,
            };

            var createdUser = await _userRepository.CreateAsync(user);

            return CreatedAtAction(
                nameof(GetUser),
                new { id = createdUser.UserId },
                new
                {
                    createdUser.UserId,
                    createdUser.UserEmail,
                    createdUser.FIO,
                    createdUser.UserPhone
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user == null ? NotFound() : Ok(user);
    }
}