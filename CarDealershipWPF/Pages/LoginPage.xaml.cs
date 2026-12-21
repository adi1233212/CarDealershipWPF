using System.Windows;
using System.Windows.Controls;
using Model;

namespace CarDealershipWPF.Pages;

public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
        EmailBox.TextChanged += InputDirection.UpdateTextDirection;
        PasswordInput.GotKeyboardFocus += InputDirection.UpdatePasswordDirection;
        PasswordInput.PreviewKeyDown += InputDirection.UpdatePasswordDirection;
        Unloaded += (_, _) => PasswordInput.Clear();
    }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        var request = new LoginRequest { Email = EmailBox.Text, Password = PasswordInput.Password };
        if (App.CurrentUser == null && request.Validate() is string error)
        {
            Status.Text = error;
            return;
        }

        LoginButton.IsEnabled = RegisterButton.IsEnabled = false;
        Status.Text = "נא להמתין…";
        try
        {
            AccountResult result = App.CurrentUser == null
                ? await App.Accounts.Login(request)
                : await App.Accounts.Logout();

            PasswordInput.Clear();
            Status.Text = result.Message;
            if (!result.Success) return;

            App.CurrentUser = result.User;
            bool connected = result.User != null;
            LoginButton.Content = connected ? "התנתקות" : "התחברות";
            RegisterButton.Visibility = connected ? Visibility.Collapsed : Visibility.Visible;
            EmailBox.IsEnabled = PasswordInput.IsEnabled = !connected;
            if (connected) Status.Text = "התחברת בהצלחה, " + result.User!.Name;
        }
        finally
        {
            LoginButton.IsEnabled = RegisterButton.IsEnabled = true;
        }
    }

    private void OpenRegistration(object sender, RoutedEventArgs e)
    {
        Status.Text = "";
        var page = new RegisterPage();
        page.Registered += ShowRegisteredEmail;
        NavigationService.Navigate(page);
    }

    private void ShowRegisteredEmail(string email)
    {
        EmailBox.Text = email;
        Status.Text = "החשבון נוצר בהצלחה. אפשר להתחבר כעת";
    }
}

