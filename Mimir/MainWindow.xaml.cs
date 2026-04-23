using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Mimir.Models;
using Mimir.Services;
using Newtonsoft.Json;

namespace Mimir
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GroqService _groqService = null!;
        private PythonRunner _pythonRunner = null!;
        private SafetyScanner _safetyScanner = null!;
        private List<ChatMessageViewModel> _chatMessages = new();
        private bool _isProcessing = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            SetupEventHandlers();
        }

        private void InitializeServices()
        {
            try
            {
                // Load API key from appsettings.json
                string appSettingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (!System.IO.File.Exists(appSettingsPath))
                {
                    MessageBox.Show("appsettings.json not found. Please ensure the configuration file exists.", 
                        "Configuration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                string json = System.IO.File.ReadAllText(appSettingsPath);
                dynamic config = JsonConvert.DeserializeObject(json)!;
                string apiKey = config["GroqApiKey"];

                if (string.IsNullOrEmpty(apiKey) || apiKey == "PASTE_YOUR_GROQ_KEY_HERE")
                {
                    MessageBox.Show("Please set your Groq API key in appsettings.json before using the application.", 
                        "API Key Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                    Close();
                    return;
                }

                _groqService = new GroqService(apiKey);
                _pythonRunner = new PythonRunner();
                _safetyScanner = new SafetyScanner();

                StatusBar.Text = "Ready";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize services: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void SetupEventHandlers()
        {
            SendButton.Click += SendButton_Click;
            InputTextBox.KeyDown += InputTextBox_KeyDown;
        }

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return && !Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl))
            {
                SendButton_Click(null, null);
                e.Handled = true;
            }
        }

        private void SendButton_Click(object? sender, RoutedEventArgs? e)
        {
            if (_isProcessing)
            {
                MessageBox.Show("Already processing a request. Please wait.", "Processing", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string userMessage = InputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
                return;

            InputTextBox.Clear();
            SendButton.IsEnabled = false;
            _ = ProcessUserMessage(userMessage);
        }

        private async Task ProcessUserMessage(string userMessage)
        {
            _isProcessing = true;

            try
            {
                // Show user message in chat
                AddChatMessage(userMessage, true);

                // Show thinking status
                UpdateStatus("Thinking...");

                // Get Python code from Groq
                string pythonCode = await _groqService.GetPythonCode(userMessage);

                if (pythonCode.StartsWith("API Error") || pythonCode.StartsWith("Error calling") || 
                    pythonCode.StartsWith("Network Error") || pythonCode.StartsWith("Timeout Error"))
                {
                    AddChatMessage($"Error: {pythonCode}", false);
                    UpdateStatus("Error occurred");
                    return;
                }

                // Scan code for safety
                var (isDangerous, reason) = _safetyScanner.Scan(pythonCode);

                if (isDangerous)
                {
                    // Ask user permission
                    MessageBoxResult result = MessageBox.Show(
                        $"Warning: {reason}\n\nDo you want to proceed?",
                        "Safety Warning",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result != MessageBoxResult.Yes)
                    {
                        AddChatMessage("Code execution cancelled by user.", false);
                        UpdateStatus("Cancelled");
                        return;
                    }
                }

                // Run the code with retry logic
                string lastError = string.Empty;
                bool success = false;
                int attempts = 0;
                const int maxAttempts = 3;

                while (attempts < maxAttempts && !success)
                {
                    attempts++;

                    UpdateStatus("Running code...");
                    var (output, error, runSuccess) = await _pythonRunner.RunScript(pythonCode);

                    if (runSuccess)
                    {
                        success = true;
                        AddChatMessage(output, false);
                        UpdateStatus("Done ✅");
                    }
                    else
                    {
                        lastError = string.IsNullOrEmpty(error) ? output : error;

                        if (attempts < maxAttempts)
                        {
                            UpdateStatus("AI is fixing the error...");
                            pythonCode = await _groqService.FixPythonCode(pythonCode, lastError);

                            if (pythonCode.StartsWith("API Error") || pythonCode.StartsWith("Error calling") ||
                                pythonCode.StartsWith("Network Error") || pythonCode.StartsWith("Timeout Error"))
                            {
                                AddChatMessage($"Error: Failed to get fixed code. {pythonCode}", false);
                                UpdateStatus("Error occurred");
                                break;
                            }
                        }
                    }
                }

                if (!success)
                {
                    AddChatMessage($"❌ Could not complete task after {maxAttempts} attempts. Last error: {lastError}", false);
                    UpdateStatus("Failed after 3 attempts ❌");
                }
            }
            catch (Exception ex)
            {
                AddChatMessage($"Unexpected error: {ex.Message}", false);
                UpdateStatus("Error");
            }
            finally
            {
                _isProcessing = false;
                SendButton.IsEnabled = true;
            }
        }

        private void AddChatMessage(string message, bool isUser)
        {
            var vmMessage = new ChatMessageViewModel
            {
                Message = message,
                IsUser = isUser,
                Timestamp = DateTime.Now,
                HorizontalAlignmentValue = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                BackgroundColor = isUser ? "#0078d4" : "#2d2d2d",
                MarginValue = isUser ? new Thickness(200, 0, 0, 0) : new Thickness(0, 0, 200, 0),
                TimeStampText = DateTime.Now.ToString("HH:mm")
            };

            _chatMessages.Add(vmMessage);
            ChatItemsControl.ItemsSource = null;
            ChatItemsControl.ItemsSource = _chatMessages;

            // Auto-scroll to bottom
            if (ChatItemsControl.Parent is ScrollViewer sv)
            {
                sv.ScrollToEnd();
            }
        }

        private void UpdateStatus(string status)
        {
            Dispatcher.Invoke(() =>
            {
                StatusBar.Text = status;
            });
        }
    }

    public class ChatMessageViewModel
    {
        public string Message { get; set; } = string.Empty;
        public bool IsUser { get; set; }
        public DateTime Timestamp { get; set; }
        public HorizontalAlignment HorizontalAlignmentValue { get; set; } = HorizontalAlignment.Left;
        public string BackgroundColor { get; set; } = "#2d2d2d";
        public Thickness MarginValue { get; set; }
        public string TimeStampText { get; set; } = string.Empty;
    }
}