using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CoopWallet.Infrastructure.Data;

public static class DemoSeeder
{
    public static readonly Guid SocioOneId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SocioTwoId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid OfficialId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid AdminId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid AccountOneId = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111");
    public static readonly Guid AccountTwoId = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222");
    public static readonly Guid PendingLoanId = Guid.Parse("cccccccc-3333-3333-3333-333333333333");

    public static async Task SeedAsync(AppDbContext context, IServiceProvider services, CancellationToken cancellationToken = default)
    {
        if (await context.Members.AnyAsync(cancellationToken))
        {
            return;
        }

        var hasher = services.GetRequiredService<IPasswordHasher>();
        var now = DateTime.UtcNow;
        var socioOne = NewMember(SocioOneId, "SOC-0001", "Ana Martínez", "socio@coopwallet.test", "Socio123!", Roles.Socio);
        var socioTwo = NewMember(SocioTwoId, "SOC-0002", "Luis Fernández", "socio2@coopwallet.test", "Socio123!", Roles.Socio);
        var official = NewMember(OfficialId, "OFI-0001", "Carlos Oficial", "oficial@coopwallet.test", "Oficial123!", Roles.OficialCreditos);
        var admin = NewMember(AdminId, "ADM-0001", "Elena Administradora", "admin@coopwallet.test", "Admin123!", Roles.Administrador);
        context.Members.AddRange(socioOne, socioTwo, official, admin);

        var accountOne = new Account
        {
            Id = AccountOneId,
            MemberId = SocioOneId,
            AccountNumber = "001-000001",
            Balance = 4000m,
            Currency = "HNL",
            CreatedAtUtc = now.AddDays(-90)
        };
        var accountTwo = new Account
        {
            Id = AccountTwoId,
            MemberId = SocioTwoId,
            AccountNumber = "001-000002",
            Balance = 3000m,
            Currency = "HNL",
            CreatedAtUtc = now.AddDays(-90)
        };
        context.Accounts.AddRange(accountOne, accountTwo);
        context.Movements.AddRange(
            new Movement { AccountId = AccountOneId, Type = MovementType.Deposit, Amount = 5000m, BalanceAfter = 5000m, Description = "Aportación inicial", OccurredAtUtc = now.AddDays(-30) },
            new Movement { AccountId = AccountOneId, Type = MovementType.Debit, Amount = 1000m, BalanceAfter = 4000m, Description = "Retiro de demostración", OccurredAtUtc = now.AddDays(-10) },
            new Movement { AccountId = AccountTwoId, Type = MovementType.Deposit, Amount = 2500m, BalanceAfter = 2500m, Description = "Aportación inicial", OccurredAtUtc = now.AddDays(-30) },
            new Movement { AccountId = AccountTwoId, Type = MovementType.Credit, Amount = 500m, BalanceAfter = 3000m, Description = "Abono de demostración", OccurredAtUtc = now.AddDays(-5) });
        context.LoanApplications.Add(new LoanApplication
        {
            Id = PendingLoanId,
            MemberId = SocioOneId,
            Amount = 5000m,
            TermMonths = 12,
            LoanType = LoanType.Personal,
            AnnualInterestRate = LoanRules.PersonalAnnualInterestRate,
            MonthlyPayment = 458.31m,
            TotalPayment = 5499.72m,
            Purpose = "Capital de trabajo para pequeño comercio",
            Status = LoanStatus.Pending,
            CreatedAtUtc = now.AddDays(-2)
        });
        context.Notifications.Add(new Notification
        {
            MemberId = SocioOneId,
            Title = "Bienvenido a CoopWallet",
            Message = "Cuenta de demostración verificada. DemoMode está activo.",
            Kind = NotificationKind.General,
            RelatedEntityId = SocioOneId,
            CreatedAtUtc = now
        });
        await context.SaveChangesAsync(cancellationToken);

        Member NewMember(Guid id, string number, string name, string email, string password, string role)
        {
            var member = new Member
            {
                Id = id,
                MemberNumber = number,
                FullName = name,
                Email = email,
                Role = role,
                EmailVerified = true,
                CreatedAtUtc = now
            };
            member.PasswordHash = hasher.HashPassword(member, password);
            return member;
        }
    }
}
