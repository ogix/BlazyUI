using Microsoft.AspNetCore.Components.Web;

namespace BlazyUI.Tests;

public class BlazyButtonTests : BlazyTestContext
{
    [Fact]
    public void Default_RendersButtonWithBaseAndMediumSizeClasses()
    {
        var cut = Render<BlazyButton>(p => p.AddChildContent("Save"));

        var button = cut.Find("button");
        Assert.Equal("btn btn-md", button.GetAttribute("class"));
        Assert.Equal("Save", button.TextContent.Trim());
        Assert.False(button.HasAttribute("disabled"));
    }

    [Theory]
    [InlineData(BlazyButtonColor.Primary, BlazyButtonSize.Small, BlazyButtonVariant.Outline, "btn btn-primary btn-sm btn-outline")]
    [InlineData(BlazyButtonColor.Error, BlazyButtonSize.ExtraLarge, BlazyButtonVariant.Ghost, "btn btn-error btn-xl btn-ghost")]
    [InlineData(BlazyButtonColor.Default, BlazyButtonSize.ExtraSmall, BlazyButtonVariant.Soft, "btn btn-xs btn-soft")]
    public void ColorSizeAndVariant_MapToDaisyClasses(
        BlazyButtonColor color, BlazyButtonSize size, BlazyButtonVariant variant, string expected)
    {
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Color, color)
            .Add(b => b.Size, size)
            .Add(b => b.Variant, variant));

        Assert.Equal(expected, cut.Find("button").GetAttribute("class"));
    }

    [Fact]
    public void Class_IsMergedWithComponentClasses()
    {
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Color, BlazyButtonColor.Primary)
            .Add(b => b.Class, "mt-2 w-full"));

        var classes = cut.Find("button").ClassList;
        Assert.Contains("btn", classes);
        Assert.Contains("btn-primary", classes);
        Assert.Contains("mt-2", classes);
        Assert.Contains("w-full", classes);
    }

    [Fact]
    public void Class_ConflictingTailwindUtilities_LastOneWins()
    {
        // Two padding utilities in Class: TailwindMerge keeps only the later one.
        var cut = Render<BlazyButton>(p => p.Add(b => b.Class, "p-2 p-4"));

        var classes = cut.Find("button").ClassList;
        Assert.Contains("p-4", classes);
        Assert.DoesNotContain("p-2", classes);
    }

    [Fact]
    public void Href_RendersAnchorWithButtonRole()
    {
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Href, "/docs")
            .AddChildContent("Docs"));

        Assert.Empty(cut.FindAll("button"));
        var anchor = cut.Find("a");
        Assert.Equal("/docs", anchor.GetAttribute("href"));
        Assert.Equal("button", anchor.GetAttribute("role"));
        Assert.False(anchor.HasAttribute("rel"));
        Assert.False(anchor.HasAttribute("aria-disabled"));
    }

    [Fact]
    public void Href_WithBlankTarget_DefaultsRelToNoopener()
    {
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Href, "https://example.com")
            .Add(b => b.Target, "_blank"));

        Assert.Equal("noopener noreferrer", cut.Find("a").GetAttribute("rel"));
    }

    [Fact]
    public void Href_Disabled_DropsHrefAndBlocksClick()
    {
        var clicks = 0;
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Href, "/docs")
            .Add(b => b.Disabled, true)
            .Add(b => b.OnClick, (MouseEventArgs _) => clicks++));

        var anchor = cut.Find("a");
        Assert.False(anchor.HasAttribute("href"));
        Assert.Equal("true", anchor.GetAttribute("aria-disabled"));
        Assert.Equal("-1", anchor.GetAttribute("tabindex"));
        Assert.Contains("btn-disabled", anchor.ClassList);

        anchor.Click();
        Assert.Equal(0, clicks);
    }

    [Fact]
    public void Href_Enabled_InvokesOnClick()
    {
        var clicks = 0;
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Href, "/docs")
            .Add(b => b.OnClick, (MouseEventArgs _) => clicks++));

        cut.Find("a").Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Disabled_SetsDisabledAttribute()
    {
        var cut = Render<BlazyButton>(p => p.Add(b => b.Disabled, true));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
        Assert.Empty(cut.FindAll(".loading"));
    }

    [Fact]
    public void Loading_ShowsSpinnerAndDisablesButton()
    {
        var cut = Render<BlazyButton>(p => p
            .Add(b => b.Loading, true)
            .AddChildContent("Saving"));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        Assert.NotNull(button.QuerySelector("span.loading.loading-spinner"));
    }

    [Fact]
    public void Click_InvokesOnClick()
    {
        var clicks = 0;
        var cut = Render<BlazyButton>(p => p.Add(b => b.OnClick, (MouseEventArgs _) => clicks++));

        cut.Find("button").Click();
        Assert.Equal(1, clicks);
    }
}
