using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;
using Alma.Abridged.ViewItems;
using Alma.Network.Core;
using Alma.Network.Terminal;

namespace Alma.Abridged;

public partial class MainWindow
{
    private readonly NetworkEngine _networkEngine;
    private readonly ITerminalEngine _terminalEngine;
    private readonly TerminalViewItem _terminalViewItem;
    
    public MainWindow()
    {
        InitializeComponent();

        _networkEngine = new("./alma.db");
        _terminalEngine = _networkEngine.OpenTerminal();
        
        _terminalViewItem = new(_terminalEngine);
        
        TerminalOutput.ItemsSource = _terminalViewItem.Lines;
        _terminalViewItem.ContentChanged += OnTerminalContentChanged;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        _networkEngine.Dispose();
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
        
        _terminalEngine.Input(text);
    }

    private void ScrollViewer_OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.ExtentHeightChange > 0)
        {
            ((ScrollViewer)sender).ScrollToEnd();
        }
    }
}