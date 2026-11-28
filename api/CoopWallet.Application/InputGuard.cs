using System.Globalization;
using System.Text.RegularExpressions;

namespace CoopWallet.Application;

public static partial class InputGuard
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailPattern();

    public static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !EmailPattern().IsMatch(email.Trim()) || email.Trim().Length > 256)
        {
            throw AppException.Validation("El correo electrónico no es válido.",
                new Dictionary<string, string[]> { ["email"] = ["Formato de correo inválido."] });
        }

        return email.Trim().ToLowerInvariant();
    }

    public static void ValidatePassword(string password)
    {
        var errors = new List<string>();
        if (password.Length is < 8 or > 128) errors.Add("Debe tener entre 8 y 128 caracteres.");
        if (!password.Any(char.IsUpper)) errors.Add("Debe incluir una mayúscula.");
        if (!password.Any(char.IsLower)) errors.Add("Debe incluir una minúscula.");
        if (!password.Any(char.IsDigit)) errors.Add("Debe incluir un número.");
        if (!password.Any(c => !char.IsLetterOrDigit(c))) errors.Add("Debe incluir un carácter especial.");
        if (errors.Count > 0)
        {
            throw AppException.Validation("La contraseña no cumple la política de seguridad.",
                new Dictionary<string, string[]> { ["password"] = errors.ToArray() });
        }
    }

    public static string RequireText(string? value, int minimum, int maximum, string field, string label)
    {
        var text = value?.Trim() ?? string.Empty;
        if (text.Length < minimum || text.Length > maximum)
        {
            throw AppException.Validation($"{label} debe tener entre {minimum} y {maximum} caracteres.",
                new Dictionary<string, string[]> { [field] = [$"Longitud permitida: {minimum}-{maximum}."] });
        }

        return text;
    }

    public static void RequireMoney(decimal amount, decimal minimum, decimal maximum, string field)
    {
        if (amount < minimum || amount > maximum || decimal.Round(amount, 2) != amount)
        {
            throw AppException.Validation($"El monto debe estar entre {minimum.ToString("N2", CultureInfo.InvariantCulture)} y {maximum.ToString("N2", CultureInfo.InvariantCulture)}, con máximo dos decimales.",
                new Dictionary<string, string[]> { [field] = ["Monto inválido o precisión superior a dos decimales."] });
        }
    }

    public static (int PageNumber, int PageSize) Pagination(int pageNumber, int pageSize)
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100)
        {
            throw AppException.Validation("Paginación inválida.",
                new Dictionary<string, string[]> { ["pageNumber"] = ["pageNumber >= 1 y pageSize entre 1 y 100."] });
        }

        return (pageNumber, pageSize);
    }

    public static string RequireIdempotencyKey(string? key)
    {
        var value = key?.Trim() ?? string.Empty;
        if (value.Length is < 3 or > 128 || !value.All(c => char.IsLetterOrDigit(c) || c is '-' or '_'))
        {
            throw AppException.Validation("Idempotency-Key es obligatorio y debe tener 3-128 caracteres alfanuméricos, '-' o '_'.",
                new Dictionary<string, string[]> { ["Idempotency-Key"] = ["Clave de idempotencia inválida."] });
        }

        return value;
    }
}
