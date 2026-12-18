using System.Windows;
using System.Windows.Controls;

namespace CarDealershipWPF.Pages
{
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

        private void OpenRegistration(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/Pages/RegisterPage.xaml", UriKind.Relative));
        }
    }
}
