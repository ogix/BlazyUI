namespace BlazyUI;

public class BlazyToastOptions
{
    public int Duration { get; set; } = 5000;
    public BlazyToastPosition Position { get; set; } = BlazyToastPosition.BottomEnd;
    public bool ShowCloseButton { get; set; } = true;

    /// <summary>
    /// Accessible name of the icon-only close button, read by screen readers.
    /// </summary>
    public string CloseButtonLabel { get; set; } = "Close";
    public BlazyAlertVariant Variant { get; set; } = BlazyAlertVariant.Default;
}
