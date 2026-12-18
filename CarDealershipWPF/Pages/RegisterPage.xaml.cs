using System.Windows;
using System.Windows.Controls;

namespace CarDealershipWPF.Pages
{
    public partial class RegisterPage : Page
    {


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
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService.Navigate(new Uri("/Pages/LoginPage.xaml", UriKind.Relative));
        }
    }
}
