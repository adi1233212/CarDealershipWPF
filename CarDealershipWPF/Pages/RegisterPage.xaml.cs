using System.Windows;
using System.Windows.Controls;
using Model;

namespace CarDealershipWPF.Pages;

public partial class RegisterPage : Page
{
    public event Action<string>? Registered;

    public RegisterPage()
    {
        InitializeComponent();
        FullNameBox.TextChanged += InputDirection.UpdateTextDirection;
        EmailBox.TextChanged += InputDirection.UpdateTextDirection;
        foreach (var box in new[] { PasswordInput, ConfirmInput })
        {
            box.GotKeyboardFocus += InputDirection.UpdatePasswordDirection;
            box.PreviewKeyDown += InputDirection.UpdatePasswordDirection;
        }
        Unloaded += (_, _) =>
        {
            PasswordInput.Clear();
            ConfirmInput.Clear();
        };
    }

    private async void Register_Click(object sender, RoutedEventArgs e)
    {
        var request = new RegisterRequest
        {
            Name = FullNameBox.Text,
            Email = EmailBox.Text,
            Password = PasswordInput.Password,
            ConfirmPassword = ConfirmInput.Password
        };
        string? error = request.Validate();
        if (error != null)
        {
            Status.Text = error;
            return;
        }

        CreateAccountButton.IsEnabled = BackButton.IsEnabled = false;
        Status.Text = "נא להמתין…";
        try
        {
            AccountResult result = await App.Accounts.Register(request);
            if (!result.Success)
            {
                Status.Text = result.Message;
                return;
            }

            Registered?.Invoke(request.Email);
            BackButton_Click(sender, e);
        }
        finally
        {
            CreateAccountButton.IsEnabled = BackButton.IsEnabled = true;
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (NavigationService.CanGoBack) NavigationService.GoBack();
        else NavigationService.Navigate(new LoginPage());
    }
}

