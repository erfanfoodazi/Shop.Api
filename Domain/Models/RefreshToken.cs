using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class RefreshToken
{
    public int Id { get; private set; }

    public int UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    public bool IsActive => !IsRevoked && !IsExpired;

    private RefreshToken() { }

    public RefreshToken(
        int userId,
        string tokenHash,
        DateTime expiresAt)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid UserId");

        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("Invalid Token");

        if (expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Invalid expiration");

        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    public void Revoke()
    {
        if (IsRevoked)
            throw new InvalidOperationException(
                "Token already revoked");

        RevokedAt = DateTime.UtcNow;
    }
}
}