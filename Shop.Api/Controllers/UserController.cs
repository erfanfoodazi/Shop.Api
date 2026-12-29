using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Application.Features.Auth.Login;
using Application.Features.Sellers.Commands.RegisterSeller;
using Application.Features.Users.Commands.CreateUser;
using Application.Features.Users.Commands.UpdateUser;
using Application.Features.Users.Queries.GetUserById;
using Application.Features.Users.Queries.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly ISender _sender;

        public UserController(ILogger<UserController> logger, ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        [HttpPost("Signup")]
        public async Task<IActionResult> RegisterUser(
            [FromBody] CreateUserCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("User with User Name : {userName} , Email {email} Registered successfully",
                command.UserName, command.Email);

            return CreatedAtAction(nameof(UserDetail), new { id = result.Id }, result);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("User with Email {email} login successful", command.Email);

            return Ok(result);
        }

        [HttpGet("UserDetail/{id}")]
        [Authorize]
        public async Task<IActionResult> UserDetail(int id, CancellationToken cancellationToken = default)
        {
            // Read current user identity from JWT token claims
            var currentUserId = GetUserId();
            var currentUserEmail = GetUserEmail();
            var currentUserName = GetUserName();

            // Fetch requested user
            var result = await _sender.Send(new GetUserByIdQuery(id), cancellationToken);
            if (result is null)
                return NotFound($"User with Id {id} not found.");

            // Only allow the user to see their own info
            if (currentUserId == 0 || result.Id != currentUserId)
                return Forbid();

            _logger.LogInformation("User {userName} ({email}) accessed their own profile",
                currentUserName, currentUserEmail);

            return Ok(result);
        }

        [HttpPut("UserDetail/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(
            int id,
            [FromBody] UpdateUserCommand command,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetUserId();

            // Only allow the user to update their own profile
            if (currentUserId == 0 || id != currentUserId)
                return Forbid();

            // Force ID from the token so client cannot update another user
            command = command with { Id = id };

            var result = await _sender.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUsersQuery(pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        [HttpPost("RegisterSeller")]
        [Authorize]
        public async Task<IActionResult> RegisterSeller([FromBody] RegisterSellerCommand command,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetUserId();

            var user = await _sender.Send(new GetUserByIdQuery(command.UserId), cancellationToken);
            if (user is null)
                return NotFound($"User with Id {command.UserId} not found.");

            if (currentUserId == 0 || currentUserId != user.Id)
                return Forbid();

            var seller = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("User {userName} was registered as a Seller", user.UserName);
            return Ok(seller);
        }

        // ---------- Helpers to read JWT token claims ----------

        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userId, out var id))
                return 0;

            return id;
        }

        private string GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }

        private string GetUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value
                ?? User.FindFirst(ClaimTypes.Email)?.Value
                ?? string.Empty;
        }
    }
}
