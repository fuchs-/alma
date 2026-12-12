using System.CommandLine.Parsing;
using Alma.Engine.Core;

namespace Alma.Engine.Terminal;

internal class TerminalEngine
    : ITerminalEngine, ITerminalOut
{
    private readonly AlmaEngine _engine;
    private readonly List<TerminalLine> _lines;
    
    public IReadOnlyList<TerminalLine> Lines => _lines;
    public TerminalLine CurrentLine
    {
        get => _lines[^1];
        private set => _lines[^1] = value;
    }
    
    public event Action<TerminalContentChangedEventArgs>? ContentChanged;

    public TerminalEngine(AlmaEngine engine)
    {
        _engine = engine;
        _lines = [new()];
    }
    
    public void Write(string text)
    {
        CurrentLine = CurrentLine.Append(text);
        ContentChanged?.Invoke(
            new(
                TerminalChangeType.AppendedToLine
                ));
    }

    public void WriteLine() => WriteLine("");
    
    public void WriteLine(
        string text, 
        TerminalLineFlavor flavor = TerminalLineFlavor.Normal
        )
    {
        WriteLine(
            new TerminalLine(
                text,
                flavor
            ));
    }

    public void WriteLine(TerminalLine line)
    {
        _lines.Add(line);
        ContentChanged?.Invoke(
            new (
                TerminalChangeType.LineAdded
                ));
    }

    public void WriteCommandNotFound(string command)
    {
        WriteLine(
            "Unrecognized command: " + command, 
            TerminalLineFlavor.Error
            );
    }

    public void WriteAvailableSubcommands(string commandFullName, IEnumerable<string> subcommands)
    {
        var flavor = TerminalLineFlavor.Info;
        
        WriteLine($"Available subcommands for '{commandFullName}':", flavor);
        foreach (var command in subcommands)
        {
            WriteLine(command, flavor);
        }
    }
    
    public void Clear()
    {
        _lines.Clear();
        _lines.Add( new() );
        
        ContentChanged?.Invoke(
            new(
                TerminalChangeType.Cleared
                ));
    }

    public void Input(string text)
    {
        WriteLine("> " + text);
        var args = CommandLineParser.SplitCommandLine(text);
        _engine.SubmitCommand(args.ToArray(), this);
    }
}
