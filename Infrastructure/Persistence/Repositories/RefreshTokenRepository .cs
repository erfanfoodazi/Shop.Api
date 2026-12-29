using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ShopDbContext _context;

    public RefreshTokenRepository(ShopDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken> CreateAsync(
        RefreshToken token,
        CancellationToken cancellationToken)
    {
        await _context.RefreshTokens.AddAsync(
            token, cancellationToken);

        return token;
    }

    public async Task<RefreshToken?> GetByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken)
    {
        return await _context.RefreshTokens
            .FirstOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);
    }

    public Task UpdateAsync(
        RefreshToken token,
        CancellationToken cancellationToken)
    {
        _context.RefreshTokens.Update(token);

        return Task.CompletedTask;
    }
}