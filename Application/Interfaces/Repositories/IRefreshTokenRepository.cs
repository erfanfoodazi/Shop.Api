using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken> CreateAsync(
        RefreshToken token,
        CancellationToken cancellationToken);

    Task<RefreshToken?> GetByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        RefreshToken token,
        CancellationToken cancellationToken);
}