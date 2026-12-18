using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CarDealershipWPF
{
    internal static class InputDirection
    {
        public static void UpdateTextDirection(object sender, TextChangedEventArgs e)
        {
            var box = (TextBox)sender;
            // Ignore leading numbers and punctuation in mixed-language addresses.
            char first = box.Text.FirstOrDefault(char.IsLetter);
            box.FlowDirection = first is >= '\u0590' and <= '\u05FF' or >= '\uFB1D' and <= '\uFB4F'
                ? FlowDirection.RightToLeft
                : FlowDirection.LeftToRight;
        }

        public static void UpdatePasswordDirection(object sender, RoutedEventArgs e)
        {
            var box = (PasswordBox)sender;
            // Use the keyboard language without reading the password as plain text.
            using var password = box.SecurePassword;
            if (password.Length == 0)
            {
                box.FlowDirection = InputLanguageManager.Current.CurrentInputLanguage.TextInfo.IsRightToLeft
                    ? FlowDirection.RightToLeft
                    : FlowDirection.LeftToRight;
            }
        }
    }
}


