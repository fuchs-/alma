namespace Alma.Terminal;

public class TerminalEngine
{
    private readonly List<string> _lines = [ string.Empty ];
    public IReadOnlyList<string> Lines => _lines;
    
    public event Action? ContentChanged;
        
    public void Write(string text)
    {
        _lines[^1] += text;
        ContentChanged?.Invoke();
    }

    public void WriteLine(string text)
    {
        _lines.Add(text);
        ContentChanged?.Invoke();
    }
}
