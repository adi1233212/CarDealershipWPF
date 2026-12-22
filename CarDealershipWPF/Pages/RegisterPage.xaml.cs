using System.Windows;
using System.Windows.Controls;
using Model;

namespace CarDealershipWPF.Pages;

public partial class RegisterPage : Page
{
    // שומרים את מסך ההתחברות שפתח את הדף כדי לעדכן אותו כשחוזרים.
    private LoginPage? loginPage;

    public RegisterPage()
    {
        InitializeComponent();
    }

    public RegisterPage(LoginPage loginPage) : this()
    {
        this.loginPage = loginPage;
    }

    private void FullNameBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        FullNameBox.FlowDirection = App.GetWritingDirection(FullNameBox.Text);
        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
        if (IsInitialized) PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
    }

    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
        if (IsInitialized) PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
    }

    private async void CreateAccountButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterRequest request = new RegisterRequest
        {
            Name = FullNameBox.Text,
            Email = EmailBox.Text,
            Password = PasswordForm.First.Password,
            ConfirmPassword = PasswordForm.Second.Password
        };
        string? error = request.Validate();
        if (error != null)
        {
            Status.Text = error;
            return;
        }

        CreateAccountButton.IsEnabled = false;
        BackButton.IsEnabled = false;
        Status.Text = "נא להמתין…";
        try
        {
            AccountResult result = await App.Accounts.Register(request);
            if (!result.Success)
            {
                Status.Text = result.Message;
                return;
            }

            if (NavigationService == null) return;
            if (loginPage != null) loginPage.ShowRegisteredEmail(request.Email);
            ReturnToLogin();
        }
        finally
        {
            CreateAccountButton.IsEnabled = true;
            BackButton.IsEnabled = true;
        }
    }

    private void PasswordForm_PasswordChanged(object sender, RoutedEventArgs e)
    {
        Status.Text = "";
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        ReturnToLogin();
    }

    private void ReturnToLogin()
    {
        if (NavigationService.CanGoBack) NavigationService.GoBack();
        else NavigationService.Navigate(new LoginPage());
    }
}
