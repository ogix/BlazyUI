namespace BlazyUI;

internal static class BlazyMegamenuIdGenerator
{
    public static string Next() => "blazy-mm-" + Guid.NewGuid().ToString("N")[..8];
}
