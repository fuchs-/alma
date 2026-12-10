namespace Alma.Network.Terminal;

public class TerminalContentChangedEventArgs(TerminalChangeType type)
    : EventArgs
{
    public TerminalChangeType Type { get; } = type;
}

public enum TerminalChangeType
{
    LineAdded,
    AppendedToLine,
    Cleared,
}