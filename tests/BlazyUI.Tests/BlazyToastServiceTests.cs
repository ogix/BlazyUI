using Microsoft.Extensions.DependencyInjection;

namespace BlazyUI.Tests;

public class BlazyToastServiceTests : BlazyTestContext
{
    private IBlazyToastService Toasts => Services.GetRequiredService<IBlazyToastService>();

    [Fact]
    public async Task Show_RendersToastWithMessageAndColor()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() => Toasts.Success("Saved"));

        var alert = cut.WaitForElement(".toast [role=alert]");
        Assert.Contains("Saved", alert.TextContent);
        Assert.Contains("alert-success", alert.ClassList);
    }

    [Fact]
    public async Task CloseButton_HasAccessibleLabel_AndRemovesToast()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() =>
        {
            Toasts.Info("First");
            Toasts.Info("Second");
        });
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".toast [role=alert]").Count));

        var close = cut.FindAll("button[aria-label=Close]");
        Assert.Equal(2, close.Count);
        Assert.All(close, b => Assert.Equal("button", b.GetAttribute("type")));

        close[0].Click();

        var remaining = Assert.Single(cut.FindAll(".toast [role=alert]"));
        Assert.Contains("Second", remaining.TextContent);
    }

    [Fact]
    public async Task CloseButtonLabel_CanBeLocalized()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() => Toasts.Warning("Achtung", o => o.CloseButtonLabel = "Schließen"));

        cut.WaitForElement("button[aria-label='Schließen']");
    }

    [Fact]
    public async Task ShowCloseButtonFalse_RendersNoButton()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() => Toasts.Error("Oops", o => o.ShowCloseButton = false));

        cut.WaitForElement(".toast [role=alert]");
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public async Task Clear_RemovesAllToasts()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() =>
        {
            Toasts.Info("One");
            Toasts.Success("Two", o => o.Position = BlazyToastPosition.TopStart);
            Toasts.Error("Three");
        });
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".toast [role=alert]").Count));
        // Different positions get their own container.
        Assert.Equal(2, cut.FindAll(".toast").Count);

        await cut.InvokeAsync(() => Toasts.Clear());

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")));
    }

    [Fact]
    public async Task Duration_AutoDismissesToast()
    {
        var cut = Render<BlazyToastProvider>();

        await cut.InvokeAsync(() => Toasts.Info("Brief", o => o.Duration = 50));
        cut.WaitForElement(".toast [role=alert]");

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")), TimeSpan.FromSeconds(5));
    }
}
