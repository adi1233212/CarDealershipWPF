using Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CarDealershipWPF.Pages;

public partial class PasswordFields : UserControl
{
    private string name = "";
    private string email = "";

    public PasswordFields()
    {
        InitializeComponent();
        // ההסבר מופיע ליד תיבת הסיסמה הראשונה.
        Hints.PlacementTarget = First;
    }

    public void CheckPassword(string fullName, string address)
    {
        name = fullName;
        email = address;
        RefreshMeter();
    }

    private void Passwords_PasswordChanged(object sender, RoutedEventArgs e)
    {
        RefreshMeter();
    }

    private void RefreshMeter()
    {
        PasswordCheck check = new PasswordCheck(First.Password, Second.Password, name, email);
        ShowRule(LengthLine, check.LengthOK, "לפחות 15 תווים, עד 128 תווים");
        ShowRule(GuessLine, check.HardToGuess, "לא נפוצה או צפויה לפי הבדיקה");
        ShowRule(PersonalLine, check.NotPersonal, "שונה מהשם ומכתובת המייל");
        ShowRule(MatchLine, check.Match, "שתי הסיסמאות זהות");

        if (First.Password.Length == 0)
        {
            Meter.Visibility = Visibility.Hidden;
        }
        else
        {
            Meter.Visibility = Visibility.Visible;
            Bar.Width = 85.0 * check.Strength / 3;
            if (check.Strength == 1)
            {
                Rating.Text = "חלשה";
                Rating.Foreground = Brushes.Salmon;
            }
            else if (check.Strength == 2)
            {
                Rating.Text = "בינונית";
                Rating.Foreground = Brushes.Orange;
            }
            else
            {
                Rating.Text = "חזקה";
                Rating.Foreground = Brushes.LightGreen;
            }
            Bar.Background = Rating.Foreground;
        }
    }

    private void ShowRule(TextBlock line, bool ok, string text)
    {
        if (ok)
        {
            line.Text = "✓ " + text;
            line.Foreground = Brushes.LightGreen;
        }
        else
        {
            line.Text = "○ " + text;
            line.Foreground = Brushes.White;
        }
    }

    private void PasswordFields_FocusChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        RefreshMeter();
        Hints.IsOpen = IsKeyboardFocusWithin;
    }

    private void PasswordFields_Unloaded(object sender, RoutedEventArgs e)
    {
        Hints.IsOpen = false;
    }
}
