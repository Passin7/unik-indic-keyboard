using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace UnikIndicKeyboard;

public partial class MainWindow : Window
{
    private TransliterationEngine _engine;
    private string _currentInput = "";
    private bool _isShift = false;
    private bool _isNumberMode = false;
    private System.Windows.Threading.DispatcherTimer? _typingTimer;
    private const int WM_CLIPBOARDUPDATE = 0x031D;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_NOACTIVATE = 0x08000000;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    public MainWindow()
    {
        InitializeComponent();
        
        // Initialize with Marathi
        _engine = new TransliterationEngine(IndicLanguage.Marathi);
        
        // Setup typing timer for auto-commit
        _typingTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(1500)
        };
        _typingTimer.Tick += TypingTimer_Tick;
        
        // Register clipboard listener
        Loaded += MainWindow_Loaded;
        Closed += MainWindow_Closed;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var helper = new WindowInteropHelper(this);
        AddClipboardFormatListener(helper.Handle);

        // Do not take focus when keys are clicked, so text goes to the app being typed into.
        SetWindowLong(helper.Handle, GWL_EXSTYLE, GetWindowLong(helper.Handle, GWL_EXSTYLE) | WS_EX_NOACTIVATE);

        TrayIcon.Icon = System.Drawing.SystemIcons.Application;
        HwndSource.FromHwnd(helper.Handle)?.AddHook(WndProc);
        
