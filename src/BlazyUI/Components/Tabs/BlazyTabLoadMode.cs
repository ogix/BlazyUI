namespace BlazyUI;

/// <summary>
/// Controls how tab content is rendered.
/// </summary>
public enum BlazyTabLoadMode
{
    /// <summary>
    /// All tab content is rendered upfront (default). Tab visibility is controlled by CSS.
    /// </summary>
    Eager,

    /// <summary>
    /// Only the active tab's content is rendered. Switching away destroys the content.
    /// Works with an ActiveTab binding or with DefaultActive on the initial tab.
    /// </summary>
    Lazy,

    /// <summary>
    /// Tab content is rendered on first activation and kept in the DOM.
    /// Works with an ActiveTab binding or with DefaultActive on the initial tab.
    /// </summary>
    LazyOnce
}
