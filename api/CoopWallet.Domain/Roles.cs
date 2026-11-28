namespace CoopWallet.Domain;

public static class Roles
{
    public const string Socio = "Socio";
    public const string OficialCreditos = "OficialCreditos";
    public const string Administrador = "Administrador";
    public const string CreditStaff = OficialCreditos + "," + Administrador;
    public static readonly IReadOnlyCollection<string> All = [Socio, OficialCreditos, Administrador];
}
