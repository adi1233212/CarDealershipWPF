using System.Windows;
using System.Windows.Controls;
using Model;

namespace CarDealershipWPF.Pages;

public partial class RegisterPage : Page
{
    // שומרים את מסך ההתחברות שפתח את הדף כדי לעדכן אותו כשחוזרים.
    private LoginPage? loginPage;
    private bool isPageReady = false;

    public RegisterPage()
    {
        InitializeComponent();
        // כל השדות נוצרו ואפשר לבדוק את הסיסמה.
        isPageReady = true;
    }

    public RegisterPage(LoginPage loginPage) : this()
    {
        this.loginPage = loginPage;
    }

    private void FullNameBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        FullNameBox.FlowDirection = App.GetWritingDirection(FullNameBox.Text);
        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
        if (isPageReady)
        {
            PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
        }
    }

    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
        if (isPageReady)
        {
            PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
        }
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
        string error = request.Validate();
        if (error.Length > 0)
        {
            Status.Text = error;
        }
        else
        {
            await RegisterAccount(request);
        }
    }

    private async Task RegisterAccount(RegisterRequest request)
    {
        CreateAccountButton.IsEnabled = false;
        BackButton.IsEnabled = false;
        Status.Text = "נא להמתין…";
        try
        {
            AccountResult result = await App.Accounts.Register(request);
            if (!result.Success)
            {
                Status.Text = result.Message;
            }
            else if (NavigationService != null)
            {
                if (loginPage != null) loginPage.ShowRegisteredEmail(request.Email);
                ReturnToLogin();
            }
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
