namespace BlazyUI;

/// <summary>
/// Alignment of the tooltip along its position axis (DaisyUI 5.6+).
/// </summary>
public enum BlazyTooltipAlign
{
    /// <summary>No alignment modifier (centered by default).</summary>
    Default,
    /// <summary>Aligns the tooltip to the start edge of the element (tooltip-start).</summary>
    Start,
    /// <summary>Explicitly centers the tooltip on the element (tooltip-center).</summary>
    Center,
    /// <summary>Aligns the tooltip to the end edge of the element (tooltip-end).</summary>
    End
}
