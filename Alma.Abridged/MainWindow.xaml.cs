using System.Windows.Controls;
using System.Windows.Input;
using Alma.Abridged.ViewItems;
using Alma.Terminal;

namespace Alma.Abridged;

public partial class MainWindow
{
    private readonly TerminalEngine _terminalEngine;
    private readonly TerminalViewItem _terminalViewItem;
    
    public MainWindow()
    {
        InitializeComponent();

        _terminalEngine = new();
        _terminalViewItem = new(_terminalEngine);
        
        TerminalOutput.ItemsSource = _terminalViewItem.Lines;
        _terminalViewItem.ContentChanged += OnTerminalContentChanged;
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
        
        _terminalEngine.Read(text);
    }

    private void ScrollViewer_OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.ExtentHeightChange > 0)
        {
            ((ScrollViewer)sender).ScrollToEnd();
        }
    }
}