using Model;
using System.Windows;
using System.Windows.Controls;

namespace CarDealershipWPF.Pages;

public partial class ResetPage : Page
{
    // שומרים את מסך ההתחברות שפתח את הדף כדי לעדכן אותו כשחוזרים.
    private LoginPage? loginPage;
    private string token = "";
    private string verifiedName = "";

    public ResetPage()
    {
        InitializeComponent();
    }

    public ResetPage(LoginPage loginPage) : this()
    {
        this.loginPage = loginPage;
    }

    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
    }

    private async void NextButton_Click(object sender, RoutedEventArgs e)
    {
        IsEnabled = false;
        try
        {
            if (PasswordForm.Visibility == Visibility.Visible) await ChangePassword();
            else if (CodePanel.Visibility == Visibility.Visible) await VerifyCode();
            else await SendCode();
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private async Task SendCode(bool resend = false)
    {
        EmailRequest request = new EmailRequest { Email = EmailBox.Text };
        string error = request.Validate();
        if (error.Length > 0)
        {
            Status.Text = error;
        }
        else
        {
            Status.Text = "בודקים את הבקשה…";
            AccountResult result = await App.Accounts.Forgot(request);
            Status.Text = result.Message;
            if (result.Success)
            {
                if (resend) Status.Text = "אפשר לקבל קוד חדש פעם בדקה. בדקו גם בתיקיית הספאם";
                EmailBox.Text = request.Email;
                EmailBox.IsReadOnly = true;
                CodeBox.Clear();
                CodePanel.Visibility = Visibility.Visible;
                ResendButton.Visibility = Visibility.Visible;
                NextButton.Content = "אימות קוד";
            }
        }
    }

    private async void ResendButton_Click(object sender, RoutedEventArgs e)
    {
        IsEnabled = false;
        try
        {
            await SendCode(true);
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private async Task VerifyCode()
    {
        VerifyRequest request = new VerifyRequest { Email = EmailBox.Text, Code = CodeBox.Text };
        if (request.Code.Length != 8)
        {
            Status.Text = "יש להזין קוד בן 8 ספרות";
        }
        else
        {
            AccountResult result = await App.Accounts.VerifyCode(request);
            CodeBox.Clear();
            Status.Text = result.Message;
            if (result.Success && !string.IsNullOrEmpty(result.ResetToken))
            {
                // האישור נשמר בדף בלבד ולא נכתב לקובץ.
                token = result.ResetToken;
                verifiedName = "";
                if (result.VerifiedName != null) verifiedName = result.VerifiedName;
                CodePanel.Visibility = Visibility.Collapsed;
                ResendButton.Visibility = Visibility.Collapsed;
                PasswordForm.CheckPassword(verifiedName, EmailBox.Text);
                PasswordForm.Visibility = Visibility.Visible;
                NextButton.Content = "שמירת סיסמה חדשה";
            }
        }
    }

    private async Task ChangePassword()
    {
        PasswordCheck check = new PasswordCheck(PasswordForm.First.Password, PasswordForm.Second.Password,
            verifiedName, EmailBox.Text);
        if (check.Error.Length > 0)
        {
            Status.Text = check.Error;
        }
        else
        {
            ResetRequest request = new ResetRequest
            {
                Email = EmailBox.Text,
                Password = PasswordForm.First.Password,
                ConfirmPassword = PasswordForm.Second.Password,
                Token = token
            };
            AccountResult result = await App.Accounts.ResetPassword(request);
            Status.Text = result.Message;
            if (result.Success && NavigationService != null)
            {
                if (loginPage != null) loginPage.ShowPasswordChanged(EmailBox.Text);
                ReturnToLogin();
            }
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

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        token = "";
        verifiedName = "";
        CodeBox.Clear();
        EmailBox.IsReadOnly = false;
        CodePanel.Visibility = Visibility.Collapsed;
        ResendButton.Visibility = Visibility.Collapsed;
        PasswordForm.Visibility = Visibility.Collapsed;
        Status.Text = "";
        NextButton.Content = "שליחת קוד";
    }
}
