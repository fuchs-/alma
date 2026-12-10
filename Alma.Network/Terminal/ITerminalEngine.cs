namespace Alma.Network.Terminal;

public interface ITerminalEngine
{
    public TerminalLine CurrentLine { get; }
    
    public event Action<TerminalContentChangedEventArgs>? ContentChanged;

    public void Input(string text);
}