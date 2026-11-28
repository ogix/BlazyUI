using System.Globalization;

namespace BlazyUI.Tests;

/// <summary>
/// bUnit context with BlazyUI services registered, as a consumer's Program.cs would via AddBlazyUI().
/// JS interop runs in loose mode so components that import JS modules (the modal provider) render without setup.
/// </summary>
public abstract class BlazyTestContext : BunitContext
{
    protected BlazyTestContext()
    {
        Services.AddBlazyUI();
        JSInterop.Mode = JSRuntimeMode.Loose;

        // Labels such as "3.5 of 5" are formatted with the current culture; pin it so results don't depend on the machine.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
    }
}
