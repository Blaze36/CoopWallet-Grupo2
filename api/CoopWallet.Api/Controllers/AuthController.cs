using CoopWallet.Application;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RegisterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Register), new { id = response.MemberId }, response);
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAlias(MobileRegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RegisterAsync(new RegisterRequest
        {
            MemberNumber = request.NumeroSocio,
            FullName = request.Nombre,
            Email = request.Email,
            Password = request.Password
        }, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("verificar")]
    public async Task<IActionResult> Verify(VerifyEmailRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.VerifyEmailAsync(request, cancellationToken));

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmailAlias(MobileVerifyEmailRequest request, CancellationToken cancellationToken)
    {
        var code = request.Codigo ?? request.Code ?? request.Token ?? string.Empty;
        return Ok(await authService.VerifyEmailAsync(new VerifyEmailRequest { Email = request.Email, Code = code }, cancellationToken));
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.LoginAsync(request, cancellationToken));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.RefreshAsync(request, cancellationToken));

    [HttpPost("olvidar-contrasena")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.ForgotPasswordAsync(request, cancellationToken));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPasswordAlias(MobileForgotPasswordRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.ForgotPasswordAsync(new ForgotPasswordRequest { Email = request.Correo ?? request.Email ?? string.Empty }, cancellationToken));

    [HttpPost("restablecer-contrasena")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.ResetPasswordAsync(request, cancellationToken));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPasswordAlias(MobileResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var code = request.Codigo ?? request.Code ?? request.Token ?? string.Empty;
        var password = request.NuevaPassword ?? request.Password ?? request.NewPassword ?? string.Empty;
        return Ok(await authService.ResetPasswordAsync(new ResetPasswordRequest
        {
            Email = request.Correo ?? request.Email ?? string.Empty,
            Code = code,
            NewPassword = password
        }, cancellationToken));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(request, cancellationToken);
        return NoContent();
    }
}
