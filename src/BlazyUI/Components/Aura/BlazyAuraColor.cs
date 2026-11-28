namespace BlazyUI;

/// <summary>
/// Light color for the Aura component. Applied as a text color on the wrapper (the aura uses
/// currentColor), so it only affects the Default, Dual and Glow variants.
/// </summary>
public enum BlazyAuraColor
{
    /// <summary>Inherits the current text color (no class).</summary>
    Default,
    /// <summary>Neutral color (text-neutral).</summary>
    Neutral,
    /// <summary>Primary color (text-primary).</summary>
    Primary,
    /// <summary>Secondary color (text-secondary).</summary>
    Secondary,
    /// <summary>Accent color (text-accent).</summary>
    Accent,
    /// <summary>Info color (text-info).</summary>
    Info,
    /// <summary>Success color (text-success).</summary>
    Success,
    /// <summary>Warning color (text-warning).</summary>
    Warning,
    /// <summary>Error color (text-error).</summary>
    Error
}
