// src/BlazyUI/Components/Modal/BlazyModalOptions.cs
namespace BlazyUI;

public class BlazyModalOptions
{
    public bool CloseOnBackdropClick { get; set; } = false;

    /// <summary>
    /// Whether pressing Escape closes the modal (with <c>Confirmed = false</c>). Default is <c>true</c>.
    /// </summary>
    public bool CloseOnEscape { get; set; } = true;
    public string? CssClass { get; set; }
}
