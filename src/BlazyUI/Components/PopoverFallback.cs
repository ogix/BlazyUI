using Microsoft.JSInterop;

namespace BlazyUI;

/// <summary>
/// Installs <c>blazyui-popover.js</c>, which hides, toggles and positions <c>[popover]</c> elements in
/// browsers without the HTML Popover API (Safari &lt; 17). It is a no-op where popovers are supported
/// and installs itself once per page, so every popover-based component can call it freely.
/// </summary>
internal static class PopoverFallback
{
    private const string ModulePath = "./_content/BlazyUI/blazyui-popover.js";

    public static async Task EnsureAsync(IJSRuntime js)
    {
        try
        {
            var module = await js.InvokeAsync<IJSObjectReference?>("import", ModulePath);
            if (module is null)
                return;

            await module.InvokeVoidAsync("ensure");
            await module.DisposeAsync();
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException
                                       or InvalidOperationException or TaskCanceledException)
        {
            // Best effort: without the fallback, modern browsers are unaffected and old ones
            // behave as before. Also covers prerendering, disconnected circuits and test hosts.
        }
    }
}