        // Update preview
        UpdatePreview();
    }

    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        if (_typingTimer != null)
        {
            _typingTimer.Stop();
        }
        
        var helper = new WindowInteropHelper(this);
        RemoveClipboardFormatListener(helper.Handle);
        HwndSource.FromHwnd(helper.Handle)?.RemoveHook(WndProc);
        
        // Dispose tray icon
        TrayIcon.Dispose();
        
        Application.Current.Shutdown();
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE)
        {
            // Clipboard changed - could refresh suggestions
        }
        return IntPtr.Zero;
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Key_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Content is string content)
        {
            char key = _isShift ? char.ToUpper(content[0]) : char.ToLower(content[0]);
            ProcessKey(key.ToString());
        }
    }

    private void Space_Click(object sender, RoutedEventArgs e)
    {
        // Commit current word and add space
        if (!string.IsNullOrEmpty(_currentInput))
        {
            string transliterated = _engine.Transliterate(_currentInput);
            SendToClipboard(transliterated + " ");
            _currentInput = "";
            UpdatePreview();
            _typingTimer?.Stop();
        }
        else
        {
            SendToClipboard(" ");
        }
    }

    private void Backspace_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentInput))
        {
            _currentInput = _currentInput.Substring(0, _currentInput.Length - 1);
            UpdatePreview();
        }
        else
        {
            SendBackspace();
        }
    }

    private void Enter_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentInput))
        {
            string transliterated = _engine.Transliterate(_currentInput);
            SendToClipboard(transliterated);
            System.Threading.Thread.Sleep(80);
            SendKeys.Send("{ENTER}");
            _currentInput = "";
            UpdatePreview();
            _typingTimer?.Stop();
        }
        else
        {
            SendKeys.Send("{ENTER}");
        }
    }

    private void Shift_Click(object sender, RoutedEventArgs e)
    {
        _isShift = !_isShift;
    }

    private void ToggleNumbers_Click(object sender, RoutedEventArgs e)
    {
        _isNumberMode = !_isNumberMode;
        // For simplicity, we'll just handle numbers in ProcessKey
    }

    private void Language_Changed(object sender, RoutedEventArgs e)
    {
        // Checked fires while XAML is still loading, before all controls exist.
        if (!IsInitialized || _engine == null) return;

        if (sender == MarathiToggle && MarathiToggle.IsChecked == true)
        {
            HindiToggle.IsChecked = false;
            _engine = new TransliterationEngine(IndicLanguage.Marathi);
        }
        else if (sender == HindiToggle && HindiToggle.IsChecked == true)
        {
            MarathiToggle.IsChecked = false;
            _engine = new TransliterationEngine(IndicLanguage.Hindi);
        }
        
        UpdatePreview();
    }

    private void ProcessKey(string key)
    {
        // Handle number mode
        if (_isNumberMode && key.Length == 1 && char.IsDigit(key[0]))
        {
            key = key switch
            {
                "1" => "१",
                "2" => "२",
                "3" => "३",
                "4" => "४",
                "5" => "५",
                "6" => "६",
                "7" => "७",
                "8" => "८",
                "9" => "९",
                "0" => "०",
                _ => key
            };
            
            SendToClipboard(key);
            return;
        }
        
        // Reset shift after typing
        if (_isShift)
        {
            _isShift = false;
        }
        
        _currentInput += key;
        UpdatePreview();
        
        // Reset and start typing timer
        _typingTimer?.Stop();
        _typingTimer?.Start();
    }

    private void TypingTimer_Tick(object? sender, EventArgs e)
    {
        // Auto-commit after delay
        if (!string.IsNullOrEmpty(_currentInput))
        {
            string transliterated = _engine.Transliterate(_currentInput);
            SendToClipboard(transliterated + " ");
            _currentInput = "";
            UpdatePreview();
            _typingTimer?.Stop();
        }
    }

    private void UpdatePreview()
    {
        if (string.IsNullOrEmpty(_currentInput))
        {
            EnglishPreview.Text = "Type here...";
            DevanagariPreview.Text = "";
        }
        else
        {
            EnglishPreview.Text = _currentInput;
            DevanagariPreview.Text = _engine.GetPreview(_currentInput);
        }
    }

    private void SendToClipboard(string text)
    {
        try
        {
            // Save current clipboard content
            string? previousClipboard = null;
            if (Clipboard.ContainsText())
            {
                previousClipboard = Clipboard.GetText();
            }
            
            Clipboard.SetText(text);
            
            // Simulate Ctrl+V
            System.Threading.Thread.Sleep(50);
            SendKeys.Send("^v");
            
            // Optionally restore clipboard (commented out to let paste work)
            // if (previousClipboard != null)
            // {
            //     System.Threading.Thread.Sleep(100);
            //     Clipboard.SetText(previousClipboard);
            // }
        }
        catch (Exception ex)
        {
            // Silent fail
            System.Diagnostics.Debug.WriteLine($"Clipboard error: {ex.Message}");
        }
    }

    private void SendBackspace()
    {
        SendKeys.Send("{BACKSPACE}");
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        this.Hide();
    }

    private void Hide_Click(object sender, RoutedEventArgs e)
    {
        this.Hide();
    }

    private void TrayIcon_TrayMouseDoubleClick(object sender, RoutedEventArgs e)
    {
        ShowKeyboard_Click(sender, e);
    }

    private void ShowKeyboard_Click(object sender, RoutedEventArgs e)
    {
        this.Show();
        this.WindowState = WindowState.Normal;
        this.Activate();
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}

// Helper class for sending keyboard input
internal static class SendKeys
{
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    private const byte VK_CONTROL = 0x11;
    private const byte VK_V = 0x56;
    private const uint KEYEVENTF_KEYUP = 0x0002;

    public static void Send(string keys)
    {
        if (keys == "{BACKSPACE}") { Tap(0x08); return; }
        if (keys == "{ENTER}") { Tap(0x0D); return; }
        SendCtrlV(keys);
    }

    private static void Tap(byte vk)
    {
        keybd_event(vk, 0, 0, UIntPtr.Zero);
        keybd_event(vk, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }

    private static void SendCtrlV(string keys)
    {
        if (keys == "^v")
        {
            // Press Ctrl
            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            // Press V
            keybd_event(VK_V, 0, 0, UIntPtr.Zero);
            // Release V
            keybd_event(VK_V, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            // Release Ctrl
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
    }
}