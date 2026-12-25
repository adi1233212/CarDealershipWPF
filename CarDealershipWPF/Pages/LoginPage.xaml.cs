using System.Windows;
using System.Windows.Controls;
using Model;

namespace CarDealershipWPF.Pages;

public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
    }

    private void ForgotLink_Click(object sender, RoutedEventArgs e)
    {
        ResetPage page = new ResetPage(this);
        page.EmailBox.Text = EmailBox.Text;
        NavigationService.Navigate(page);
    }

    public void ShowPasswordChanged(string email)
    {
        EmailBox.Text = email;
        Status.Text = "הסיסמה שונתה בהצלחה. אפשר להתחבר";
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        LoginRequest request = new LoginRequest { Email = EmailBox.Text, Password = PasswordInput.Password };
        string error = "";
        // בודקים את הפרטים רק בכניסה. ביציאה אין צורך בסיסמה.
        if (App.CurrentUser == null)
        {
            error = request.Validate();
        }

        if (error.Length > 0)
        {
            Status.Text = error;
        }
        else
        {
            await LoginOrLogout(request);
        }
    }

    private async Task LoginOrLogout(LoginRequest request)
    {
        LoginButton.IsEnabled = false;
        RegisterButton.IsEnabled = false;
        ForgotLink.IsEnabled = false;
        Status.Text = "נא להמתין…";
        try
        {
            AccountResult result;
            if (App.CurrentUser == null) result = await App.Accounts.Login(request);
            else result = await App.Accounts.Logout();

            PasswordInput.Clear();
            Status.Text = result.Message;
            if (result.Success)
            {
                App.CurrentUser = result.User;
                bool connected = result.User != null;
                if (connected)
                {
                    LoginButton.Content = "התנתקות";
                    RegisterButton.Visibility = Visibility.Collapsed;
                    ForgotLink.Visibility = RegisterButton.Visibility;
                }
                else
                {
                    LoginButton.Content = "התחברות";
                    RegisterButton.Visibility = Visibility.Visible;
                    ForgotLink.Visibility = RegisterButton.Visibility;
                }
                EmailBox.IsEnabled = !connected;
                PasswordInput.IsEnabled = !connected;
                if (result.User != null) Status.Text = "התחברת בהצלחה, " + result.User.Name;
            }
        }
        finally
        {
            LoginButton.IsEnabled = true;
            RegisterButton.IsEnabled = true;
            ForgotLink.IsEnabled = true;
        }
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        Status.Text = "";
        RegisterPage page = new RegisterPage(this);
        NavigationService.Navigate(page);
    }

    public void ShowRegisteredEmail(string email)
    {
        EmailBox.Text = email;
        Status.Text = "אם הכתובת חדשה, החשבון נוצר. אפשר להתחבר";
    }
}
