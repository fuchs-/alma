using System.Windows.Controls;
using System.Windows.Input;
using Alma.Terminal;

namespace Alma.Abridged;

public partial class MainWindow
{
    private readonly TerminalEngine _terminalEngine = new();
    public MainWindow()
    {
        InitializeComponent();
        
        TerminalOutput.ItemsSource = _terminalEngine.Lines;
        _terminalEngine.ContentChanged += OnTerminalContentChanged;
    }

    private void OnTerminalContentChanged()
    {
        TerminalOutput.Items.Refresh();
    }

    private void TerminalInput_OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;
        
        e.Handled = true;
        
        var text = TerminalInput.Text;
        TerminalInput.Clear();
        
        _terminalEngine.WriteLine(text);
    }

    private void ScrollViewer_OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.ExtentHeightChange > 0)
        {
            ((ScrollViewer)sender).ScrollToEnd();
        }
    }
}