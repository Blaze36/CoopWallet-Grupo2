using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api;

public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentMemberId
    {
        get
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : throw new Application.AppException(401, "unauthorized", "Sesión inválida.");
        }
    }
}
