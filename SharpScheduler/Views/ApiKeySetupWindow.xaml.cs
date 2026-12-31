using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;// Assuming this namespace contains the ApiKeyManager class
using SharpScheduler.Services;

namespace SharpScheduler.Views
{
    /// <summary>
    /// Interaction logic for ApiKeySetupWindow.xaml
    /// Provides a secure interface for users to enter and store their Google Gemini API key.
    /// Educational focus: Security best practices, user input validation, and encrypted storage.
    /// </summary>
    public partial class ApiKeySetupWindow : Window
    {
        /// <summary>
        /// Gets a value indicating whether the API key was successfully saved.
        /// </summary>
        public bool ApiKeySaved { get; private set; } = false;

        /// <summary>
        /// Initializes a new instance of the ApiKeySetupWindow.
        /// </summary>
        public ApiKeySetupWindow()
        {
            InitializeComponent();

            // Focus on the password box when window opens
            Loaded += (s, e) => ApiKeyPasswordBox.Focus();
        }

        /// <summary>
        /// Handles the password changed event to validate API key format in real-time.
        /// Demonstrates input validation and user feedback patterns.
        /// </summary>
        private void ApiKeyPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            string apiKey = ApiKeyPasswordBox.Password;

            // Clear previous status message
            StatusTextBlock.Visibility = Visibility.Collapsed;

            // Enable save button only if API key format is valid
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                SaveButton.IsEnabled = false;
            }
            else if (ApiKeyManager.IsValidApiKeyFormat(apiKey))
            {
                SaveButton.IsEnabled = true;
                StatusTextBlock.Text = "API key format looks correct ✓";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                StatusTextBlock.Visibility = Visibility.Visible;
            }
            else
            {
                SaveButton.IsEnabled = false;
                StatusTextBlock.Text = "Invalid API key format. Google API keys start with 'AIza' and are 39 characters long.";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                StatusTextBlock.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Handles the Save button click to securely store the API key.
        /// Demonstrates secure storage patterns and error handling.
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string apiKey = ApiKeyPasswordBox.Password.Trim();

                // Validate API key format
                if (!ApiKeyManager.IsValidApiKeyFormat(apiKey))
                {
                    ShowError("Please enter a valid Google Gemini API key.");
                    return;
                }

                // Save the API key securely
                ApiKeyManager.SetApiKey(apiKey);

                // Clear the password box for security
                ApiKeyPasswordBox.Clear();

                // Set success flag and close window
                ApiKeySaved = true;

                MessageBox.Show(
                    "API key has been saved securely!\n\nYou can now use AI-powered learning suggestions.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Failed to save API key: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the Cancel button click to close the window without saving.
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Clear the password box for security
            ApiKeyPasswordBox.Clear();

            DialogResult = false;
            Close();
        }

        /// <summary>
        /// Handles hyperlink navigation to open URLs in the default browser.
        /// Demonstrates safe external link handling.
        /// </summary>
        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            try
            {
                // Open the URL in the default browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = e.Uri.AbsoluteUri,
                    UseShellExecute = true
                });
                e.Handled = true;
            }
            catch (Exception ex)
            {
                ShowError($"Failed to open link: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays an error message to the user.
        /// </summary>
        /// <param name="message">The error message to display</param>
        private void ShowError(string message)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
            StatusTextBlock.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Overrides the window closing event to clear sensitive data.
        /// Demonstrates security best practices for handling sensitive information.
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            // Clear the password box when window closes for security
            ApiKeyPasswordBox?.Clear();
            base.OnClosed(e);
        }
    }
}
