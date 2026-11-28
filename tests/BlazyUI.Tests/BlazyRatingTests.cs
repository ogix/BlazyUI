namespace BlazyUI.Tests;

public class BlazyRatingTests : BlazyTestContext
{
    private IRenderedComponent<BlazyRating<TValue>> RenderRating<TValue>(
        TValue initial,
        Action<ComponentParameterCollectionBuilder<BlazyRating<TValue>>>? configure = null,
        Action<TValue>? onChanged = null)
        where TValue : struct, System.Numerics.INumber<TValue>
    {
        var value = initial;
        return Render<BlazyRating<TValue>>(p =>
        {
            // Bind sets Value, ValueChanged and ValueExpression, as @bind-Value does in markup.
            p.Bind(r => r.Value, value, v =>
            {
                value = v;
                onChanged?.Invoke(v);
            });
            configure?.Invoke(p);
        });
    }

    [Fact]
    public void AllRadios_ShareOneName()
    {
        var cut = RenderRating(0);

        var radios = cut.FindAll("input[type=radio]");
        Assert.Equal(5, radios.Count);
        var name = radios[0].GetAttribute("name");
        Assert.False(string.IsNullOrEmpty(name));
        Assert.All(radios, r => Assert.Equal(name, r.GetAttribute("name")));
    }

    [Fact]
    public void TwoInstances_GetDifferentNames()
    {
        var first = RenderRating(0);
        var second = RenderRating(0);

        Assert.NotEqual(
            first.Find("input[type=radio]").GetAttribute("name"),
            second.Find("input[type=radio]").GetAttribute("name"));
    }

    [Fact]
    public void ExplicitName_IsUsed()
    {
        var cut = RenderRating(0, p => p.Add(r => r.Name, "product-rating"));

        Assert.All(cut.FindAll("input[type=radio]"), r => Assert.Equal("product-rating", r.GetAttribute("name")));
    }

    [Fact]
    public void ChangingRadio_SetsBoundValue()
    {
        int? changed = null;
        var cut = RenderRating(0, onChanged: v => changed = v);

        cut.FindAll("input[type=radio]")[2].Change(true);

        Assert.Equal(3, changed);
        Assert.True(cut.FindAll("input[type=radio]")[2].HasAttribute("checked"));
    }

    [Fact]
    public void Half_WithDouble_UsesHalfStepsAndHalfMasks()
    {
        double? changed = null;
        var cut = RenderRating(0.0, p => p.Add(r => r.Half, true), v => changed = v);

        Assert.Contains("rating-half", cut.Find("div.rating").ClassList);

        var radios = cut.FindAll("input[type=radio]");
        Assert.Equal(10, radios.Count);
        for (var i = 0; i < radios.Count; i++)
        {
            // Radio i selects (i + 1) / 2; odd positions (1-based) are the left half of a star.
            Assert.Contains(i % 2 == 0 ? "mask-half-1" : "mask-half-2", radios[i].ClassList);
        }

        radios[6].Change(true);
        Assert.Equal(3.5, changed);
    }

    [Fact]
    public void Half_WithInt_Throws()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => RenderRating(0, p => p.Add(r => r.Half, true)));

        // InputBase also throws InvalidOperationException (missing ValueExpression), so check it is the Half check.
        Assert.Contains("Half", ex.Message);
        Assert.Contains("Int32", ex.Message);
    }

    [Fact]
    public void AllowClear_RendersClearRadio_ThatResetsToZero()
    {
        int? changed = null;
        var cut = RenderRating(3, p => p.Add(r => r.AllowClear, true), v => changed = v);

        var radios = cut.FindAll("input[type=radio]");
        Assert.Equal(6, radios.Count);
        var clear = radios[0];
        Assert.Contains("rating-hidden", clear.ClassList);
        Assert.Equal("Clear rating", clear.GetAttribute("aria-label"));
        Assert.True(radios[3].HasAttribute("checked"));

        clear.Change(true);
        Assert.Equal(0, changed);
    }

    [Fact]
    public void AriaLabels_DescribeEachValue()
    {
        var cut = RenderRating(0, p => p.Add(r => r.Max, 3));

        Assert.Equal(
            new[] { "1 of 3", "2 of 3", "3 of 3" },
            cut.FindAll("input[type=radio]").Select(r => r.GetAttribute("aria-label")));
    }

    [Fact]
    public void AriaLabels_WithHalf_UseHalfValues()
    {
        var cut = RenderRating(0.0, p => p.Add(r => r.Half, true).Add(r => r.Max, 2));

        Assert.Equal(
            new[] { "0.5 of 2", "1 of 2", "1.5 of 2", "2 of 2" },
            cut.FindAll("input[type=radio]").Select(r => r.GetAttribute("aria-label")));
    }

    [Fact]
    public void ItemLabel_OverridesDefaultLabels()
    {
        var cut = RenderRating(0, p => p
            .Add(r => r.Max, 2)
            .Add(r => r.ItemLabel, (Func<int, string>)(v => $"{v} stars")));

        Assert.Equal(
            new[] { "1 stars", "2 stars" },
            cut.FindAll("input[type=radio]").Select(r => r.GetAttribute("aria-label")));
    }
}
