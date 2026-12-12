namespace Alma.Engine.Terminal;

internal interface ITerminalOut
{
    void Write(string text);
    void WriteLine();
    void WriteLine(
        string text, 
        TerminalLineFlavor flavor = TerminalLineFlavor.Normal
        );
    void WriteLine(TerminalLine line);
    void WriteCommandNotFound(string command);
    void WriteAvailableSubcommands(
        string commandFullName, 
        IEnumerable<string> subcommands
        );
    void Clear();
}
