using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CarDealershipWPF.Pages;

public partial class PasswordEntry : UserControl
{

    public PasswordEntry()
    {
        InitializeComponent();
        SetPadding(HiddenBox);
    }

    public string Password
    {
        get { return HiddenBox.Password; }
    }

    // משאירים מקום לעין גם כשהכתיבה מתחילה מימין.
    private void SetPadding(Control box)
    {
        if (box.FlowDirection == FlowDirection.RightToLeft)
            box.Padding = new Thickness(38, 0, 10, 0);
        else
            box.Padding = new Thickness(10, 0, 38, 0);
    }

    private void HiddenBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        CheckKeyboardLanguage();
    }

    private void HiddenBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        CheckKeyboardLanguage();
    }

    private void CheckKeyboardLanguage()
    {
        // בודקים רק את האורך, כדי שלא לקרוא את הסיסמה עצמה בכל מקש.
        using System.Security.SecureString password = HiddenBox.SecurePassword;
        if (password.Length == 0)
        {
            if (InputLanguageManager.Current.CurrentInputLanguage.TextInfo.IsRightToLeft)
                HiddenBox.FlowDirection = FlowDirection.RightToLeft;
            else
                HiddenBox.FlowDirection = FlowDirection.LeftToRight;
        }
        SetPadding(HiddenBox);
    }

    private void VisibleBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (VisibleBox.Visibility == Visibility.Visible)
        {
            VisibleBox.FlowDirection = App.GetWritingDirection(VisibleBox.Text);
            SetPadding(VisibleBox);
            HiddenBox.Password = VisibleBox.Text;
        }
    }

    private void Eye_Click(object sender, RoutedEventArgs e)
    {
        if (Eye.IsChecked == true)
        {
            VisibleBox.Visibility = Visibility.Visible;
            HiddenBox.Visibility = Visibility.Collapsed;
            VisibleBox.Text = Password;
            SetPadding(VisibleBox);
            VisibleBox.CaretIndex = VisibleBox.Text.Length;
            VisibleBox.Focus();
            Eye.ToolTip = "הסתרת סיסמה";
        }
        else
        {
            HideText();
            HiddenBox.Focus();
        }
    }

    private void HideText()
    {
        Eye.IsChecked = false;
        Eye.ToolTip = "הצגת סיסמה";
        VisibleBox.Visibility = Visibility.Collapsed;
        VisibleBox.Clear();
        HiddenBox.Visibility = Visibility.Visible;
    }

    public void Clear()
    {
        HideText();
        HiddenBox.Clear();
    }

    private void Entry_Unloaded(object sender, RoutedEventArgs e)
    {
        Clear();
    }
}
