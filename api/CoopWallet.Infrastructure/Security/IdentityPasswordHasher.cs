using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Identity;

namespace CoopWallet.Infrastructure.Security;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<Member> _hasher = new();

    public string HashPassword(Member member, string password) => _hasher.HashPassword(member, password);

    public bool VerifyHashedPassword(Member member, string password, string passwordHash) =>
        _hasher.VerifyHashedPassword(member, passwordHash, password) is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
}
