
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Tax___Accounts_Module_Clone_Implementation.DTOs.ActingOfficeUsers;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Services;
using Tax___Accounts_Module_Clone_Implementation.Settings;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ActingOfficeUserController : ControllerBase
    {
        private readonly IMongoCollection<ActingOfficeUsers> _users;
        private readonly PasswordHasher<ActingOfficeUsers> _passwordHasher;
        private readonly JwtSettings _jwtSettings;

        public ActingOfficeUserController(
            MongoDbContext context,
            IOptions<JwtSettings> jwtSettings)
        {
            _users = context.Users;
            _passwordHasher = new PasswordHasher<ActingOfficeUsers>();
            _jwtSettings = jwtSettings.Value;
        }

        // POST: api/ActingOfficeUser/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.FullName) ||
                    string.IsNullOrWhiteSpace(dto.Email) ||
                    string.IsNullOrWhiteSpace(dto.Password))
                {
                    return BadRequest(new
                    {
                        message = "Full name, email and password are required."
                    });
                }

                string email = dto.Email.Trim().ToLowerInvariant();

                var existingUser = await _users
                    .Find(user => user.Email == email)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    return Conflict(new
                    {
                        message = "Email is already registered."
                    });
                }

                var user = new ActingOfficeUsers
                {
                    FullName = dto.FullName.Trim(),
                    Email = email,
                    Role = "Client",
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    dto.Password
                );

                await _users.InsertOneAsync(user);

                return Ok(new
                {
                    message = "User registered successfully.",
                    userId = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    role = user.Role,
                    createdAt = user.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while registering the user.",
                        error = ex.Message
                    }
                );
            }
        }

        // POST: api/ActingOfficeUser/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.Email) ||
                    string.IsNullOrWhiteSpace(dto.password))
                {
                    return BadRequest(new
                    {
                        message = "Email and password are required."
                    });
                }

                string email = dto.Email.Trim().ToLowerInvariant();

                var user = await _users
                    .Find(u => u.Email == email)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password."
                    });
                }

                var result = _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.password
                );

                if (result == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password."
                    });
                }

                // Create JWT Claims
                var claims = new[]
                {
                    new Claim("sub", user.Id!),
                    new Claim("email", user.Email),
                    new Claim("name", user.FullName),
                    new Claim(
                        "role",
                        string.IsNullOrWhiteSpace(user.Role)
                            ? "Client"
                            : user.Role
                    )
                };

                // Create Security Key
                var keyBytes = Convert.FromBase64String(
                    _jwtSettings.SecretKey
                );

                var securityKey = new SymmetricSecurityKey(keyBytes);

                // Signing Credentials
                var credentials = new SigningCredentials(
                    securityKey,
                    SecurityAlgorithms.HmacSha256
                );

                // Generate JWT Token
                var token = new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(
                        _jwtSettings.ExpiryInMinutes
                    ),
                    signingCredentials: credentials
                );

                var tokenString = new JwtSecurityTokenHandler()
                    .WriteToken(token);

                return Ok(new
                {
                    message = "Login successful.",
                    token = tokenString,
                    expiresAt = token.ValidTo,
                    user = new
                    {
                        userId = user.Id,
                        fullName = user.FullName,
                        email = user.Email,
                        role = string.IsNullOrWhiteSpace(user.Role)
                            ? "Client"
                            : user.Role
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while processing the login request.",
                        error = ex.Message
                    }
                );
            }
        }

        // GET: api/ActingOfficeUser
        [Authorize(Roles = "Admin,Client")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _users
                    .Find(_ => true)
                    .ToListAsync();

                if (!users.Any())
                {
                    return NotFound(new
                    {
                        message = "No users found."
                    });
                }

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving users.",
                        error = ex.Message
                    }
                );
            }
        }

        // GET: api/ActingOfficeUser/{id}
        [Authorize(Roles = "Admin, Client")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest(new
                    {
                        message = "User ID is required."
                    });
                }

                var user = await _users
                    .Find(u => u.Id == id)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = $"User with ID '{id}' was not found."
                    });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving the user.",
                        error = ex.Message
                    }
                );
            }
        }
    }
}
