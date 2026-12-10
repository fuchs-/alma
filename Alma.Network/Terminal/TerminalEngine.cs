using System.CommandLine.Parsing;
using Alma.Network.Core;

namespace Alma.Network.Terminal;

internal class TerminalEngine(NetworkEngine network)
    : ITerminalEngine
{
    private readonly NetworkEngine _network = network;
    private readonly List<TerminalLine> _lines = [ new() ];
    
    public IReadOnlyList<TerminalLine> Lines => _lines;
    public TerminalLine CurrentLine
    {
        get => _lines[^1];
        private set => _lines[^1] = value;
    }
    
    public event Action<TerminalContentChangedEventArgs>? ContentChanged;
        
    public void Write(string text)
    {
        CurrentLine = CurrentLine.Append(text);
        ContentChanged?.Invoke(
            new(
                TerminalChangeType.AppendedToLine
                ));
    }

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
        var args = CommandLineParser.SplitCommandLine(text);
        var response = _network.SubmitCommand(args.ToArray());
        WriteLine(
            new TerminalLine(
                response,
                TerminalLineFlavor.Info
                ));
    }
}
