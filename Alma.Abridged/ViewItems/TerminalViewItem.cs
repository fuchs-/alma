using System.Windows.Media;
using Alma.Network.Terminal;

namespace Alma.Abridged.ViewItems;

internal class TerminalViewItem
{
    private readonly ITerminalEngine _engine;
    private readonly List<TerminalLineViewItem> _lines;

    private TerminalLineViewItem CurrentLine
    {
        get => _lines[^1];
        set => _lines[^1] = value;
    }

    public IReadOnlyList<TerminalLineViewItem> Lines => _lines;
    
    public event Action? ContentChanged;

    public TerminalViewItem(ITerminalEngine engine)
    {
        _engine = engine;
        _lines = [new()];
        
        _engine.ContentChanged += OnTerminalContentChanged;
    }

    private void OnTerminalContentChanged(TerminalContentChangedEventArgs e)
    {
        switch (e.Type)
        {
            case TerminalChangeType.AppendedToLine:
                CurrentLine = CreateViewItem(_engine.CurrentLine);
                break;
            case TerminalChangeType.LineAdded:
                _lines.Add(CreateViewItem(_engine.CurrentLine));
                break;
            case TerminalChangeType.Cleared:
                _lines.Clear();
                _lines.Add(new());
                break;
        }
        ContentChanged?.Invoke();
    }

    private TerminalLineViewItem CreateViewItem(TerminalLine line)
        => new(line.Text, GetBrush(line.Flavor));

    private Brush GetBrush(TerminalLineFlavor flavor)
        => flavor switch
        {
            TerminalLineFlavor.Error    => Brushes.Red,
            TerminalLineFlavor.Warning  => Brushes.Orange,
            TerminalLineFlavor.Success  => Brushes.LawnGreen,
            TerminalLineFlavor.Info     => Brushes.Blue,
            _ => Brushes.White
        };
}