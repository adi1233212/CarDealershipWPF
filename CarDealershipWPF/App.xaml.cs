using System.Windows;
using Model;
using Service;

namespace CarDealershipWPF;

public partial class App : Application
{
    public static IApi Accounts { get; } = new RentCarApi();
    public static Account? CurrentUser { get; set; }

    // כולם משתמשים באותו כלל: מחפשים את האות הראשונה ומדלגים על מספרים וסימנים.
    public static FlowDirection GetWritingDirection(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char letter = text[i];
            if (char.IsLetter(letter))
            {
                // שני הטווחים כוללים אותיות עבריות רגילות וצורות כתיבה נוספות של אותן אותיות.
                if ((letter >= 0x0590 && letter <= 0x05FF) || (letter >= 0xFB1D && letter <= 0xFB4F))
                    return FlowDirection.RightToLeft;
                return FlowDirection.LeftToRight;
            }
        }
        return FlowDirection.LeftToRight;
    }
}
