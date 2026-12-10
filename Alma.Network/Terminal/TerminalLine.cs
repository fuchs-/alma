namespace Alma.Network.Terminal;

public readonly record struct TerminalLine(
    string Text = "",
    TerminalLineFlavor Flavor = TerminalLineFlavor.Normal
)
{
    public TerminalLine Append(string text)
    {
        return new TerminalLine(Text + text, Flavor);
    }
    
    public static TerminalLine Error(string text) 
        => new TerminalLine(text, TerminalLineFlavor.Error);
    public static TerminalLine Warning(string text)
        => new TerminalLine(text, TerminalLineFlavor.Warning);
    public static TerminalLine Success(string text)
        => new TerminalLine(text, TerminalLineFlavor.Success);
    public static TerminalLine Info(string text)
        => new TerminalLine(text, TerminalLineFlavor.Info);
}

public enum TerminalLineFlavor
{
    Normal,
    Error,
    Warning,
    Success,
    Info,
}
