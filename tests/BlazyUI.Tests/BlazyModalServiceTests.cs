using Microsoft.Extensions.DependencyInjection;

namespace BlazyUI.Tests;

public class BlazyModalServiceTests : BlazyTestContext
{
    // Closing waits for the 300 ms CSS animation before the task completes.
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private IBlazyModalService Modals => Services.GetRequiredService<IBlazyModalService>();

    [Theory]
    [InlineData("Delete", true)]
    [InlineData("Keep", false)]
    public async Task Confirm_ResolvesFromClickedButton(string buttonText, bool expected)
    {
        var cut = Render<BlazyModalProvider>();

        // Start the dialog on the renderer's dispatcher but don't await it: it completes only when a button is clicked.
        Task<bool> result = null!;
        await cut.InvokeAsync(() => { result = Modals.Confirm("Delete item?", "This cannot be undone.", "Delete", "Keep"); });
        cut.WaitForElement("dialog");

        var button = cut.FindAll("dialog .modal-action button").Single(b => b.TextContent.Trim() == buttonText);
        button.Click();

        Assert.Equal(expected, await result.WaitAsync(Timeout, Xunit.TestContext.Current.CancellationToken));
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll("dialog")), Timeout);
    }

    [Fact]
    public async Task Confirm_BackdropIsNotClickable()
    {
        var cut = Render<BlazyModalProvider>();

        await cut.InvokeAsync(() => { _ = Modals.Confirm("Sure?", "Really?"); });
        cut.WaitForElement("dialog");

        // Confirm sets CloseOnBackdropClick = false, so the backdrop has no handler.
        Assert.Throws<MissingEventHandlerException>(() => cut.Find("dialog .modal-backdrop").Click());
    }

    [Fact]
    public async Task Info_ClosesOnOk()
    {
        var cut = Render<BlazyModalProvider>();

        Task task = null!;
        await cut.InvokeAsync(() => { task = Modals.Info("Saved", "All changes were saved."); });
        cut.WaitForElement("dialog");

        cut.Find("dialog .modal-action button").Click();

        await task.WaitAsync(Timeout, Xunit.TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(BlazyModalType.Info)]
    [InlineData(BlazyModalType.Warning)]
    [InlineData(BlazyModalType.Error)]
    [InlineData(BlazyModalType.Confirm)]
    public async Task SimpleDialogs_AreLabelledByTitleAndDescribedByMessage(BlazyModalType type)
    {
        var cut = Render<BlazyModalProvider>();

        await cut.InvokeAsync(() =>
        {
            _ = type switch
            {
                BlazyModalType.Info => Modals.Info("The title", "The message"),
                BlazyModalType.Warning => Modals.Warning("The title", "The message"),
                BlazyModalType.Error => Modals.Error("The title", "The message"),
                _ => Modals.Confirm("The title", "The message"),
            };
        });

        var dialog = cut.WaitForElement("dialog");

        var labelledBy = dialog.GetAttribute("aria-labelledby");
        Assert.False(string.IsNullOrEmpty(labelledBy));
        Assert.Equal("The title", cut.Find($"#{labelledBy}").TextContent.Trim());

        var describedBy = dialog.GetAttribute("aria-describedby");
        Assert.False(string.IsNullOrEmpty(describedBy));
        Assert.Equal("The message", cut.Find($"#{describedBy}").TextContent.Trim());
    }

    [Fact]
    public async Task OpeningDialog_ImportsModalModuleAndCallsShow()
    {
        var module = JSInterop.SetupModule("./_content/BlazyUI/blazyui-modal.js");
        var cut = Render<BlazyModalProvider>();

        await cut.InvokeAsync(() => { _ = Modals.Info("Title", "Message"); });
        cut.WaitForElement("dialog");

        cut.WaitForAssertion(() => Assert.Single(module.Invocations, i => i.Identifier == "show"), Timeout);
    }

    [Fact]
    public async Task MultipleDialogs_StackInOrder()
    {
        var cut = Render<BlazyModalProvider>();

        await cut.InvokeAsync(() =>
        {
            _ = Modals.Info("First", "1");
            _ = Modals.Info("Second", "2");
        });

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("dialog").Count), Timeout);
        Assert.Equal(
            new[] { "First", "Second" },
            cut.FindAll("dialog h3").Select(h => h.TextContent.Trim()));
    }
}
