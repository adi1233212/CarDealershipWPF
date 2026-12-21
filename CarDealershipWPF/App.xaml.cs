using System.Windows;
using Model;
using Service;

namespace CarDealershipWPF;

public partial class App : Application
{
    public static AccountService Accounts { get; } = new();
    public static Account? CurrentUser { get; set; }
}
