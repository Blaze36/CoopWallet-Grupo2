using CoopWallet.Application.Abstractions;

namespace CoopWallet.Application.Options;

public sealed class DemoModeOptions : IDemoMode
{
    public const string SectionName = "DemoMode";
    public bool Enabled { get; set; } = true;
}

