using Application.Features.Users.DTOs;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;
using MediatR;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Auth.Login;

public class LoginHandler
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LoginHandler(
        IUserService userService,
        IJwtService jwtService,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _userService = userService;
        _jwtService = jwtService;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Find user
        var user = await _userService.FindByEmailAsync(
            request.Email, cancellationToken);

        if (user is null)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        // 2. Check password
        var passwordResult =
            await _userService.CheckPasswordAsync(
                request.Email, request.Password, cancellationToken);

        if (!passwordResult)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        // 3. Get user roles
        var roles = await _userService.GetRolesAsync(
            user.Id, cancellationToken);

        // 4. Generate access token
        var accessToken = _jwtService.GenerateAccessToken(
            user.Id,
            user.Email,
            roles);

        var accessTokenExpiration =
            DateTime.UtcNow.AddMinutes(15);

        // 5. Generate refresh token
        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        // 6. Hash refresh token
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(refreshToken)));

        var refreshTokenExpiration =
            DateTime.UtcNow.AddDays(7);

        // 7. Create domain entity
        var refreshTokenEntity = new RefreshToken(
            user.Id,
            tokenHash,
            refreshTokenExpiration);

        // 8. Save refresh token
        await _refreshTokenRepository.CreateAsync(
            refreshTokenEntity,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        // 9. Return response
        return new LoginResponse(
            accessToken,
            refreshToken,
            accessTokenExpiration,
            refreshTokenExpiration);
    }
}
