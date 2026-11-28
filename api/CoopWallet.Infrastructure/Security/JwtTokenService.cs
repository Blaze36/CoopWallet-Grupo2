using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CoopWallet.Infrastructure.Security;

public sealed class JwtTokenService(IOptions<JwtOptions> options, IClock clock) : ITokenService
{
    public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(options.Value.RefreshTokenDays is >= 1 and <= 90 ? options.Value.RefreshTokenDays : 7);

    public AccessTokenResult CreateAccessToken(Member member)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Key) || Encoding.UTF8.GetByteCount(settings.Key) < 32)
        {
            throw new InvalidOperationException("Jwt:Key debe tener al menos 32 caracteres.");
        }

        var expiresAt = clock.UtcNow.AddMinutes(settings.AccessTokenMinutes is >= 1 and <= 60 ? settings.AccessTokenMinutes : 15);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, member.Id.ToString()),
            new(ClaimTypes.Email, member.Email),
            new(ClaimTypes.Role, member.Role),
            new("member_number", member.MemberNumber),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: clock.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);
        var handler = new JwtSecurityTokenHandler();
        if (handler.OutboundClaimTypeMap.Count > 0)
        {
            handler.OutboundClaimTypeMap.Clear();
        }

        return new AccessTokenResult(handler.WriteToken(token), expiresAt);
    }
}
