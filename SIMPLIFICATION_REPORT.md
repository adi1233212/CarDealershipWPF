# פישוט פרויקט סוכנות הרכב

## איך לקרוא את הדוח

הסריקה מכסה את שני המאגרים המקומיים. נבדקו 73 קובצי C# ו־XAML לפני העריכה ו־72 אחריה. קובצי בנייה שנוצרים אוטומטית ותוכניות המעבדה הזמניות אינם חלק מהקוד הנמסר. הטבלה מציגה מספרי שורות **לפני** השינוי. בהמשך מופיעים מספרי השורות **אחרי** העריכה למנגנונים שנשארו. בכל קטע השוואה המינוס מסמן את הקוד הקודם והפלוס את החדש. לדוגמה, בסימון @@ -20,3 +24,6 @@ הקוד הישן מתחיל בשורה 20 ונמשך שלוש שורות והחדש מתחיל בשורה 24 ונמשך שש. השוואה זו מתייחסת לקוד המקומי בתחילת הבקשה, כולל שינויים שטרם נשמרו ב־Git.

## על מה התבססתי

- ב־[Zoo_Project](https://github.com/adi1233212/Zoo_Project) בדקתי את Zoo1/MainWindow.xaml. הגדרת Click ב־XAML שימשה דוגמה לאירועי המסכים.
- ב־[Zoo_Project2](https://github.com/adi1233212/Zoo_Project2) בדקתי את Zoo1/Add Animal.xaml.cs. מופיעים שם מעבר ישיר בין דפים ו־try/catch.
- ב־[ShoppingCartWithNode-Project](https://github.com/adi1233212/ShoppingCartWithNode-Project) בדקתי את ShoppingCart.cs. עברתי לפי הדוגמה של מערכים ולולאות for.
- ב־[Model](https://github.com/adi1233212/Model) בדקתי את Student.cs, StudentList.cs ו־ChangeEntity.cs. השארתי הורשה, תכונות ורשימות. באותה עבודה מצאתי גם delegate, ביטויי חץ ו־Cast עם ToList. החלפתי אותם לפי הבקשה הנוכחית.
- בדוגמאות שקראתי לא מצאתי צורך באירוע הרשמה מסוג Action, ב־record לתשובות השרת או בשרשרת פעולות אנונימיות להגדרות אבטחה. זו השוואה לקבצים שנבדקו בלבד.

## איך להסביר את הקוד

1. ב־RegisterPage שינוי שם או דוא״ל מפעיל TextChanged לפי ה־XAML. הפעולה מחפשת את האות הראשונה, קובעת כיוון ומרעננת את בדיקת הסיסמה אחרי אתחול הטופס. PasswordForm הוא השם של הרכיב PasswordFields המשותף להרשמה ולאיפוס. CheckPassword מקבל שם וכתובת כדי לזהות סיסמה אישית. אירוע PasswordBox.PasswordChanged מגיע מהתיבה הפנימית לרכיב ואז לדף. הרכיב מעדכן את המד והדף מנקה הודעה קודמת.
2. דף הכניסה מעביר לבנאי את עצמו. בסיום הדף קורא ל־ShowRegisteredEmail או ל־ShowPasswordChanged וחוזר אחורה. כפתור העין מחליף בין תיבה מוסתרת לגלויה. הכיוון בתיבה מוסתרת נקבע לפי שפת המקלדת.
3. PasswordCheck משותף ללקוח ולשרת. השרת בודק שוב את הפרטים. StoredAccount כולל את הערך השמור רק לשימוש השרת. Account נשלח למסך ללא ערך זה. Account ו־AccountResult הן מחלקות עם בנאים ותכונות. השוואת שני עצמים חדשים אינה עוד השוואה אוטומטית של תוכן כמו ב־record. בדיקות המעבדה משוות את השדות המוחזרים.
4. BaseDB שומר בכל שינוי את העצם ואת מחלקת הגישה לטבלה. SaveChanges עובר בלולאה וקורא לפעולה המתאימה לפי ההורשה. ברכב חשמלי ובמכירה שומרים קודם את הרכב ומשתמשים באותו מזהה בטבלה הנוספת. תוקנו סדר פרמטרי עדכון רכב חשמלי, קריאת מחיר ותאריך מכירה ומספר הפרמטרים בהוספת פנייה. GetType משווה סוג מדויק כדי להפריד בין רכב למחלקות שיורשות ממנו.
5. ב־TestApi חיפוש שהיה Single עדיין נכשל אם לא נמצאה תוצאה או נמצאו שתיים. בדיקת מחיקה משתמשת במשתנה bool ובלולאה. ב־RentCarApi נשמר חוזה הערכים 1 ו־0 לפי סטטוס HTTP.
6. ב־Program של השרת הפעולות נקראות בשמות. מסגרת ASP.NET מפעילה אותן בזמן המתאים לכל בקשה. הסרת החיבורים למנגנוני המסגרת עלולה לבטל את אימות העוגייה או לחשוף סיסמה. פעולות הרחבה מובנות של המסגרת נשארו. אין פעולת הרחבה שהוגדרה בפרויקט. הממשקים IApi ו־IResetMail מפרידים בין הקוד שקורא לשירות ובין המימוש.
7. Style משותף שומר על גופנים, מסגרות ומידות. Trigger שומר על הצבע במיקוד. Viewbox שומר על יחס הגדלים. Popup מציג את כללי הסיסמה בלי להזיז שדות. Frame שומר על הניווט ו־ImageBrush והמעבר ההדרגתי שומרים על הרקע. הקישור הקיים לכותרת החלון נשאר ללא שינוי כדי לא להחליף את הכותרת. הוא מפנה ל־MainFrame שנמצא בתוך HomePage ולא ישירות בחלון ולכן אין להסתמך עליו לעדכון הכותרת. השוואות התמונות מכסות את תוכן החלון בלבד.

## מה נבדק בפועל

- לפני העריכה שתי בניות Debug עברו עם 486 אזהרות לכל אחת. אחרי העריכה שתי בניות Debug ושתי בניות Release עברו עם אפס שגיאות ו־464 אזהרות לכל אחת. המספרים כוללים פרויקטים משותפים. בשרת נספרו 361 אזהרות CA1416 על Windows ו־103 אזהרות על ערכים חסרים. גם הידור WPF במצב DesignTimeBuild עבר.
- עברו 15 בדיקות סיסמה ב־Test. במעבדה מקומית התקבלו 44 תוצאות PASS כולל הרצות WPF ו־TestApi. נבדקו רישום כפול, שמירת גיבוב, הרשאות מנהל, החזרת JSON ללא שדה סיסמה, שדרוג סיסמה ישנה, שגיאות תקשורת, דחיית HTTP, הגבלת קצב, חמישה ניסיונות, פקיעת קוד ואישור, מניעת שימוש חוזר וביטול חיבור קודם. תקלה מדומה בשליחת דואר נרשמה כצפוי ונבדק שלא ניתן להשתמש בקוד שלה.
- נבדקו גם כתיבה בעברית ובאנגלית, הצגה והסתרה, שלוש רמות חוזק, שינוי שם אחרי הקלדה, אי־התאמה, חזרה מהרשמה ומאיפוס, כניסה ויציאה. חמש תמונות של תוכן WPF בגודל 1114×627 היו זהות ברמת הקובץ לפני ואחרי. הן מציגות כניסה, הרשמה, מד חוזק, חזרה ואיפוס.
- נבדקו הוספה, קריאה, עדכון ומחיקה של רכב חשמלי, מכירה, תמונה, מועדף ופנייה מול טבלאות בדיקה ב־Access. נבדק גם הסימון IsSold ברכב האב. קובץ המסד המקורי נשאר זהה.
- סביבת הבדיקה השתמשה ב־HTTPS מקומי, שעון בדיקה ותיבת דואר בזיכרון. לא נשלח מייל אמיתי, לא נבדק DevTunnel מרוחק, לא הופעלה כל תוכנית TestApi נגד הנתונים האמיתיים ולא בוצעו מבחן עומס, ביקורת אבטחה מלאה או בדיקת כל גודל חלון ומצב עכבר. רשימות השינויים והחיבור הקיימים ב־BaseDB עדיין משותפים לבקשות. הבדיקות הסדרתיות אינן מוכיחות בידוד בין פעולות רכב מקבילות.

## תוצאות סריקת המקור

נבדקו Action, Func, Predicate, delegate, event, חיבורים עם +=, ביטויי חץ, LINQ, foreach, var, yield, record, dynamic, Reflection, Regex, קיצורי תנאים וגישה לערך חסר, פעולות אנונימיות, discard והגדרת פעולות הרחבה. בבדיקה החוזרת לא נמצאו שימושים פעילים בתבניות אלה בקוד הנמסר. סימני שאלה ב־SQL הם מקומות לפרמטרים. המילה action בנתיב היא שם הפעולה. base.Select היא פעולת מסד בפרויקט ו־db.Find מחפשת חשבון. הסריקה משלבת חיפוש טקסט ובדיקת ההקשר ואינה הוכחה שאין דרך נוספת לפשט את הקוד.

| קובץ | מצב | מנגנונים ושורות בגרסה הקודמת |
|---|---|---|
| CarDealership/CarDealershipWPF/App.xaml | נבדק ללא שינוי | — |
| CarDealership/CarDealershipWPF/App.xaml.cs | נבדק ללא שינוי | — |
| CarDealership/CarDealershipWPF/AssemblyInfo.cs | נבדק ללא שינוי | — |
| CarDealership/CarDealershipWPF/MainWindow.xaml | נבדק ללא שינוי | — |
| CarDealership/CarDealershipWPF/MainWindow.xaml.cs | עודכן | — |
| CarDealership/Model/Account.cs | עודכן | record (84, 85) |
| CarDealership/Model/BaseEntity.cs | עודכן | => (14) · ייבוא LINQ (3) |
| CarDealership/Model/CarImages.cs | עודכן | => (15, 16) · ייבוא LINQ (3) |
| CarDealership/Model/CarImagesList.cs | עודכן | LINQ או חיפוש מקוצר (15) · ייבוא LINQ (3) |
| CarDealership/Model/Cars.cs | עודכן | => (22, 23, 24, 25, 26, 27, 28, 29, 30) · ייבוא LINQ (3) |
| CarDealership/Model/CarsList.cs | עודכן | LINQ או חיפוש מקוצר (15) · ייבוא LINQ (3) |
| CarDealership/Model/Companys.cs | עודכן | => (14) · ייבוא LINQ (3) |
| CarDealership/Model/CompanysList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/ElectricCars.cs | עודכן | => (16, 17, 18) · ייבוא LINQ (3) |
| CarDealership/Model/ElectricCarsList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/Favorites.cs | עודכן | => (15, 16) · ייבוא LINQ (3) |
| CarDealership/Model/FavoritesList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/Inquiries.cs | עודכן | => (17, 18, 19, 20) · ייבוא LINQ (3) |
| CarDealership/Model/InquiriesList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/PasswordCheck.cs | נבדק ללא שינוי | — |
| CarDealership/Model/Role.cs | עודכן | => (14) · ייבוא LINQ (3) |
| CarDealership/Model/RoleList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/Sales.cs | עודכן | => (15, 16) · ייבוא LINQ (3) |
| CarDealership/Model/SalesList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Model/Users.cs | עודכן | => (18, 19, 20, 21, 22) · ייבוא LINQ (3) |
| CarDealership/Model/UsersList.cs | עודכן | LINQ או חיפוש מקוצר (16) · ייבוא LINQ (3) |
| CarDealership/Service/AccountService.cs | עודכן | Send<T> (37) · new מקוצר (10) |
| CarDealership/Service/IApi.cs | עודכן | ייבוא LINQ (4) |
| CarDealership/Service/RentCarApi.cs | עודכן | תנאי מקוצר או טיפול ב־null (80, 85, 90, 95, 100, 105, 110, 115, 120, 126, 131, 136, 141, 146, 151, 156, 161, 166, 172, 177, 182, 187, 192, 197, 202, 207, 212) · ייבוא LINQ (5) |
| CarDealership/Test/PasswordTests.cs | נבדק ללא שינוי | — |
| CarDealership/Test/Program.cs | עודכן | foreach (20, 48, 79, 129, 178, 235, 274, 333, 379) |
| CarDealership/TestApi/PasswordApiTests.cs | נבדק ללא שינוי | — |
| CarDealership/TestApi/Program.cs | עודכן | => (55, 67, 94, 106, 137, 149, 184, 196, 219, 247, 259, 289, 301, 331, 343, 381, 393, 432, 444, 460, 471, 482, 493, 504, 518, 530, 541, 552) · LINQ או חיפוש מקוצר (54, 67, 94, 106, 137, 149, 184, 196, 218, 246, 259, 289, 301, 331, 343, 381, 393, 432, 444, 460, 471, 482, 493, 504, 518, 530, 541, 552) · foreach (36, 76, 115, 158, 227, 269, 310, 352, 401) · ייבוא LINQ (3) |
| CarDealership/ViewModel/AccountDB.cs | עודכן | var (14, 16, 22, 24, 35, 37, 38, 63, 65) · תנאי מקוצר או טיפול ב־null (45) · new מקוצר (10) |
| CarDealership/ViewModel/BaseDB.cs | עודכן | אירוע או delegate (161, 171, 179) · var (157, 167, 174) · foreach (157, 167, 174) · תנאי מקוצר או טיפול ב־null (49) · Reflection (18) · ייבוא LINQ (6) |
| CarDealership/ViewModel/CarImagesDB.cs | עודכן | => (33) · LINQ או חיפוש מקוצר (33) · ייבוא LINQ (3) |
| CarDealership/ViewModel/CarsDB.cs | עודכן | => (33) · LINQ או חיפוש מקוצר (33) · ייבוא LINQ (5) |
| CarDealership/ViewModel/ChangeEntity.cs | עודכן | אירוע או delegate (11) · => (24, 25) · ייבוא LINQ (4) |
| CarDealership/ViewModel/CompanysDB.cs | עודכן | => (32) · LINQ או חיפוש מקוצר (32) · ייבוא LINQ (3) |
| CarDealership/ViewModel/ElectricCarsDB.cs | עודכן | ייבוא LINQ (3) |
| CarDealership/ViewModel/FavoritesDB.cs | עודכן | => (33) · LINQ או חיפוש מקוצר (33) · ייבוא LINQ (3) |
| CarDealership/ViewModel/InquiriesDB.cs | עודכן | => (34) · LINQ או חיפוש מקוצר (34) · ייבוא LINQ (4) |
| CarDealership/ViewModel/PasswordStorage.cs | נבדק ללא שינוי | — |
| CarDealership/ViewModel/RoleDB.cs | עודכן | => (32) · LINQ או חיפוש מקוצר (32) · ייבוא LINQ (3) |
| CarDealership/ViewModel/SalesDB.cs | עודכן | Reflection (6) · ייבוא LINQ (5) |
| CarDealership/ViewModel/UsersDB.cs | עודכן | => (32) · LINQ או חיפוש מקוצר (32) · ייבוא LINQ (3) |
| CarDealership/WebApplication1/Controllers/ApiDelete.cs | עודכן | — |
| CarDealership/WebApplication1/Controllers/ApiInsert.cs | נבדק ללא שינוי | — |
| CarDealership/WebApplication1/Controllers/ApiSelect.cs | עודכן | — |
| CarDealership/WebApplication1/Controllers/ApiUpdate.cs | עודכן | var (27) |
| CarDealership/WebApplication1/Controllers/AuthController.cs | עודכן | => (116) · var (47) |
| CarDealership/WebApplication1/PasswordReset.cs | עודכן | var (91, 167) |
| CarDealership/WebApplication1/Program.cs | עודכן | => (29, 32, 35, 41, 47, 54, 66, 71, 78, 81, 86, 96, 107) · var (15, 16, 18, 34, 56, 57, 59, 95) · discard (41) |
| CarDealership/WebApplication1/ResetMail.cs | עודכן | תנאי מקוצר או טיפול ב־null (21, 22, 23) · discard (30) |
| CarDealershipWPF/CarDealershipWPF/App.xaml | נבדק ללא שינוי | — |
| CarDealershipWPF/CarDealershipWPF/App.xaml.cs | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/AssemblyInfo.cs | נבדק ללא שינוי | — |
| CarDealershipWPF/CarDealershipWPF/AuthStyles.xaml | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/InputDirection.cs | עבר ל־App ול־PasswordEntry | תנאי מקוצר או טיפול ב־null (33) · פעולת עזר (8) |
| CarDealershipWPF/CarDealershipWPF/MainWindow.xaml | נבדק ללא שינוי | Binding (4) |
| CarDealershipWPF/CarDealershipWPF/MainWindow.xaml.cs | נבדק ללא שינוי | — |
| CarDealershipWPF/CarDealershipWPF/Pages/HomePage.xaml | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/Pages/HomePage.xaml.cs | עודכן | ייבוא LINQ (3) |
| CarDealershipWPF/CarDealershipWPF/Pages/LoginPage.xaml | עודכן | Binding (22, 23) |
| CarDealershipWPF/CarDealershipWPF/Pages/LoginPage.xaml.cs | עודכן | אירוע או delegate (12, 19, 74) · תנאי מקוצר או טיפול ב־null (52) · פעולת עזר (12) |
| CarDealershipWPF/CarDealershipWPF/Pages/PasswordEntry.xaml | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/Pages/PasswordEntry.xaml.cs | עודכן | אירוע או delegate (8, 13, 14, 15, 16) · פעולת עזר (13, 14, 44) |
| CarDealershipWPF/CarDealershipWPF/Pages/PasswordFields.xaml | עודכן | Binding (24) |
| CarDealershipWPF/CarDealershipWPF/Pages/PasswordFields.xaml.cs | עודכן | אירוע או delegate (10) · פעולת עזר (19) |
| CarDealershipWPF/CarDealershipWPF/Pages/RegisterPage.xaml | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/Pages/RegisterPage.xaml.cs | עודכן | אירוע או delegate (9, 14, 15, 16, 17) · פעולת עזר (14, 15, 22) |
| CarDealershipWPF/CarDealershipWPF/Pages/ResetPage.xaml | עודכן | — |
| CarDealershipWPF/CarDealershipWPF/Pages/ResetPage.xaml.cs | עודכן | אירוע או delegate (9, 16) · תנאי מקוצר או טיפול ב־null (84) · פעולת עזר (16, 87) |

## פירוט לפי קובץ

### CarDealership/CarDealershipWPF/MainWindow.xaml.cs

**לפני ואחרי**

~~~diff
@@ -1,2 +1,2 @@
-﻿using System.Text;
+using System.Text;
 using System.Windows;
~~~

### CarDealership/Model/Account.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 20, 34, 36, 50, 66, 104, 107, 115, 116 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -83,5 +83,32 @@ public class ResetRequest : LoginRequest

-public record Account(int Id, string Name, string Email, string Role);
-public record AccountResult(string Message, Account? User = null, bool Success = false)
+// אלה הפרטים שמותר להחזיר למסך לאחר התחברות.
+public class Account
 {
+    public int Id { get; set; }
+    public string Name { get; set; }
+    public string Email { get; set; }
+    public string Role { get; set; }
+
+    public Account(int id, string name, string email, string role)
+    {
+        Id = id;
+        Name = name;
+        Email = email;
+        Role = role;
+    }
+}
+
+public class AccountResult
+{
+    public string Message { get; set; }
+    public Account? User { get; set; }
+    public bool Success { get; set; }
+
+    public AccountResult(string message, Account? user = null, bool success = false)
+    {
+        Message = message;
+        User = user;
+        Success = success;
+    }
+
     // מוחזרים רק למי שכבר הוכיח גישה למייל.
~~~

### CarDealership/Model/BaseEntity.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -13,3 +12,7 @@ namespace Model

-        public int Id { get => id; set => id = value; }
+        public int Id
+        {
+            get { return id; }
+            set { id = value; }
+        }
     }
~~~

### CarDealership/Model/CarImages.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -14,4 +13,12 @@ namespace Model

-        public Cars CarID { get => carID; set => carID = value; }
-        public string ImageURL { get => imageURL; set => imageURL = value; }
+        public Cars CarID
+        {
+            get { return carID; }
+            set { carID = value; }
+        }
+        public string ImageURL
+        {
+            get { return imageURL; }
+            set { imageURL = value; }
+        }
     }
~~~

### CarDealership/Model/CarImagesList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 12, 14 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -14,3 +13,11 @@ namespace Model

-        public CarImagesList(IEnumerable<BaseEntity> list) : base(list.Cast<CarImages>().ToList()) { }
+        public CarImagesList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((CarImages)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Cars.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -21,11 +20,47 @@ namespace Model

-        public Companys Company { get => company; set => company = value; }
-        public string Model { get => model; set => model = value; }
-        public int Price { get => price; set => price = value; }
-        public int CarYear { get => carYear; set => carYear = value; }
-        public string CarNumber { get => carNumber; set => carNumber = value; }
-        public string Description { get => description; set => description = value; }
-        public string OwnerShip { get => ownerShip; set => ownerShip = value; }
-        public int Kilometers { get => kilometers; set => kilometers = value; }
-        public bool IsSold { get => isSold; set => isSold = value; }
+        public Companys Company
+        {
+            get { return company; }
+            set { company = value; }
+        }
+        public string Model
+        {
+            get { return model; }
+            set { model = value; }
+        }
+        public int Price
+        {
+            get { return price; }
+            set { price = value; }
+        }
+        public int CarYear
+        {
+            get { return carYear; }
+            set { carYear = value; }
+        }
+        public string CarNumber
+        {
+            get { return carNumber; }
+            set { carNumber = value; }
+        }
+        public string Description
+        {
+            get { return description; }
+            set { description = value; }
+        }
+        public string OwnerShip
+        {
+            get { return ownerShip; }
+            set { ownerShip = value; }
+        }
+        public int Kilometers
+        {
+            get { return kilometers; }
+            set { kilometers = value; }
+        }
+        public bool IsSold
+        {
+            get { return isSold; }
+            set { isSold = value; }
+        }
     }
~~~

### CarDealership/Model/CarsList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 12, 14 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -14,3 +13,11 @@ namespace Model

-        public CarsList(IEnumerable<BaseEntity> list)   :base(list.Cast<Cars>().ToList()) { }
+        public CarsList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Cars)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Companys.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -13,3 +12,7 @@ namespace Model

-        public string CompanyName { get => companyName; set => companyName = value; }
+        public string CompanyName
+        {
+            get { return companyName; }
+            set { companyName = value; }
+        }
~~~

### CarDealership/Model/CompanysList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public CompanysList(IEnumerable<BaseEntity> list) : base(list.Cast<Companys>().ToList()) { }
+        public CompanysList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Companys)items[i]);
+            }
+        }
~~~

### CarDealership/Model/ElectricCars.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,5 +14,17 @@ namespace Model

-        public int BatteryCapacity { get => batteryCapacity; set => batteryCapacity = value; }
-        public int Range { get => range; set => range = value; }
-        public string ChargingTime { get => chargingTime; set => chargingTime = value; }
+        public int BatteryCapacity
+        {
+            get { return batteryCapacity; }
+            set { batteryCapacity = value; }
+        }
+        public int Range
+        {
+            get { return range; }
+            set { range = value; }
+        }
+        public string ChargingTime
+        {
+            get { return chargingTime; }
+            set { chargingTime = value; }
+        }
     }
~~~

### CarDealership/Model/ElectricCarsList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public ElectricCarsList(IEnumerable<BaseEntity> list) : base(list.Cast<ElectricCars>().ToList()) { }
+        public ElectricCarsList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((ElectricCars)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Favorites.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -14,4 +13,12 @@ namespace Model

-        public Users UserID { get => userID; set => userID = value; }
-        public Cars CarID { get => carID; set => carID = value; }
+        public Users UserID
+        {
+            get { return userID; }
+            set { userID = value; }
+        }
+        public Cars CarID
+        {
+            get { return carID; }
+            set { carID = value; }
+        }
     }
~~~

### CarDealership/Model/FavoritesList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public FavoritesList(IEnumerable<BaseEntity> list) : base(list.Cast<Favorites>().ToList()) { }
+        public FavoritesList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Favorites)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Inquiries.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -16,6 +15,22 @@ namespace Model

-        public Users UserID { get => userID; set => userID = value; }
-        public Cars CarID { get => carID; set => carID = value; }
-        public string Message { get => message; set => message = value; }
-        public DateTime Inquiriesdate { get => inquiriesdate; set => inquiriesdate = value; }
+        public Users UserID
+        {
+            get { return userID; }
+            set { userID = value; }
+        }
+        public Cars CarID
+        {
+            get { return carID; }
+            set { carID = value; }
+        }
+        public string Message
+        {
+            get { return message; }
+            set { message = value; }
+        }
+        public DateTime Inquiriesdate
+        {
+            get { return inquiriesdate; }
+            set { inquiriesdate = value; }
+        }
     }
~~~

### CarDealership/Model/InquiriesList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public InquiriesList(IEnumerable<BaseEntity> list) : base(list.Cast<Inquiries>().ToList()) { }
+        public InquiriesList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Inquiries)items[i]);
+            }
+        }
~~~

### CarDealership/Model/PasswordCheck.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.


### CarDealership/Model/Role.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -13,3 +12,7 @@ namespace Model

-        public string RoleName { get => roleName; set => roleName = value; }
+        public string RoleName
+        {
+            get { return roleName; }
+            set { roleName = value; }
+        }
     }
~~~

### CarDealership/Model/RoleList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public RoleList(IEnumerable<BaseEntity> list) : base(list.Cast<Role>().ToList()) { }
+        public RoleList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Role)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Sales.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -14,4 +13,12 @@ namespace Model

-        public int SalePrice { get => saleprice; set => saleprice = value; }
-        public DateTime SaleDate { get => saleDate; set => saleDate = value; }
+        public int SalePrice
+        {
+            get { return saleprice; }
+            set { saleprice = value; }
+        }
+        public DateTime SaleDate
+        {
+            get { return saleDate; }
+            set { saleDate = value; }
+        }
     }
~~~

### CarDealership/Model/SalesList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public SalesList(IEnumerable<BaseEntity> list) : base(list.Cast<Sales>().ToList()) { }
+        public SalesList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Sales)items[i]);
+            }
+        }
~~~

### CarDealership/Model/Users.cs

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -17,7 +16,27 @@ namespace Model

-        public string Name { get => name; set => name = value; }
-        public string Email { get => email; set => email = value; }
-        public string Pass { get => pass; set => pass = value; }
-        public Role RoleID { get => roleID; set => roleID = value; }
-        public bool IsActive { get => isActive; set => isActive = value; }
+        public string Name
+        {
+            get { return name; }
+            set { name = value; }
+        }
+        public string Email
+        {
+            get { return email; }
+            set { email = value; }
+        }
+        public string Pass
+        {
+            get { return pass; }
+            set { pass = value; }
+        }
+        public Role RoleID
+        {
+            get { return roleID; }
+            set { roleID = value; }
+        }
+        public bool IsActive
+        {
+            get { return isActive; }
+            set { isActive = value; }
+        }
     }
~~~

### CarDealership/Model/UsersList.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 15 — הבנאי ממשיך לקבל את סוג האוסף המקורי כדי לשמור על תאימות לקוראים. ההעתקה לרשימה נעשית במפורש.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -15,3 +14,11 @@ namespace Model

-        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<Users>().ToList()) { }
+        public UsersList(IEnumerable<BaseEntity> list)
+        {
+            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
+            List<BaseEntity> items = new List<BaseEntity>(list);
+            for (int i = 0; i < items.Count; i++)
+            {
+                Add((Users)items[i]);
+            }
+        }
~~~

### CarDealership/Service/AccountService.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 22, 62 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 29, 33, 37, 42, 46, 50, 55, 59, 62 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 59 — שחרור משאבים או שמירה של כמה פעולות במסד יחד גם במקרה של שגיאה.
- שורות 59, 62 — פעולת הרחבה מובנית של ‎.NET להמרה בין JSON לעצמים בפרוטוקול הקיים.

**לפני ואחרי**

~~~diff
@@ -9,3 +9,3 @@ public class AccountService
     // אותו לקוח שומר את עוגיית ההתחברות. אין דילוג על בדיקת תעודה.
-    private readonly HttpClient client = new(new HttpClientHandler
+    private readonly HttpClient client = new HttpClient(new HttpClientHandler
     {
@@ -28,11 +28,29 @@ public class AccountService

-    public Task<AccountResult> Forgot(EmailRequest request) { return Send("forgot", request); }
-    public Task<AccountResult> VerifyCode(VerifyRequest request) { return Send("verify", request); }
-    public Task<AccountResult> ResetPassword(ResetRequest request) { return Send("reset", request); }
+    public Task<AccountResult> Forgot(EmailRequest request)
+    {
+        return Send("forgot", request);
+    }
+    public Task<AccountResult> VerifyCode(VerifyRequest request)
+    {
+        return Send("verify", request);
+    }
+    public Task<AccountResult> ResetPassword(ResetRequest request)
+    {
+        return Send("reset", request);
+    }

-    public Task<AccountResult> Login(LoginRequest request) { return Send("login", request); }
-    public Task<AccountResult> Register(RegisterRequest request) { return Send("register", request); }
-    public Task<AccountResult> Logout() { return Send("logout", new object()); }
+    public Task<AccountResult> Login(LoginRequest request)
+    {
+        return Send("login", request);
+    }
+    public Task<AccountResult> Register(RegisterRequest request)
+    {
+        return Send("register", request);
+    }
+    public Task<AccountResult> Logout()
+    {
+        return Send("logout", new object());
+    }

-    private async Task<AccountResult> Send<T>(string action, T request)
+    private async Task<AccountResult> Send(string action, object request)
     {
~~~

### CarDealership/Service/IApi.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 11, 12, 13, 14, 15, 16, 18, 20, 22, 24, 26, 28, 30, 32, 34, 36, 38, 40, 42, 44, 46, 48, 50, 52, 54, 56, 58, 60, 62, 64, 66, 68, 70, 72, 74, 76, 78, 80, 82, 84, 86, 88 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.

**לפני ואחרי**

~~~diff
@@ -3,3 +3,2 @@ using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
~~~

### CarDealership/Service/RentCarApi.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 15, 19, 23, 27, 31, 35, 50, 52, 55, 57, 60, 62, 65, 67, 70, 72, 75, 77, 80, 82, 85, 87, 89, 91, 94, 97, 102, 104, 109, 111, 116, 118, 123, 125, 130, 132, 137, 139, 144, 146, 151, 153, 159, 161, 166, 168, 173, 175, 180, 182, 187, 189, 194, 196, 201, 203, 208, 210, 215, 217, 223, 225, 230, 232, 237, 239, 244, 246, 251, 253, 258, 260, 265, 267, 272, 274, 279, 281 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 97, 104, 111, 118, 125, 132, 139, 146, 153, 161, 168, 175, 182, 189, 196, 203, 210, 217, 225, 232, 239, 246, 253, 260, 267, 274, 281 — שחרור משאבים או שמירה של כמה פעולות במסד יחד גם במקרה של שגיאה.
- שורות 52, 57, 62, 67, 72, 77, 82, 87, 91, 97, 104, 111, 118, 125, 132, 139, 146, 153, 161, 168, 175, 182, 189, 196, 203, 210, 217 — פעולת הרחבה מובנית של ‎.NET להמרה בין JSON לעצמים בפרוטוקול הקיים.

**לפני ואחרי**

~~~diff
@@ -4,3 +4,2 @@ using System.Collections.Generic;
 using System.Data;
-using System.Linq;
 using System.Net.Http.Json;
@@ -15,8 +14,26 @@ namespace Service
         private readonly AccountService accounts = new AccountService();
-        public Task<AccountResult> Login(LoginRequest request) { return accounts.Login(request); }
-        public Task<AccountResult> Register(RegisterRequest request) { return accounts.Register(request); }
-        public Task<AccountResult> Forgot(EmailRequest request) { return accounts.Forgot(request); }
-        public Task<AccountResult> VerifyCode(VerifyRequest request) { return accounts.VerifyCode(request); }
-        public Task<AccountResult> ResetPassword(ResetRequest request) { return accounts.ResetPassword(request); }
-        public Task<AccountResult> Logout() { return accounts.Logout(); }
+        public Task<AccountResult> Login(LoginRequest request)
+        {
+            return accounts.Login(request);
+        }
+        public Task<AccountResult> Register(RegisterRequest request)
+        {
+            return accounts.Register(request);
+        }
+        public Task<AccountResult> Forgot(EmailRequest request)
+        {
+            return accounts.Forgot(request);
+        }
+        public Task<AccountResult> VerifyCode(VerifyRequest request)
+        {
+            return accounts.VerifyCode(request);
+        }
+        public Task<AccountResult> ResetPassword(ResetRequest request)
+        {
+            return accounts.ResetPassword(request);
+        }
+        public Task<AccountResult> Logout()
+        {
+            return accounts.Logout();
+        }
         string uri;
@@ -30,4 +47,3 @@ namespace Service

-
-
+        // מחכים לתשובה מהשרת ומקבלים את הנתונים כרשימה של עצמים.
         // GET
@@ -35,3 +51,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<CarsList>(uri + "/api/ApiSelect/SelectAllCars"));
+            return await client.GetFromJsonAsync<CarsList>(uri + "/api/ApiSelect/SelectAllCars");
         }
@@ -40,3 +56,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<CarImagesList>(uri + "/api/ApiSelect/SelectAllCarImages"));
+            return await client.GetFromJsonAsync<CarImagesList>(uri + "/api/ApiSelect/SelectAllCarImages");
         }
@@ -45,3 +61,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<CompanysList>(uri + "/api/ApiSelect/SelectAllCompanys"));
+            return await client.GetFromJsonAsync<CompanysList>(uri + "/api/ApiSelect/SelectAllCompanys");
         }
@@ -50,3 +66,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<ElectricCarsList>(uri + "/api/ApiSelect/SelectAllElectricCars"));
+            return await client.GetFromJsonAsync<ElectricCarsList>(uri + "/api/ApiSelect/SelectAllElectricCars");
         }
@@ -55,3 +71,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<FavoritesList>(uri + "/api/ApiSelect/SelectAllFavorites"));
+            return await client.GetFromJsonAsync<FavoritesList>(uri + "/api/ApiSelect/SelectAllFavorites");
         }
@@ -60,3 +76,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<InquiriesList>(uri + "/api/ApiSelect/SelectAllInquiries"));
+            return await client.GetFromJsonAsync<InquiriesList>(uri + "/api/ApiSelect/SelectAllInquiries");
         }
@@ -65,3 +81,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<RoleList>(uri + "/api/ApiSelect/SelectAllRole"));
+            return await client.GetFromJsonAsync<RoleList>(uri + "/api/ApiSelect/SelectAllRole");
         }
@@ -70,3 +86,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<SalesList>(uri + "/api/ApiSelect/SelectAllSales"));
+            return await client.GetFromJsonAsync<SalesList>(uri + "/api/ApiSelect/SelectAllSales");
         }
@@ -74,3 +90,3 @@ namespace Service
         {
-            return (await client.GetFromJsonAsync<UsersList>(uri + "/api/ApiSelect/SelectAllUsers"));
+            return await client.GetFromJsonAsync<UsersList>(uri + "/api/ApiSelect/SelectAllUsers");
         }
@@ -79,3 +95,6 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Cars>(uri + "/api/ApiUpdate/UpdateCars", cars)).IsSuccessStatusCode ? 1 : 0;
+            // מחזירים 1 אם השרת אישר את הפעולה ו־0 אם התקבלה תשובת שגיאה.
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Cars>(uri + "/api/ApiUpdate/UpdateCars", cars);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -84,3 +103,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<CarImages>(uri + "/api/ApiUpdate/UpdateCarImages", carImages)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<CarImages>(uri + "/api/ApiUpdate/UpdateCarImages", carImages);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -89,3 +110,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Companys>(uri + "/api/ApiUpdate/UpdateCompanys", companys)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Companys>(uri + "/api/ApiUpdate/UpdateCompanys", companys);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -94,3 +117,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<ElectricCars>(uri + "/api/ApiUpdate/UpdateElectricCars", electricCars)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<ElectricCars>(uri + "/api/ApiUpdate/UpdateElectricCars", electricCars);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -99,3 +124,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Favorites>(uri + "/api/ApiUpdate/UpdateFavorites", favorites)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Favorites>(uri + "/api/ApiUpdate/UpdateFavorites", favorites);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -104,3 +131,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Inquiries>(uri + "/api/ApiUpdate/UpdateInquiries", inquiries)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Inquiries>(uri + "/api/ApiUpdate/UpdateInquiries", inquiries);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -109,3 +138,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Role>(uri + "/api/ApiUpdate/UpdateRole", role)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Role>(uri + "/api/ApiUpdate/UpdateRole", role);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -114,3 +145,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Sales>(uri + "/api/ApiUpdate/UpdateSales", sales)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Sales>(uri + "/api/ApiUpdate/UpdateSales", sales);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -119,3 +152,5 @@ namespace Service
         {
-            return (await client.PutAsJsonAsync<Users>(uri + "/api/ApiUpdate/UpdateUsers", users)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PutAsJsonAsync<Users>(uri + "/api/ApiUpdate/UpdateUsers", users);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -125,3 +160,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Cars>(uri + "/api/ApiInsert/InsertCars", cars)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Cars>(uri + "/api/ApiInsert/InsertCars", cars);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -130,3 +167,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<CarImages>(uri + "/api/ApiInsert/InsertCarImages", carImages)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<CarImages>(uri + "/api/ApiInsert/InsertCarImages", carImages);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -135,3 +174,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Companys>(uri + "/api/ApiInsert/InsertCompanys", companys)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Companys>(uri + "/api/ApiInsert/InsertCompanys", companys);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -140,3 +181,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<ElectricCars>(uri + "/api/ApiInsert/InsertElectricCars", electricCars)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<ElectricCars>(uri + "/api/ApiInsert/InsertElectricCars", electricCars);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -145,3 +188,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Favorites>(uri + "/api/ApiInsert/InsertFavorites", favorites)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Favorites>(uri + "/api/ApiInsert/InsertFavorites", favorites);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -150,3 +195,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Inquiries>(uri + "/api/ApiInsert/InsertInquiries", inquiries)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Inquiries>(uri + "/api/ApiInsert/InsertInquiries", inquiries);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -155,3 +202,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Role>(uri + "/api/ApiInsert/InsertRole", role)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Role>(uri + "/api/ApiInsert/InsertRole", role);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -160,3 +209,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Sales>(uri + "/api/ApiInsert/InsertSales", sales)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Sales>(uri + "/api/ApiInsert/InsertSales", sales);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -165,3 +216,5 @@ namespace Service
         {
-            return (await client.PostAsJsonAsync<Users>(uri + "/api/ApiInsert/InsertUsers", users)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.PostAsJsonAsync<Users>(uri + "/api/ApiInsert/InsertUsers", users);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -171,3 +224,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCars/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCars/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -176,3 +231,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCarImages/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCarImages/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -181,3 +238,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCompanys/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCompanys/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -186,3 +245,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteElectricCars/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteElectricCars/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -191,3 +252,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteFavorites/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteFavorites/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -196,3 +259,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteInquiries/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteInquiries/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -201,3 +266,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteRole/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteRole/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -206,3 +273,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteSales/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteSales/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
@@ -211,3 +280,5 @@ namespace Service
         {
-            return (await client.DeleteAsync(uri + "/api/ApiDelete/DeleteUsers/" + id)).IsSuccessStatusCode ? 1 : 0;
+            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteUsers/" + id);
+            if (response.IsSuccessStatusCode) return 1;
+            return 0;
         }
~~~

### CarDealership/Test/Program.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 131 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 11 — חיבור מובנה של ASP.NET. פעולות בעלות שם מגדירות אימות, הרשאות, הגבלת קצב, טיפול בשגיאה וסינון הסיסמה גם בעצמים מקוננים.

**לפני ואחרי**

~~~diff
@@ -2,3 +2,2 @@ using ViewModel;
 using Model;
-using System.Text.Json.Serialization;
 namespace Test
@@ -19,4 +18,5 @@ namespace Test
             roles = roleDB.SelectAll();
-            foreach (Role r in roles)
+            for (int index = 0; index < roles.Count; index++)
             {
+                Role r = roles[index];
                 Console.WriteLine($"the id is: {r.Id} the Role Name is: {r.RoleName}");
@@ -31,3 +31,2 @@ namespace Test
             //Console.WriteLine("----------------RoleInsert---------------");
-            //RoleDB rdb = new();
             //Role myrole = new Role() { RoleName = "Owner" };
@@ -47,4 +46,5 @@ namespace Test
             companys = companysDB.SelectAll();
-            foreach (Companys c in companys)
+            for (int index = 0; index < companys.Count; index++)
             {
+                Companys c = companys[index];
                 Console.WriteLine($"the id is: {c.Id} the Company Name: {c.CompanyName}");
@@ -62,3 +62,2 @@ namespace Test
             //Console.WriteLine("----------------CompanysInsert---------------");
-            //CompanysDB cdb = new();
             //Companys myCompany = new Companys() { CompanyName = "Alfa Romeo" };
@@ -78,4 +77,5 @@ namespace Test
             users = usersDB.SelectAll();
-            foreach (Users u in users)
+            for (int index = 0; index < users.Count; index++)
             {
+                Users u = users[index];
                 Console.WriteLine($"the user id is: {u.Id} the user Name: {u.Name} the user Email is: {u.Email} the user Role is: {u.RoleID.RoleName} is the user active: {u.IsActive}");
@@ -98,3 +98,2 @@ namespace Test

-            //UsersDB udb = new();
             //Users myUsers = new Users() { Name = "Romeo Block", Email = "fdsf", Pass = "fsdwe", RoleID = roles[1], IsActive = true };
@@ -128,4 +127,5 @@ namespace Test
             cars = carsDB.SelectAll();
-            foreach (Cars c in cars)
+            for (int index = 0; index < cars.Count; index++)
             {
+                Cars c = cars[index];
                 Console.WriteLine($"the car id is: {c.Id} the car Company Name: {c.Company.CompanyName} the car Model is: {c.Model} the car Price is: {c.Price} the CarYear is: {c.CarYear} the CarNumber is: {c.CarNumber} the car Ownership is: {c.OwnerShip} the Car Kilometers is: {c.Kilometers} is the car Sold? {c.IsSold}");
@@ -149,3 +149,2 @@ namespace Test
             //Console.WriteLine("----------------CarsInsert---------------");
-            //CarsDB ccdb = new();
             //Cars myCars = new Cars() { Company = companys[6], Model = "Toyota Corolla", Price = 4500, CarYear = 2021, CarNumber = "7564758", Description = "fdsfsfsd", OwnerShip = "03", Kilometers = 32421, IsSold = false };
@@ -177,4 +176,5 @@ namespace Test
             inquiries = inquiriesDB.SelectAll();
-            foreach (Inquiries i in inquiries)
+            for (int index = 0; index < inquiries.Count; index++)
             {
+                Inquiries i = inquiries[index];
                 Console.WriteLine($"the user is:{i.UserID.Name},{i.UserID.Email} the car is: {i.CarID.Model},{i.CarID.Company.CompanyName},{i.CarID.Price} the massage is: {i.Message} the Inquiriesdate is: {i.Inquiriesdate.Month},{i.Inquiriesdate.Year}");
@@ -205,3 +205,2 @@ namespace Test
             //Console.WriteLine("----------------InquiriesInsert---------------");
-            //InquiriesDB indb = new();
             //Inquiries myInquiries = new Inquiries() { UserID = users[3], CarID = cars[3], Message = "vdgvfgdf", Inquiriesdate = DateTime.Now };
@@ -234,4 +233,5 @@ namespace Test
             favorites = favoritesDB.SelectAll();
-            foreach (Favorites ff in favorites)
+            for (int index = 0; index < favorites.Count; index++)
             {
+                Favorites ff = favorites[index];
                 Console.WriteLine($"the user is: {ff.UserID.Id},{ff.UserID.Name},{ff.UserID.Email} the car is: {ff.CarID.Id},{ff.CarID.Model},{ff.CarID.Company},{ff.CarID.Price}");
@@ -250,3 +250,2 @@ namespace Test
             //Console.WriteLine("----------------FavoritesInsert---------------");
-            //FavoritesDB fdb = new();
             //Favorites myFavorites = new Favorites() { UserID = users[3], CarID = cars[3] };
@@ -273,4 +272,5 @@ namespace Test
             carImages = carImagesDB.SelectAll();
-            foreach (CarImages ci in carImages)
+            for (int index = 0; index < carImages.Count; index++)
             {
+                CarImages ci = carImages[index];
                 Console.WriteLine($"the car is: {ci.CarID.Id},{ci.CarID.Model},{ci.CarID.Company},{ci.CarID.Price} and the car pic: {ci.ImageURL}");
@@ -332,4 +332,5 @@ namespace Test
             electricCars = electricCarsDB.SelectAll();
-            foreach (ElectricCars ec in electricCars)
+            for (int index = 0; index < electricCars.Count; index++)
             {
+                ElectricCars ec = electricCars[index];
                 Console.WriteLine($"the car is: {ec.Company.CompanyName},{ec.Model} the BatteryCapacity is: {ec.BatteryCapacity} the Range is: {ec.Range} the ChargingTimeInHours is: {ec.ChargingTime}");
@@ -349,3 +350,2 @@ namespace Test
             //Console.WriteLine("----------------ElectircCarsInsert---------------");
-            //ElectricCarsDB ecdb = new();
             //ElectricCars myElectricCars = new ElectricCars() { Company = companys[3], Model = "fsdfsdh", Price = 150000, CarYear = 2025, CarNumber = "12345678", Description = "Electric car", OwnerShip = "00", Kilometers = 0, IsSold = false, BatteryCapacity = 324, Range = 332, ChargingTime = "32" };
@@ -378,4 +378,5 @@ namespace Test
             sales = salesDB.SelectAll();
-            foreach (Sales s in sales)
+            for (int index = 0; index < sales.Count; index++)
             {
+                Sales s = sales[index];
                 Console.WriteLine($"the car is: {s.Company.CompanyName},{s.Model} the SalePrice is: {s.SalePrice} the SaleDate is: {s.SaleDate.Day}/{s.SaleDate.Month}/{s.SaleDate.Year}");
@@ -394,3 +395,2 @@ namespace Test
             //Console.WriteLine("----------------SaleInsert---------------");
-            //SalesDB sidb = new();
             //Sales mySales = new Sales() { Company = companys[3], Model = "fsdfsdh", Price = 150000, CarYear = 2025, CarNumber = "12345678", Description = "Electric car", OwnerShip = "01", Kilometers = 4567, IsSold = true, SaleDate = DateTime.Now, SalePrice = 31241 };
~~~

### CarDealership/TestApi/PasswordApiTests.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 9, 19, 23, 32 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.


### CarDealership/TestApi/Program.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 14, 33, 50, 52, 76, 78, 101, 118, 120, 144, 146, 169, 190, 192, 216, 218, 241, 266, 268, 292, 294, 328, 330, 352, 370, 372, 396, 398, 420, 439, 441, 465, 467, 490, 510, 512, 536, 538, 561, 589, 591, 615, 617, 639, 666, 668, 692, 694, 720, 722, 737, 739, 754, 756, 771, 773, 788, 790, 805, 807, 809, 824, 826, 841, 843, 858, 860 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 14 — חיבור מובנה של ASP.NET. פעולות בעלות שם מגדירות אימות, הרשאות, הגבלת קצב, טיפול בשגיאה וסינון הסיסמה גם בעצמים מקוננים.

**לפני ואחרי**

~~~diff
@@ -2,3 +2,2 @@ using Service;
 using System;
-using System.Linq;
 using System.Threading.Tasks;
@@ -35,4 +34,5 @@ namespace TestApi

-                foreach (Role r in roles)
+                for (int index = 0; index < roles.Count; index++)
                 {
+                    Role r = roles[index];
                     Console.WriteLine(r.Id + " " + r.RoleName);
@@ -53,4 +53,17 @@ namespace TestApi

-                myRole = roles.Single(
-                    r => r.RoleName == "TestRole" + test);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < roles.Count; index++)
+                    {
+                        Role r = roles[index];
+                        if (r.RoleName == "TestRole" + test)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in roles");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in roles");
+                    myRole = roles[match];
+                }

@@ -66,3 +79,17 @@ namespace TestApi

-                myRole = roles.Single(r => r.Id == myRole.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < roles.Count; index++)
+                    {
+                        Role r = roles[index];
+                        if (r.Id == myRole.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in roles");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in roles");
+                    myRole = roles[match];
+                }

@@ -75,4 +102,5 @@ namespace TestApi

-                foreach (Companys c in companys)
+                for (int index = 0; index < companys.Count; index++)
                 {
+                    Companys c = companys[index];
                     Console.WriteLine(c.Id + " " + c.CompanyName);
@@ -93,3 +121,17 @@ namespace TestApi

-                myCompany = companys.Single(c => c.CompanyName == "TestCompany" + test);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < companys.Count; index++)
+                    {
+                        Companys c = companys[index];
+                        if (c.CompanyName == "TestCompany" + test)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in companys");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in companys");
+                    myCompany = companys[match];
+                }

@@ -105,3 +147,17 @@ namespace TestApi

-                myCompany = companys.Single(c => c.Id == myCompany.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < companys.Count; index++)
+                    {
+                        Companys c = companys[index];
+                        if (c.Id == myCompany.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in companys");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in companys");
+                    myCompany = companys[match];
+                }

@@ -114,4 +170,5 @@ namespace TestApi

-                foreach (Users u in users)
+                for (int index = 0; index < users.Count; index++)
                 {
+                    Users u = users[index];
                     Console.WriteLine(u.Id + " " + u.Name);
@@ -136,3 +193,17 @@ namespace TestApi

-                myUser = users.Single(u => u.Email == test + "@example.com");
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < users.Count; index++)
+                    {
+                        Users u = users[index];
+                        if (u.Email == test + "@example.com")
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in users");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in users");
+                    myUser = users[match];
+                }

@@ -148,3 +219,17 @@ namespace TestApi

-                myUser = users.Single(u => u.Id == myUser.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < users.Count; index++)
+                    {
+                        Users u = users[index];
+                        if (u.Id == myUser.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in users");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in users");
+                    myUser = users[match];
+                }

@@ -157,4 +242,5 @@ namespace TestApi

-                foreach (Cars c in cars)
+                for (int index = 0; index < cars.Count; index++)
                 {
+                    Cars c = cars[index];
                     Console.WriteLine(c.Id + " " + c.Model);
@@ -183,3 +269,17 @@ namespace TestApi

-                myCar = cars.Single(c => c.CarNumber == number.ToString());
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < cars.Count; index++)
+                    {
+                        Cars c = cars[index];
+                        if (c.CarNumber == number.ToString())
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in cars");
+                    myCar = cars[match];
+                }

@@ -195,3 +295,17 @@ namespace TestApi

-                myCar = cars.Single(c => c.Id == myCar.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < cars.Count; index++)
+                    {
+                        Cars c = cars[index];
+                        if (c.Id == myCar.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in cars");
+                    myCar = cars[match];
+                }

@@ -217,4 +331,17 @@ namespace TestApi

-                secondCar = cars.Single(
-                    c => c.CarNumber == (number + 1).ToString());
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < cars.Count; index++)
+                    {
+                        Cars c = cars[index];
+                        if (c.CarNumber == (number + 1).ToString())
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in cars");
+                    secondCar = cars[match];
+                }

@@ -226,4 +353,5 @@ namespace TestApi

-                foreach (CarImages ci in carImages)
+                for (int index = 0; index < carImages.Count; index++)
                 {
+                    CarImages ci = carImages[index];
                     Console.WriteLine(ci.Id + " " + ci.ImageURL);
@@ -245,4 +373,17 @@ namespace TestApi

-                myImage = carImages.Single(
-                    ci => ci.ImageURL == "https://example.com/" + test + ".jpg");
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < carImages.Count; index++)
+                    {
+                        CarImages ci = carImages[index];
+                        if (ci.ImageURL == "https://example.com/" + test + ".jpg")
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in carImages");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in carImages");
+                    myImage = carImages[match];
+                }

@@ -258,3 +399,17 @@ namespace TestApi

-                myImage = carImages.Single(ci => ci.Id == myImage.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < carImages.Count; index++)
+                    {
+                        CarImages ci = carImages[index];
+                        if (ci.Id == myImage.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in carImages");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in carImages");
+                    myImage = carImages[match];
+                }

@@ -262,4 +417,2 @@ namespace TestApi

-
-
                 Console.WriteLine("---------- Favorites GET ----------");
@@ -268,4 +421,5 @@ namespace TestApi

-                foreach (Favorites f in favorites)
+                for (int index = 0; index < favorites.Count; index++)
                 {
+                    Favorites f = favorites[index];
                     Console.WriteLine(f.Id);
@@ -288,3 +442,17 @@ namespace TestApi

-                myFavorite = favorites.Single(f => f.UserID.Id == myUser.Id && f.CarID.Id == myCar.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < favorites.Count; index++)
+                    {
+                        Favorites f = favorites[index];
+                        if (f.UserID.Id == myUser.Id && f.CarID.Id == myCar.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in favorites");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in favorites");
+                    myFavorite = favorites[match];
+                }

@@ -300,3 +468,17 @@ namespace TestApi

-                myFavorite = favorites.Single(f => f.Id == myFavorite.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < favorites.Count; index++)
+                    {
+                        Favorites f = favorites[index];
+                        if (f.Id == myFavorite.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in favorites");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in favorites");
+                    myFavorite = favorites[match];
+                }

@@ -309,4 +491,5 @@ namespace TestApi

-                foreach (Inquiries i in inquiries)
+                for (int index = 0; index < inquiries.Count; index++)
                 {
+                    Inquiries i = inquiries[index];
                     Console.WriteLine(i.Id + " " + i.Message);
@@ -330,3 +513,17 @@ namespace TestApi

-                myInquiry = inquiries.Single(i => i.Message == "Test Message " + test);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < inquiries.Count; index++)
+                    {
+                        Inquiries i = inquiries[index];
+                        if (i.Message == "Test Message " + test)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in inquiries");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in inquiries");
+                    myInquiry = inquiries[match];
+                }

@@ -342,3 +539,17 @@ namespace TestApi

-                myInquiry = inquiries.Single(i => i.Id == myInquiry.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < inquiries.Count; index++)
+                    {
+                        Inquiries i = inquiries[index];
+                        if (i.Id == myInquiry.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in inquiries");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in inquiries");
+                    myInquiry = inquiries[match];
+                }

@@ -351,4 +562,5 @@ namespace TestApi

-                foreach (ElectricCars ec in electricCars)
+                for (int index = 0; index < electricCars.Count; index++)
                 {
+                    ElectricCars ec = electricCars[index];
                     Console.WriteLine(ec.Id + " " + ec.Model);
@@ -380,3 +592,17 @@ namespace TestApi

-                myElectricCar = electricCars.Single(ec => ec.CarNumber == (number + 2).ToString());
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < electricCars.Count; index++)
+                    {
+                        ElectricCars ec = electricCars[index];
+                        if (ec.CarNumber == (number + 2).ToString())
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in electricCars");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in electricCars");
+                    myElectricCar = electricCars[match];
+                }

@@ -392,3 +618,17 @@ namespace TestApi

-                myElectricCar = electricCars.Single(ec => ec.Id == myElectricCar.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < electricCars.Count; index++)
+                    {
+                        ElectricCars ec = electricCars[index];
+                        if (ec.Id == myElectricCar.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in electricCars");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in electricCars");
+                    myElectricCar = electricCars[match];
+                }

@@ -400,4 +640,5 @@ namespace TestApi

-                foreach (Sales s in sales)
+                for (int index = 0; index < sales.Count; index++)
                 {
+                    Sales s = sales[index];
                     Console.WriteLine(s.Id + " " + s.SalePrice);
@@ -407,5 +648,2 @@ namespace TestApi

-
-
-
                 Console.WriteLine("---------- Sales INSERT ----------");
@@ -431,3 +669,17 @@ namespace TestApi

-                mySale = sales.Single(s => s.CarNumber == (number + 3).ToString());
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < sales.Count; index++)
+                    {
+                        Sales s = sales[index];
+                        if (s.CarNumber == (number + 3).ToString())
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in sales");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in sales");
+                    mySale = sales[match];
+                }

@@ -443,3 +695,17 @@ namespace TestApi

-                mySale = sales.Single(s => s.Id == mySale.Id);
+                {
+                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
+                    int match = -1;
+                    for (int index = 0; index < sales.Count; index++)
+                    {
+                        Sales s = sales[index];
+                        if (s.Id == mySale.Id)
+                        {
+                            if (match != -1) throw new InvalidOperationException("Duplicate in sales");
+                            match = index;
+                        }
+                    }
+                    if (match == -1) throw new InvalidOperationException("Missing in sales");
+                    mySale = sales[match];
+                }

@@ -459,3 +725,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !favorites.Any(f => f.Id == myFavorite.Id));
+                bool favoritesDeleted = true;
+                for (int index = 0; index < favorites.Count; index++)
+                {
+                    Favorites f = favorites[index];
+                    if (f.Id == myFavorite.Id) favoritesDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + favoritesDeleted);

@@ -470,3 +742,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !inquiries.Any(i => i.Id == myInquiry.Id));
+                bool inquiriesDeleted = true;
+                for (int index = 0; index < inquiries.Count; index++)
+                {
+                    Inquiries i = inquiries[index];
+                    if (i.Id == myInquiry.Id) inquiriesDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + inquiriesDeleted);

@@ -481,3 +759,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !carImages.Any(ci => ci.Id == myImage.Id));
+                bool carImagesDeleted = true;
+                for (int index = 0; index < carImages.Count; index++)
+                {
+                    CarImages ci = carImages[index];
+                    if (ci.Id == myImage.Id) carImagesDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + carImagesDeleted);

@@ -492,3 +776,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !sales.Any(s => s.Id == mySale.Id));
+                bool salesDeleted = true;
+                for (int index = 0; index < sales.Count; index++)
+                {
+                    Sales s = sales[index];
+                    if (s.Id == mySale.Id) salesDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + salesDeleted);

@@ -503,3 +793,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !electricCars.Any(ec => ec.Id == myElectricCar.Id));
+                bool electricCarsDeleted = true;
+                for (int index = 0; index < electricCars.Count; index++)
+                {
+                    ElectricCars ec = electricCars[index];
+                    if (ec.Id == myElectricCar.Id) electricCarsDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + electricCarsDeleted);

@@ -516,5 +812,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " +
-                    !cars.Any(c => c.Id == myCar.Id ||
-                                   c.Id == secondCar.Id));
+                bool carsDeleted = true;
+                for (int index = 0; index < cars.Count; index++)
+                {
+                    Cars c = cars[index];
+                    if (c.Id == myCar.Id || c.Id == secondCar.Id) carsDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + carsDeleted);

@@ -529,3 +829,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !users.Any(u => u.Id == myUser.Id));
+                bool usersDeleted = true;
+                for (int index = 0; index < users.Count; index++)
+                {
+                    Users u = users[index];
+                    if (u.Id == myUser.Id) usersDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + usersDeleted);

@@ -540,3 +846,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !companys.Any(c => c.Id == myCompany.Id));
+                bool companysDeleted = true;
+                for (int index = 0; index < companys.Count; index++)
+                {
+                    Companys c = companys[index];
+                    if (c.Id == myCompany.Id) companysDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + companysDeleted);

@@ -551,3 +863,9 @@ namespace TestApi

-                Console.WriteLine("Deleted: " + !roles.Any(r => r.Id == myRole.Id));
+                bool rolesDeleted = true;
+                for (int index = 0; index < roles.Count; index++)
+                {
+                    Role r = roles[index];
+                    if (r.Id == myRole.Id) rolesDeleted = false;
+                }
+                Console.WriteLine("Deleted: " + rolesDeleted);
~~~

### CarDealership/ViewModel/AccountDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 33, 67 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 55 — בקרת מקביליות וזמן. נשמרת בקשה אחת לכל כתובת, נבדק תוקף האישור ותור המשלוח מוגבל. ברישום נשמר הסדר בין הבדיקה להוספה.
- שורות 35, 37, 43, 57, 59, 60, 79, 87, 89 — שחרור משאבים או שמירה של כמה פעולות במסד יחד גם במקרה של שגיאה.
- שורות 10, 21 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -5,13 +5,34 @@ namespace ViewModel;

-// Each operation owns its connection. No shared BaseDB command queues.
+// הסיסמה השמורה דרושה רק לבדיקה בשרת. למסך שולחים רק את User.
+public class StoredAccount
+{
+    public Account User { get; }
+    [System.Text.Json.Serialization.JsonIgnore]
+    public string Password { get; }
+
+    public StoredAccount(Account user, string password)
+    {
+        User = user;
+        Password = password;
+    }
+}
+
+// כל פעולה פותחת חיבור משלה. using סוגר אותו גם במקרה של שגיאה.
 [System.Runtime.Versioning.SupportedOSPlatform("windows")]
-public class AccountDB(string connectionString)
+public class AccountDB
 {
-    private static readonly object RegistrationLock = new();
+    private readonly string connectionString;
+
+    public AccountDB(string connectionString)
+    {
+        this.connectionString = connectionString;
+    }
+
+    private static readonly object RegistrationLock = new object();

-    public (Account User, string Password)? Find(string email)
+    public StoredAccount? Find(string email)
     {
-        using var connection = new OleDbConnection(connectionString);
+        using OleDbConnection connection = new OleDbConnection(connectionString);
         connection.Open();
-        using var cmd = new OleDbCommand("""
+        using OleDbCommand cmd = new OleDbCommand("""
             SELECT u.[Id], u.[Name], u.[Email], u.[Pass], r.[RoleName], u.[IsActive]
@@ -21,8 +42,8 @@ public class AccountDB(string connectionString)
         cmd.Parameters.AddWithValue("Email", email);
-        using var row = cmd.ExecuteReader();
-        if (!row.Read() || row[5] is not true || row.IsDBNull(3)) return null;
-        var user = new Account(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetString(4));
+        using OleDbDataReader row = cmd.ExecuteReader();
+        if (!row.Read() || row.IsDBNull(5) || !row.GetBoolean(5) || row.IsDBNull(3)) return null;
+        Account user = new Account(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetString(4));
         string password = row.GetString(3);
         if (row.Read()) return null;
-        return (user, password);
+        return new StoredAccount(user, password);
     }
@@ -32,8 +53,9 @@ public class AccountDB(string connectionString)
         if (!hash.StartsWith(PasswordStorage.Prefix)) return false;
+        // בקשה שנייה מחכה עד לסיום הבדיקה והשמירה של הראשונה.
         lock (RegistrationLock)
         {
-            using var connection = new OleDbConnection(connectionString);
+            using OleDbConnection connection = new OleDbConnection(connectionString);
             connection.Open();
-            using var transaction = connection.BeginTransaction();
-            using var cmd = new OleDbCommand(
+            using OleDbTransaction transaction = connection.BeginTransaction();
+            using OleDbCommand cmd = new OleDbCommand(
                 "SELECT Count(*) FROM [Users] WHERE LCase(Trim([Email])) = ?", connection, transaction);
@@ -44,3 +66,5 @@ public class AccountDB(string connectionString)
             cmd.CommandText = "SELECT [Id] FROM [Role] WHERE [RoleName]='User'";
-            int role = (int)(cmd.ExecuteScalar() ?? throw new InvalidOperationException("Missing User role"));
+            object? roleId = cmd.ExecuteScalar();
+            if (roleId == null) throw new InvalidOperationException("Missing User role");
+            int role = (int)roleId;
             cmd.CommandText = """
@@ -62,5 +86,5 @@ public class AccountDB(string connectionString)
         if (!hash.StartsWith(PasswordStorage.Prefix)) return false;
-        using var connection = new OleDbConnection(connectionString);
+        using OleDbConnection connection = new OleDbConnection(connectionString);
         connection.Open();
-        using var cmd = new OleDbCommand(
+        using OleDbCommand cmd = new OleDbCommand(
             "UPDATE [Users] SET [Pass]=? WHERE [Id]=? AND [Pass]=? AND [Email]=? AND [IsActive]=True", connection);
~~~

### CarDealership/ViewModel/BaseDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 118 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 83, 96, 109 — בדיקה של סוג העצם בלבד. היא מבדילה בין טבלאות בירושה, מזהה Users בסינון הפלט או מציגה רק סוג שגיאה ללא פרטים אישיים.
- שורות 118, 130, 131, 165, 169 — שחרור משאבים או שמירה של כמה פעולות במסד יחד גם במקרה של שגיאה.

**לפני ואחרי**

~~~diff
@@ -1,2 +1,2 @@
-﻿using Model;
+using Model;
 using System;
@@ -5,3 +5,2 @@ using System.Data;
 using System.Data.OleDb;
-using System.Linq;
 using System.Text;
@@ -14,9 +13,6 @@ namespace ViewModel

-       //protected static string connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\nirgo\\source\\repos\\Model\\ViewModel\\ExampleProject.accdb";
-        //C:\Users\User\source\repos\CarDealership\ViewModel\CarDealershipDataBase.accdb
-
-        protected static string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + System.IO.Path.GetFullPath(System.Reflection.Assembly.GetExecutingAssembly().Location
-        + "/../../../../../ViewModel/CarDealershipDataBase.accdb");
-
-
+        // גם השרת וגם תוכנית הבדיקות ניגשים לאותו קובץ מתוך תיקיית ההרצה.
+        protected static string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
+            System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory,
+                "../../../../ViewModel/CarDealershipDataBase.accdb"));

@@ -25,22 +21,3 @@ namespace ViewModel
         protected OleDbDataReader reader;
-        ////public static string Path()
-        ////{
-        ////    String[] args = Environment.GetCommandLineArgs();
-        ////    string s;
-        ////    if (args.Length == 1)
-        ////    {
-        ////        s = args[0];
-        ////    }
-        ////    else
-        ////    {
-        ////        s = args[1];
-        ////        s = s.Replace("/service:", "");
-        ////    }
-        ////    string[] st = s.Split('\\');
-        ////    int x = st.Length - 6;
-        ////    st[x] = "VViewModel";
-        ////    Array.Resize(ref st, x + 1);
-        ////    string str = String.Join('\\', st);
-        ////    return str;
-        ////}
+
         public BaseDB()
@@ -48,3 +25,6 @@ namespace ViewModel

-            connection ??= new OleDbConnection(connectionString);
+            if (connection == null)
+            {
+                connection = new OleDbConnection(connectionString);
+            }
             command = new OleDbCommand();
@@ -55,4 +35,2 @@ namespace ViewModel

-
-
         protected List<BaseEntity> Select()
@@ -90,4 +68,2 @@ namespace ViewModel

-
-
         protected virtual BaseEntity CreateModel(BaseEntity entity)
@@ -106,5 +82,5 @@ namespace ViewModel
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
+                deleted.Add(new ChangeEntity(this, entity));
             }
@@ -119,5 +95,5 @@ namespace ViewModel
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
+                inserted.Add(new ChangeEntity(this, entity));
             }
@@ -132,5 +108,5 @@ namespace ViewModel
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
+                updated.Add(new ChangeEntity(this, entity));
             }
@@ -141,3 +117,3 @@ namespace ViewModel
         {
-            OleDbTransaction trans = null;
+            OleDbTransaction? trans = null;
             int records_affected = 0;
@@ -156,25 +132,32 @@ namespace ViewModel

-                foreach (var entity in inserted)
+                for (int i = 0; i < inserted.Count; i++)
                 {
+                    ChangeEntity change = inserted[i];
                     command.Parameters.Clear();
-                    entity.CreateSql(entity.Entity, command); //cmd.CommandText = CreateInsertSQL(entity.Entity);
-                    records_affected += command.ExecuteNonQuery();
-
-                    command.CommandText = "Select @@Identity";
-                    entity.Entity.Id = (int)command.ExecuteScalar();
+                    change.Database.CreateInsertdSQL(change.Entity, command);
+                    records_affected = records_affected + command.ExecuteNonQuery();
+
+                    // בטבלת ההמשך שומרים את המספר שכבר התקבל מטבלת הרכבים.
+                    if (!(change.Database is ElectricCarsDB) && !(change.Database is SalesDB))
+                    {
+                        command.CommandText = "Select @@Identity";
+                        change.Entity.Id = (int)command.ExecuteScalar();
+                    }
                 }

-                foreach (var entity in updated)
+                for (int i = 0; i < updated.Count; i++)
                 {
+                    ChangeEntity change = updated[i];
                     command.Parameters.Clear();
-                    entity.CreateSql(entity.Entity, command);        //cmd.CommandText = CreateUpdateSQL(entity.Entity);
-                    records_affected += command.ExecuteNonQuery();
+                    change.Database.CreateUpdatedSQL(change.Entity, command);
+                    records_affected = records_affected + command.ExecuteNonQuery();
                 }

-                foreach (var entity in deleted)
+                for (int i = 0; i < deleted.Count; i++)
                 {
+                    ChangeEntity change = deleted[i];
                     command.Parameters.Clear();
-                    entity.CreateSql(entity.Entity, command);
+                    change.Database.CreateDeletedSQL(change.Entity, command);

-                    records_affected += command.ExecuteNonQuery();
+                    records_affected = records_affected + command.ExecuteNonQuery();
                 }
@@ -185,3 +168,3 @@ namespace ViewModel
             {
-                trans.Rollback();
+                if (trans != null) trans.Rollback();
                 throw new Exception(ex.Message + "\n SQL:" + command.CommandText);
@@ -205,2 +188 @@ namespace ViewModel
 }
-
~~~

### CarDealership/ViewModel/CarImagesDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 26 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -25,11 +24,13 @@ namespace ViewModel

-        static private CarImagesList list = new CarImagesList();

-        public static CarImages SelectById(int id)
+        public static CarImages? SelectById(int id)
         {
             CarImagesDB carImagesDB = new CarImagesDB();
-            list = carImagesDB.SelectAll();
+            CarImagesList list = carImagesDB.SelectAll();

-            CarImages ci = list.Find(item => item.Id == id);
-            return ci;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
~~~

### CarDealership/ViewModel/CarsDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 26 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,2 +1,2 @@
-﻿using Model;
+using Model;
 using System;
@@ -4,3 +4,2 @@ using System.Collections.Generic;
 using System.Data.OleDb;
-using System.Linq;
 using System.Text;
@@ -25,11 +24,13 @@ namespace ViewModel

-        static private CarsList list = new CarsList();

-        public static Cars SelectById(int id)
+        public static Cars? SelectById(int id)
         {
             CarsDB carsDB = new CarsDB();
-            list = carsDB.SelectAll();
+            CarsList list = carsDB.SelectAll();

-            Cars c = list.Find(item => item.Id == id);
-            return c;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
~~~

### CarDealership/ViewModel/ChangeEntity.cs

**לפני ואחרי**

~~~diff
@@ -1,8 +1,2 @@
-﻿using Model;
-using System;
-using System.Collections.Generic;
-using System.Linq;
-using System.Text;
-using System.Threading.Tasks;
-using System.Data.OleDb;
+using Model;

@@ -10,20 +4,14 @@ namespace ViewModel
 {
-    public delegate void CreateSql(BaseEntity entity,OleDbCommand command);
-
+    // זוכרים באיזו טבלה לטפל ואיזה עצם לשמור.
     public class ChangeEntity
     {
-        private BaseEntity entity;
-        private CreateSql createSql;
+        public BaseDB Database { get; }
+        public BaseEntity Entity { get; }

-        public ChangeEntity(CreateSql createSql, BaseEntity entity)
+        public ChangeEntity(BaseDB database, BaseEntity entity)
         {
-            this.createSql = createSql;
-            this.entity = entity;
+            Database = database;
+            Entity = entity;
         }
-
-        public BaseEntity Entity { get => entity; set => entity = value; }
-        public CreateSql CreateSql { get => createSql; set => createSql = value; }
     }
-
 }
-
~~~

### CarDealership/ViewModel/CompanysDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 25 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -24,11 +23,13 @@ namespace ViewModel

-        static private CompanysList list = new CompanysList();

-        public static Companys SelectById(int id)
+        public static Companys? SelectById(int id)
         {
             CompanysDB companysDB = new CompanysDB();
-            list = companysDB.SelectAll();
+            CompanysList list = companysDB.SelectAll();

-            Companys c = list.Find(item => item.Id == id);
-            return c;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
@@ -52,4 +53,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@cid", c.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@cid", c.Id));
             }
@@ -63,4 +64,4 @@ namespace ViewModel
                 string sqlStr = $"Insert INTO Companys (CompanyName) VALUES (@cName)";
-                command.CommandText = sqlStr ;
-                command.Parameters.Add(new OleDbParameter("@cName", c.CompanyName));
+                cmd.CommandText = sqlStr ;
+                cmd.Parameters.Add(new OleDbParameter("@cName", c.CompanyName));
             }
@@ -77,5 +78,5 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@CompanyName", c.CompanyName));
-                command.Parameters.Add(new OleDbParameter("@ID", c.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@CompanyName", c.CompanyName));
+                cmd.Parameters.Add(new OleDbParameter("@ID", c.Id));
             }
~~~

### CarDealership/ViewModel/ElectricCarsDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 12 — המילה new כאן מבדילה בין פעולת הבחירה של מחלקת הבת לבין הפעולה של CarsDB שמחזירה רשימת רכבים רגילה.
- שורות 59, 87, 109 — בדיקה של סוג העצם בלבד. היא מבדילה בין טבלאות בירושה, מזהה Users בסינון הפלט או מציגה רק סוג שגיאה ללא פרטים אישיים.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -12,3 +11,3 @@ namespace ViewModel
     {
-        public ElectricCarsList SelectAll()
+        public new ElectricCarsList SelectAll()
         {
@@ -29,3 +28,2 @@ namespace ViewModel

-        static private ElectricCarsList list = new ElectricCarsList();

@@ -47,10 +45,9 @@ namespace ViewModel
             {
-                string sqlStr = $"UPDATE ElectricCars SET BatteryCapacity = @BatteryCapacity , Range = @Range , ChargingTime = @ChargingTime WHERE ID=@ID";
-
-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@OwnerShip", ec.OwnerShip));
-                command.Parameters.Add(new OleDbParameter("@Kilometers", ec.Kilometers));
-                command.Parameters.Add(new OleDbParameter("@BatteryCapacity", ec.BatteryCapacity));
-                command.Parameters.Add(new OleDbParameter("@Range", ec.Range));
-                command.Parameters.Add(new OleDbParameter("@ChargingTime", ec.ChargingTime));
+                string sqlStr = $"UPDATE ElectricCars SET BatteryCapacity = @BatteryCapacity , [Range] = @Range , ChargingTime = @ChargingTime WHERE ID=@ID";
+
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@BatteryCapacity", ec.BatteryCapacity));
+                cmd.Parameters.Add(new OleDbParameter("@Range", ec.Range));
+                cmd.Parameters.Add(new OleDbParameter("@ChargingTime", ec.ChargingTime));
+                cmd.Parameters.Add(new OleDbParameter("@ID", ec.Id));
             }
@@ -61,6 +58,6 @@ namespace ViewModel
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
-                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
+                updated.Add(new ChangeEntity(this, entity));
+                updated.Add(new ChangeEntity(new CarsDB(), entity));
             }
@@ -86,11 +83,8 @@ namespace ViewModel

-
-
-
         public override void Insert(BaseEntity entity)
         {
-            BaseEntity reqEntity = this.NewEntity();
-
-                inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
-                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
+            // מוסיפים קודם רכב רגיל ואחר כך את הפרטים המיוחדים עם אותו מזהה.
+            if (entity == null || entity.GetType() != NewEntity().GetType()) return;
+            inserted.Add(new ChangeEntity(new CarsDB(), entity));
+            inserted.Add(new ChangeEntity(this, entity));
         }
@@ -104,4 +98,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@ecid", ec.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@ecid", ec.Id));
             }
@@ -111,9 +105,9 @@ namespace ViewModel

-        public virtual void Delete(BaseEntity entity)
+        public override void Delete(BaseEntity entity)
         {
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
-                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
+                deleted.Add(new ChangeEntity(this, entity));
+                deleted.Add(new ChangeEntity(new CarsDB(), entity));
             }
~~~

### CarDealership/ViewModel/FavoritesDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 26 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -25,11 +24,13 @@ namespace ViewModel

-        static private FavoritesList list = new FavoritesList();

-        public static Favorites SelectById(int id)
+        public static Favorites? SelectById(int id)
         {
             FavoritesDB favoritesDB = new FavoritesDB();
-            list = favoritesDB.SelectAll();
+            FavoritesList list = favoritesDB.SelectAll();

-            Favorites f = list.Find(item => item.Id == id);
-            return f;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
@@ -53,4 +54,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@fid", f.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@fid", f.Id));
             }
~~~

### CarDealership/ViewModel/InquiriesDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 27 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,5 +1,4 @@
-﻿using Model;
+using Model;
 using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -26,11 +25,13 @@ namespace ViewModel

-        static private InquiriesList list = new InquiriesList();

-        public static Inquiries SelectById(int id)
+        public static Inquiries? SelectById(int id)
         {
             InquiriesDB inquiriesDB = new InquiriesDB();
-            list = inquiriesDB.SelectAll();
+            InquiriesList list = inquiriesDB.SelectAll();

-            Inquiries i = list.Find(item => item.Id == id);
-            return i;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
@@ -57,4 +58,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@iid", i.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@iid", i.Id));
             }
@@ -72,7 +73,7 @@ namespace ViewModel

-                command.CommandText = sqlStr;
+                cmd.CommandText = sqlStr;

-                command.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
-                command.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
-                command.Parameters.Add(new OleDbParameter("@Message", i.Message));
+                cmd.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
+                cmd.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
+                cmd.Parameters.Add(new OleDbParameter("@Message", i.Message));

@@ -80,5 +81,3 @@ namespace ViewModel
                 dateParam.Value = i.Inquiriesdate;
-                command.Parameters.Add(dateParam);
-
-                command.Parameters.Add(new OleDbParameter("@ID", i.Id));
+                cmd.Parameters.Add(dateParam);
             }
@@ -97,7 +96,7 @@ namespace ViewModel

-                command.CommandText = sqlStr;
+                cmd.CommandText = sqlStr;

-                command.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
-                command.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
-                command.Parameters.Add(new OleDbParameter("@Message", i.Message));
+                cmd.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
+                cmd.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
+                cmd.Parameters.Add(new OleDbParameter("@Message", i.Message));

@@ -105,5 +104,5 @@ namespace ViewModel
                 dateParam.Value = i.Inquiriesdate;
-                command.Parameters.Add(dateParam);
+                cmd.Parameters.Add(dateParam);

-                command.Parameters.Add(new OleDbParameter("@ID", i.Id));
+                cmd.Parameters.Add(new OleDbParameter("@ID", i.Id));
             }
~~~

### CarDealership/ViewModel/PasswordStorage.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 14, 23 — ספריית האבטחה יוצרת גיבוב או קוד אקראי ומבצעת אימות. השארנו אותה כדי להימנע ממימוש אבטחה ידני.


### CarDealership/ViewModel/RoleDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 25 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -1,4 +1,3 @@
-﻿using System;
+using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -24,11 +23,13 @@ namespace ViewModel

-        static private RoleList list = new RoleList();

-        public static Role SelectById(int id)
+        public static Role? SelectById(int id)
         {
             RoleDB roleDB = new RoleDB();
-            list = roleDB.SelectAll();
+            RoleList list = roleDB.SelectAll();

-            Role r = list.Find(item => item.Id == id);
-            return r;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
@@ -51,4 +52,4 @@ namespace ViewModel

-                command.CommandText = sqlStr ;
-                command.Parameters.Add(new OleDbParameter("@rid", r.Id));
+                cmd.CommandText = sqlStr ;
+                cmd.Parameters.Add(new OleDbParameter("@rid", r.Id));
             }
@@ -62,4 +63,4 @@ namespace ViewModel
                 string sqlStr = $"Insert INTO Role (RoleName) VALUES (@rName)";
-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@rName", r.RoleName));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@rName", r.RoleName));
             }
@@ -74,5 +75,5 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@UserID", r.RoleName));
-                command.Parameters.Add(new OleDbParameter("@ID", r.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@UserID", r.RoleName));
+                cmd.Parameters.Add(new OleDbParameter("@ID", r.Id));
             }
~~~

### CarDealership/ViewModel/SalesDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 12 — המילה new כאן מבדילה בין פעולת הבחירה של מחלקת הבת לבין הפעולה של CarsDB שמחזירה רשימת רכבים רגילה.
- שורות 62, 90, 111 — בדיקה של סוג העצם בלבד. היא מבדילה בין טבלאות בירושה, מזהה Users בסינון הפלט או מציגה רק סוג שגיאה ללא פרטים אישיים.

**לפני ואחרי**

~~~diff
@@ -1,2 +1,2 @@
-﻿using Model;
+using Model;
 using System;
@@ -4,4 +4,2 @@ using System.Collections.Generic;
 using System.Data.OleDb;
-using System.Linq;
-using System.Reflection;
 using System.Text;
@@ -13,3 +11,3 @@ namespace ViewModel
     {
-        public SalesList SelectAll()
+        public new SalesList SelectAll()
         {
@@ -29,3 +27,11 @@ namespace ViewModel

-        static private SalesList list = new SalesList();
+
+        protected override BaseEntity CreateModel(BaseEntity entity)
+        {
+            // מחלקת האב קוראת את פרטי הרכב. כאן מוסיפים את פרטי המכירה.
+            Sales sale = (Sales)base.CreateModel(entity);
+            if (reader["SalePrice"] != DBNull.Value) sale.SalePrice = Convert.ToInt32(reader["SalePrice"]);
+            if (reader["SaleDate"] != DBNull.Value) sale.SaleDate = Convert.ToDateTime(reader["SaleDate"]);
+            return sale;
+        }

@@ -55,6 +61,6 @@ namespace ViewModel
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
-                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
+                updated.Add(new ChangeEntity(this, entity));
+                updated.Add(new ChangeEntity(new CarsDB(), entity));
             }
@@ -82,6 +88,6 @@ namespace ViewModel
         {
-            BaseEntity reqEntity = this.NewEntity();
-
-            inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
-            inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
+            // מוסיפים קודם רכב רגיל ואחר כך את הפרטים המיוחדים עם אותו מזהה.
+            if (entity == null || entity.GetType() != NewEntity().GetType()) return;
+            inserted.Add(new ChangeEntity(new CarsDB(), entity));
+            inserted.Add(new ChangeEntity(this, entity));
         }
@@ -94,4 +100,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@sid", s.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@sid", s.Id));
             }
@@ -101,9 +107,9 @@ namespace ViewModel

-        public virtual void Delete(BaseEntity entity)
+        public override void Delete(BaseEntity entity)
         {
             BaseEntity reqEntity = this.NewEntity();
-            if (entity != null & entity.GetType() == reqEntity.GetType())
+            if (entity != null && entity.GetType() == reqEntity.GetType())
             {
-                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
-                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
+                deleted.Add(new ChangeEntity(this, entity));
+                deleted.Add(new ChangeEntity(new CarsDB(), entity));
             }
@@ -111,11 +117,2 @@ namespace ViewModel

-
-
-
-
-
-
-
-
-
     }
~~~

### CarDealership/ViewModel/UsersDB.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 25 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -2,3 +2,2 @@ using System;
 using System.Collections.Generic;
-using System.Linq;
 using System.Text;
@@ -24,11 +23,13 @@ namespace ViewModel

-        static private UsersList list = new UsersList();

-        public static Users SelectById(int id)
+        public static Users? SelectById(int id)
         {
             UsersDB userDB = new UsersDB();
-            list = userDB.SelectAll();
+            UsersList list = userDB.SelectAll();

-            Users u = list.Find(item => item.Id == id);
-            return u;
+            for (int index = 0; index < list.Count; index++)
+            {
+                if (list[index].Id == id) return list[index];
+            }
+            return null;
         }
@@ -56,4 +57,4 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@ID", u.Id));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@ID", u.Id));
             }
@@ -69,8 +70,8 @@ namespace ViewModel

-                command.CommandText = sqlStr;
-                command.Parameters.Add(new OleDbParameter("@Name", u.Name));
-                command.Parameters.Add(new OleDbParameter("@Email", u.Email));
-                command.Parameters.Add(new OleDbParameter("@Pass", CheckedHash(u)));
-                command.Parameters.Add(new OleDbParameter("@RoleID", u.RoleID.Id));
-                command.Parameters.Add(new OleDbParameter("@IsActive", u.IsActive));
+                cmd.CommandText = sqlStr;
+                cmd.Parameters.Add(new OleDbParameter("@Name", u.Name));
+                cmd.Parameters.Add(new OleDbParameter("@Email", u.Email));
+                cmd.Parameters.Add(new OleDbParameter("@Pass", CheckedHash(u)));
+                cmd.Parameters.Add(new OleDbParameter("@RoleID", u.RoleID.Id));
+                cmd.Parameters.Add(new OleDbParameter("@IsActive", u.IsActive));

@@ -96,4 +97,4 @@ namespace ViewModel
                 string sqlStr = "UPDATE [Users] SET [Name] = ?, [Email] = ?, ";
-                if (changePassword) sqlStr += "[Pass] = ?, ";
-                sqlStr += "[RoleID] = ?, [IsActive] = ? WHERE [ID] = ?";
+                if (changePassword) sqlStr = sqlStr + "[Pass] = ?, ";
+                sqlStr = sqlStr + "[RoleID] = ?, [IsActive] = ? WHERE [ID] = ?";
~~~

### CarDealership/WebApplication1/Controllers/ApiDelete.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 8, 9, 13, 15, 23, 24, 32, 40, 48, 56, 64, 72, 80 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -90,2 +90 @@ namespace WebApplication1.Controllers
 }
-
~~~

### CarDealership/WebApplication1/Controllers/ApiInsert.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 8, 9, 12, 13, 21, 22, 33, 41, 49, 57, 65, 73, 81 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.


### CarDealership/WebApplication1/Controllers/ApiSelect.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 8, 9, 12, 13, 21, 28, 35, 42, 49, 56, 63, 70 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -77,6 +77,3 @@ namespace WebApplication1.Controllers

-
-
     }
 }
-
~~~

### CarDealership/WebApplication1/Controllers/ApiUpdate.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 27 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 8, 9, 12, 14, 22, 23, 38, 46, 54, 62, 70, 78, 86 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -26,3 +26,3 @@ namespace WebApplication1.Controllers
             UsersDB usersDB = new UsersDB();
-            var current = UsersDB.SelectById(users.Id);
+            Users? current = UsersDB.SelectById(users.Id);
             if (current == null) return 0;
~~~

### CarDealership/WebApplication1/Controllers/AuthController.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 32, 44, 47, 84, 95, 106, 119, 120, 121, 122 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 42, 76, 104, 110, 130, 132 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 76, 110, 119, 120, 121, 122, 132 — חיבור מובנה של ASP.NET. פעולות בעלות שם מגדירות אימות, הרשאות, הגבלת קצב, טיפול בשגיאה וסינון הסיסמה גם בעצמים מקוננים.
- שורות 12, 13, 14, 15, 28, 29, 40, 41, 80, 81, 91, 92, 102, 103, 114, 115, 129 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -36,3 +36,3 @@ public class AuthController : ControllerBase
         db.Register(request.Name, request.Email, hash);
-        return Ok(new AccountResult("אם הכתובת חדשה, החשבון נוצר. אפשר להתחבר", Success: true));
+        return Ok(new AccountResult("אם הכתובת חדשה, החשבון נוצר. אפשר להתחבר", success: true));
     }
@@ -46,3 +46,3 @@ public class AuthController : ControllerBase
         AccountResult denied = new AccountResult("פרטי ההתחברות שגויים או שהחשבון אינו פעיל");
-        var found = db.Find(request.Email);
+        StoredAccount? found = db.Find(request.Email);
         if (found == null)
@@ -53,4 +53,4 @@ public class AuthController : ControllerBase
         }
-        Account user = found.Value.User;
-        string stored = found.Value.Password;
+        Account user = found.User;
+        string stored = found.Password;
         if (stored.StartsWith(PasswordStorage.Prefix, StringComparison.Ordinal))
@@ -87,3 +87,3 @@ public class AuthController : ControllerBase
             return StatusCode(503, new AccountResult("שירות הדוא״ל אינו זמין כרגע. יש לבדוק את הגדרות השרת"));
-        return Ok(new AccountResult("אם קיים חשבון פעיל בכתובת זו, יישלח קוד לעשר דקות", Success: true));
+        return Ok(new AccountResult("אם קיים חשבון פעיל בכתובת זו, יישלח קוד לעשר דקות", success: true));
     }
@@ -115,5 +115,14 @@ public class AuthController : ControllerBase
     [HttpGet("me")]
-    public IActionResult Me() => Ok(new Account(
-        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
-        User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Email)!, User.FindFirstValue(ClaimTypes.Role)!));
+    public IActionResult Me()
+    {
+        // הפרטים מגיעים מהכניסה שאומתה בשרת.
+        string? number = User.FindFirstValue(ClaimTypes.NameIdentifier);
+        string? name = User.FindFirstValue(ClaimTypes.Name);
+        string? email = User.FindFirstValue(ClaimTypes.Email);
+        string? role = User.FindFirstValue(ClaimTypes.Role);
+        int id;
+        if (!int.TryParse(number, out id)) return Unauthorized();
+        if (name == null || email == null || role == null) return Unauthorized();
+        return Ok(new Account(id, name, email, role));
+    }

@@ -123,3 +132,3 @@ public class AuthController : ControllerBase
         await HttpContext.SignOutAsync();
-        return Ok(new AccountResult("התנתקת בהצלחה", Success: true));
+        return Ok(new AccountResult("התנתקת בהצלחה", success: true));
     }
~~~

### CarDealership/WebApplication1/PasswordReset.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 26, 36 — הממשק מאפשר לבחור מימוש של השירות בלי לשנות את המסכים או את קוד האיפוס.
- שורות 69, 89, 93, 132, 163, 169, 179 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 81, 83, 85, 107 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 122 — בדיקה של סוג העצם בלבד. היא מבדילה בין טבלאות בירושה, מזהה Users בסינון הפלט או מציגה רק סוג שגיאה ללא פרטים אישיים.
- שורות 10, 27, 28, 32, 33, 36, 58, 69, 74, 81, 83, 87, 89, 100, 109, 116, 130, 132, 161, 163, 176, 179 — בקרת מקביליות וזמן. נשמרת בקשה אחת לכל כתובת, נבדק תוקף האישור ותור המשלוח מוגבל. ברישום נשמר הסדר בין הבדיקה להוספה.
- שורות 34, 47, 99, 135, 147, 164 — ספריית האבטחה יוצרת גיבוב או קוד אקראי ומבצעת אימות. השארנו אותה כדי להימנע ממימוש אבטחה ידני.
- שורות 122 — חיבור מובנה של ASP.NET. פעולות בעלות שם מגדירות אימות, הרשאות, הגבלת קצב, טיפול בשגיאה וסינון הסיסמה גם בעצמים מקוננים.

**לפני ואחרי**

~~~diff
@@ -28,3 +28,5 @@ public class PasswordReset : BackgroundService
     private readonly ILogger<PasswordReset> logger;
+    // הנעילה מונעת משתי בקשות להשתמש באותו אישור בו זמנית.
     private readonly object gate = new object();
+    // לכל כתובת יש בקשה אחת. התור מחזיק לכל היותר 50 בקשות שמחכות למשלוח.
     private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
@@ -90,5 +92,5 @@ public class PasswordReset : BackgroundService
             {
-                var found = db.Find(email);
+                StoredAccount? found = db.Find(email);
                 if (found == null) continue;
-                Account account = found.Value.User;
+                Account account = found.User;
                 string destination = account.Email.Trim().ToLowerInvariant();
@@ -102,3 +104,3 @@ public class PasswordReset : BackgroundService
                     item.Name = account.Name;
-                    item.Stamp = Stamp(found.Value.Password);
+                    item.Stamp = Stamp(found.Password);
                 }
@@ -148,3 +150,3 @@ public class PasswordReset : BackgroundService
             item.Until = clock.GetUtcNow().AddMinutes(5);
-            return new AccountResult("הקוד אומת", Success: true)
+            return new AccountResult("הקוד אומת", success: true)
                 { ResetToken = token, VerifiedName = item.Name };
@@ -166,7 +168,7 @@ public class PasswordReset : BackgroundService

-        var found = db.Find(request.Email);
-        if (found == null || found.Value.User.Id != item.Id || Stamp(found.Value.Password) != item.Stamp)
+        StoredAccount? found = db.Find(request.Email);
+        if (found == null || found.User.Id != item.Id || Stamp(found.Password) != item.Stamp)
             return invalid;
         PasswordCheck check = new PasswordCheck(request.Password, request.ConfirmPassword,
-            found.Value.User.Name, request.Email);
+            found.User.Name, request.Email);
         if (check.Error != null) return new AccountResult(check.Error);
@@ -180,5 +182,5 @@ public class PasswordReset : BackgroundService
         }
-        if (!db.UpgradePassword(item.Id, found.Value.Password, hash, found.Value.User.Email))
+        if (!db.UpgradePassword(item.Id, found.Password, hash, found.User.Email))
             return invalid;
-        return new AccountResult("הסיסמה שונתה בהצלחה. אפשר להתחבר", Success: true);
+        return new AccountResult("הסיסמה שונתה בהצלחה. אפשר להתחבר", success: true);
     }
~~~

### CarDealership/WebApplication1/Program.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 32 — הממשק מאפשר לבחור מימוש של השירות בלי לשנות את המסכים או את קוד האיפוס.
- שורות 84, 104, 110, 118 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 102, 108, 114, 123, 126, 129, 132, 135, 163, 166, 170, 180 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 76 — בדיקה של סוג העצם בלבד. היא מבדילה בין טבלאות בירושה, מזהה Users בסינון הפלט או מציגה רק סוג שגיאה ללא פרטים אישיים.
- שורות 31 — בקרת מקביליות וזמן. נשמרת בקשה אחת לכל כתובת, נבדק תוקף האישור ותור המשלוח מוגבל. ברישום נשמר הסדר בין הבדיקה להוספה.
- שורות 166 — פעולת הרחבה מובנית של ‎.NET להמרה בין JSON לעצמים בפרוטוקול הקיים.
- שורות 29, 31, 32, 33, 35, 36, 37, 38, 39, 40, 41, 42, 45, 46, 48, 49, 51, 52, 53, 54, 55, 56, 57, 63, 69, 70, 74, 80, 96, 97, 98, 110, 116, 117, 119, 120, 121, 126, 132, 142, 143, 160, 170 — חיבור מובנה של ASP.NET. פעולות בעלות שם מגדירות אימות, הרשאות, הגבלת קצב, טיפול בשגיאה וסינון הסיסמה גם בעצמים מקוננים.
- שורות 12 — הסימון מספק למסגרת מידע על נתיב, הרשאה, מגבלת בקשות, תמיכת Windows או הסתרה בפלט.

**לפני ואחרי**

~~~diff
@@ -1,2 +1,4 @@
 using WebApplication1;
+using Microsoft.AspNetCore.Authentication;
+using System.Threading.RateLimiting;
 using System.Data.OleDb;
@@ -11,26 +13,63 @@ using ViewModel;

-if (!OperatingSystem.IsWindows())
-    throw new PlatformNotSupportedException("The Access database requires Windows and Microsoft ACE.");
-
-var builder = WebApplication.CreateBuilder(args);
-var database = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
-    "../../../../ViewModel/CarDealershipDataBase.accdb"));
-var connection = new OleDbConnectionStringBuilder
-{
-    Provider = "Microsoft.ACE.OLEDB.12.0",
-    DataSource = database
-};
-builder.Services.AddSingleton(new AccountDB(connection.ConnectionString));
-
-builder.Services.AddSingleton(TimeProvider.System);
-builder.Services.AddSingleton<IResetMail, ResetMail>();
-builder.Services.AddSingleton<PasswordReset>();
-// אותה מחלקה מקבלת בקשות ושולחת דואר ברקע.
-builder.Services.AddHostedService(provider => provider.GetRequiredService<PasswordReset>());
-
-// מונעים החזרת שדה הסיסמה גם באובייקט משתמש שנמצא בתוך מכירה או מועדף.
-builder.Services.AddControllers().AddJsonOptions(options =>
+public class Program
 {
-    var resolver = new DefaultJsonTypeInfoResolver();
-    resolver.Modifiers.Add(type =>
+    public static void Main(string[] args)
+    {
+        if (!OperatingSystem.IsWindows())
+            throw new PlatformNotSupportedException("The Access database requires Windows and Microsoft ACE.");
+
+        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
+        string database = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
+            "../../../../ViewModel/CarDealershipDataBase.accdb"));
+        OleDbConnectionStringBuilder connection = new OleDbConnectionStringBuilder
+        {
+            Provider = "Microsoft.ACE.OLEDB.12.0",
+            DataSource = database
+        };
+        builder.Services.AddSingleton(new AccountDB(connection.ConnectionString));
+
+        builder.Services.AddSingleton(TimeProvider.System);
+        builder.Services.AddSingleton<IResetMail, ResetMail>();
+        builder.Services.AddSingleton<PasswordReset>();
+        // משתמשים באותו עצם גם לבקשות האיפוס וגם למשלוח הדואר ברקע.
+        builder.Services.AddHostedService<PasswordReset>(GetResetService);
+        builder.Services.AddControllers().AddJsonOptions(ConfigureJson);
+        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
+            .AddCookie(ConfigureCookie);
+        builder.Services.AddAuthorization();
+        builder.Services.AddRateLimiter(ConfigureLimits);
+        builder.Services.AddEndpointsApiExplorer();
+        builder.Services.AddSwaggerGen();
+
+        WebApplication app = builder.Build();
+        app.UseExceptionHandler(ConfigureError);
+        if (app.Environment.IsDevelopment())
+        {
+            app.UseSwagger();
+            app.UseSwaggerUI();
+        }
+        app.Use(RequireHttps);
+        app.UseRouting();
+        app.UseRateLimiter();
+        app.UseAuthentication();
+        app.UseAuthorization();
+        app.MapControllers();
+        app.Run();
+
+    }
+
+    private static PasswordReset GetResetService(IServiceProvider provider)
+    {
+        return provider.GetRequiredService<PasswordReset>();
+    }
+
+    // השרת יכול לקבל סיסמה אבל אסור לו לשלוח אותה בחזרה, גם בתוך רשימת מכירות.
+    private static void ConfigureJson(Microsoft.AspNetCore.Mvc.JsonOptions options)
+    {
+        DefaultJsonTypeInfoResolver resolver = new DefaultJsonTypeInfoResolver();
+        resolver.Modifiers.Add(HidePassword);
+        options.JsonSerializerOptions.TypeInfoResolver = resolver;
+    }
+
+    private static void HidePassword(JsonTypeInfo type)
     {
@@ -40,9 +79,12 @@ builder.Services.AddControllers().AddJsonOptions(options =>
             if (type.Properties[i].Name.Equals("Pass", StringComparison.OrdinalIgnoreCase))
-                type.Properties[i].ShouldSerialize = (_, _) => false;
+                type.Properties[i].ShouldSerialize = SkipPassword;
         }
-    });
-    options.JsonSerializerOptions.TypeInfoResolver = resolver;
-});
-builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
-    .AddCookie(options =>
+    }
+
+    private static bool SkipPassword(object user, object? value)
+    {
+        return false;
+    }
+
+    private static void ConfigureCookie(CookieAuthenticationOptions options)
     {
@@ -53,30 +95,53 @@ builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationSc
         options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
-        options.Events.OnValidatePrincipal = context =>
-        {
-            var principal = context.Principal!;
-            var db = context.HttpContext.RequestServices.GetRequiredService<AccountDB>();
-            PasswordReset reset = context.HttpContext.RequestServices.GetRequiredService<PasswordReset>();
-            var found = db.Find(principal.FindFirstValue(ClaimTypes.Email)!.Trim().ToLowerInvariant());
-            if (found == null || reset.Stamp(found.Value.Password) != principal.FindFirstValue("password-version")
-                || found.Value.User.Id.ToString() != principal.FindFirstValue(ClaimTypes.NameIdentifier)
-                || found.Value.User.Role != principal.FindFirstValue(ClaimTypes.Role))
-                context.RejectPrincipal();
-            return Task.CompletedTask;
-        };
-        options.Events.OnRedirectToLogin = context =>
+        options.Events.OnValidatePrincipal = CheckSession;
+        options.Events.OnRedirectToLogin = LoginRequired;
+        options.Events.OnRedirectToAccessDenied = AccessDenied;
+    }
+
+    // בודקים שוב את התפקיד ואת גרסת הסיסמה כדי לבטל כניסה ישנה אחרי שינוי.
+    private static Task CheckSession(CookieValidatePrincipalContext context)
+    {
+        ClaimsPrincipal? principal = context.Principal;
+        if (principal == null)
         {
-            context.Response.StatusCode = 401;
+            context.RejectPrincipal();
             return Task.CompletedTask;
-        };
-        options.Events.OnRedirectToAccessDenied = context =>
+        }
+        string? email = principal.FindFirstValue(ClaimTypes.Email);
+        if (string.IsNullOrWhiteSpace(email))
         {
-            context.Response.StatusCode = 403;
+            context.RejectPrincipal();
             return Task.CompletedTask;
-        };
-    });
-builder.Services.AddAuthorization();
-builder.Services.AddRateLimiter(options =>
-{
-    options.RejectionStatusCode = 429;
-    options.AddFixedWindowLimiter("reset", limit =>
+        }
+        AccountDB db = context.HttpContext.RequestServices.GetRequiredService<AccountDB>();
+        PasswordReset reset = context.HttpContext.RequestServices.GetRequiredService<PasswordReset>();
+        StoredAccount? found = db.Find(email.Trim().ToLowerInvariant());
+        if (found == null || reset.Stamp(found.Password) != principal.FindFirstValue("password-version")
+            || found.User.Id.ToString() != principal.FindFirstValue(ClaimTypes.NameIdentifier)
+            || found.User.Role != principal.FindFirstValue(ClaimTypes.Role))
+            context.RejectPrincipal();
+        return Task.CompletedTask;
+    }
+
+    private static Task LoginRequired(RedirectContext<CookieAuthenticationOptions> context)
+    {
+        context.Response.StatusCode = 401;
+        return Task.CompletedTask;
+    }
+
+    private static Task AccessDenied(RedirectContext<CookieAuthenticationOptions> context)
+    {
+        context.Response.StatusCode = 403;
+        return Task.CompletedTask;
+    }
+
+    // שומרים על שתי מכסות נפרדות של בקשות בדקה.
+    private static void ConfigureLimits(RateLimiterOptions options)
+    {
+        options.RejectionStatusCode = 429;
+        options.AddFixedWindowLimiter("reset", ResetLimit);
+        options.AddFixedWindowLimiter("accounts", AccountLimit);
+    }
+
+    private static void ResetLimit(FixedWindowRateLimiterOptions limit)
     {
@@ -84,4 +149,5 @@ builder.Services.AddRateLimiter(options =>
         limit.Window = TimeSpan.FromMinutes(1);
-    });
-    options.AddFixedWindowLimiter("accounts", limit =>
+    }
+
+    private static void AccountLimit(FixedWindowRateLimiterOptions limit)
     {
@@ -89,36 +155,28 @@ builder.Services.AddRateLimiter(options =>
         limit.Window = TimeSpan.FromMinutes(1);
-    });
-});
-builder.Services.AddEndpointsApiExplorer();
-builder.Services.AddSwaggerGen();
+    }

-var app = builder.Build();
-app.UseExceptionHandler(handler => handler.Run(async context =>
-{
-    context.Response.StatusCode = 500;
-    await context.Response.WriteAsJsonAsync(new AccountResult("שגיאת שרת. יש לבדוק את החיבור למסד הנתונים"));
-}));
-if (app.Environment.IsDevelopment())
-{
-    app.UseSwagger();
-    app.UseSwaggerUI();
-}
-// לא מעבירים סיסמאות ב־HTTP ולא מסתמכים על כותרת שמספק הלקוח.
-app.Use(async (context, next) =>
-{
-    PathString path = context.Request.Path;
-    if (!context.Request.IsHttps && (path.StartsWithSegments("/api/auth") ||
-        path.StartsWithSegments("/api/ApiInsert/InsertUsers") ||
-        path.StartsWithSegments("/api/ApiUpdate/UpdateUsers")))
+    private static void ConfigureError(IApplicationBuilder handler)
     {
-        context.Response.StatusCode = StatusCodes.Status400BadRequest;
-        return;
+        handler.Run(ShowError);
     }
-    await next();
-});
-app.UseRouting();
-app.UseRateLimiter();
-app.UseAuthentication();
-app.UseAuthorization();
-app.MapControllers();
-app.Run();
+
+    private static async Task ShowError(HttpContext context)
+    {
+        context.Response.StatusCode = 500;
+        await context.Response.WriteAsJsonAsync(new AccountResult("שגיאת שרת. יש לבדוק את החיבור למסד הנתונים"));
+    }
+
+    // לא מעבירים סיסמאות בחיבור שאינו מוצפן.
+    private static async Task RequireHttps(HttpContext context, RequestDelegate next)
+    {
+        PathString path = context.Request.Path;
+        if (!context.Request.IsHttps && (path.StartsWithSegments("/api/auth") ||
+            path.StartsWithSegments("/api/ApiInsert/InsertUsers") ||
+            path.StartsWithSegments("/api/ApiUpdate/UpdateUsers")))
+        {
+            context.Response.StatusCode = StatusCodes.Status400BadRequest;
+            return;
+        }
+        await next(context);
+    }
+}
~~~

### CarDealership/WebApplication1/ResetMail.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 7, 13 — הממשק מאפשר לבחור מימוש של השירות בלי לשנות את המסכים או את קוד האיפוס.
- שורות 21, 24, 27, 36 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 10, 41, 56 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.
- שורות 10, 41, 54 — בקרת מקביליות וזמן. נשמרת בקשה אחת לכל כתובת, נבדק תוקף האישור ותור המשלוח מוגבל. ברישום נשמר הסדר בין הבדיקה להוספה.
- שורות 43, 51 — שחרור משאבים או שמירה של כמה פעולות במסד יחד גם במקרה של שגיאה.

**לפני ואחרי**

~~~diff
@@ -20,5 +20,11 @@ public class ResetMail : IResetMail
     {
-        host = config["Mail:Host"] ?? "";
-        user = config["Mail:User"] ?? "";
-        secret = config["Mail:Password"] ?? "";
+        string? hostSetting = config["Mail:Host"];
+        if (hostSetting == null) hostSetting = "";
+        host = hostSetting;
+        string? userSetting = config["Mail:User"];
+        if (userSetting == null) userSetting = "";
+        user = userSetting;
+        string? secretSetting = config["Mail:Password"];
+        if (secretSetting == null) secretSetting = "";
+        secret = secretSetting;
     }
@@ -29,3 +35,3 @@ public class ResetMail : IResetMail
         {
-            return !string.IsNullOrWhiteSpace(host) && MailAddress.TryCreate(user, out _)
+            return !string.IsNullOrWhiteSpace(host) && MailAddress.TryCreate(user, out MailAddress? address)
                 && !string.IsNullOrWhiteSpace(secret);
~~~

### CarDealershipWPF/CarDealershipWPF/App.xaml.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 9 — הממשק מאפשר לבחור מימוש של השירות בלי לשנות את המסכים או את קוד האיפוס.
- שורות 10 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.

**לפני ואחרי**

~~~diff
@@ -10,2 +10,19 @@ public partial class App : Application
     public static Account? CurrentUser { get; set; }
+
+    // כולם משתמשים באותו כלל: מחפשים את האות הראשונה ומדלגים על מספרים וסימנים.
+    public static FlowDirection GetWritingDirection(string text)
+    {
+        for (int i = 0; i < text.Length; i++)
+        {
+            char letter = text[i];
+            if (char.IsLetter(letter))
+            {
+                // שני הטווחים כוללים אותיות עבריות רגילות וצורות כתיבה נוספות של אותן אותיות.
+                if ((letter >= 0x0590 && letter <= 0x05FF) || (letter >= 0xFB1D && letter <= 0xFB4F))
+                    return FlowDirection.RightToLeft;
+                return FlowDirection.LeftToRight;
+            }
+        }
+        return FlowDirection.LeftToRight;
+    }
 }
~~~

### CarDealershipWPF/CarDealershipWPF/AuthStyles.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 4, 12, 21, 22, 27, 30, 34, 45 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -10,2 +10,3 @@
     </Style>
+    <!-- אותה מסגרת משמשת גם לתיבת טקסט וגם לתיבת סיסמה. -->
     <Style x:Key="Input" TargetType="Control">
@@ -18,2 +19,3 @@
         <Setter Property="BorderBrush" Value="#B5B5BB"/>
+        <!-- בזמן הקלדה המסגרת מקבלת את הצבע הצהוב של האתר. -->
         <Style.Triggers>
@@ -41,2 +43,3 @@
     </Style>
+    <!-- הכפתור המשני מקבל את המידות והגופן של הכפתור הראשי. -->
     <Style x:Key="Secondary" TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
~~~

### CarDealershipWPF/CarDealershipWPF/InputDirection.cs

הלולאה המחליפה נמצאת ב־App.xaml.cs בשורה 13. כיוון ההקלדה בשדה המוסתר מטופל ב־Pages/PasswordEntry.xaml.cs בפעולה CheckKeyboardLanguage.

**לפני ואחרי**

~~~diff
@@ -1,38 +0,0 @@
-
-using System.Windows;
-using System.Windows.Controls;
-using System.Windows.Input;
-
-namespace CarDealershipWPF
-{
-    internal static class InputDirection
-    {
-        public static void UpdateTextDirection(object sender, TextChangedEventArgs e)
-        {
-            TextBox box = (TextBox)sender;
-            // האות הראשונה קובעת את הכיוון גם בהדבקה ובשילוב מספרים.
-            box.FlowDirection = FlowDirection.LeftToRight;
-            for (int i = 0; i < box.Text.Length; i++)
-            {
-                char c = box.Text[i];
-                if (!char.IsLetter(c)) continue;
-                if ((c >= 0x0590 && c <= 0x05FF) || (c >= 0xFB1D && c <= 0xFB4F))
-                    box.FlowDirection = FlowDirection.RightToLeft;
-                break;
-            }
-        }
-
-        public static void UpdatePasswordDirection(object sender, RoutedEventArgs e)
-        {
-            PasswordBox box = (PasswordBox)sender;
-            // משנים כיוון רק כשהסיסמה ריקה.
-            using System.Security.SecureString password = box.SecurePassword;
-            if (password.Length == 0)
-            {
-                box.FlowDirection = InputLanguageManager.Current.CurrentInputLanguage.TextInfo.IsRightToLeft
-                    ? FlowDirection.RightToLeft
-                    : FlowDirection.LeftToRight;
-            }
-        }
-    }
-}
~~~

### CarDealershipWPF/CarDealershipWPF/MainWindow.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 4, 9, 18, 24, 28, 33 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.


### CarDealershipWPF/CarDealershipWPF/Pages/HomePage.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 13, 23, 29, 33, 38 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -1,2 +1,2 @@
-﻿<Page x:Class="CarDealershipWPF.Pages.HomePage"
+<Page x:Class="CarDealershipWPF.Pages.HomePage"
       xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
@@ -19,2 +19,3 @@

+        <!-- המעבר ההדרגתי לכהה משאיר את הטופס קריא מעל תמונת החניון. -->
         <Rectangle Grid.ColumnSpan="2">
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/HomePage.xaml.cs

**לפני ואחרי**

~~~diff
@@ -1,15 +1,2 @@
-﻿using System;
-using System.Collections.Generic;
-using System.Linq;
-using System.Text;
-using System.Threading.Tasks;
-using System.Windows;
 using System.Windows.Controls;
-using System.Windows.Data;
-using System.Windows.Documents;
-using System.Windows.Input;
-using System.Windows.Media;
-using System.Windows.Media.Imaging;
-using System.Windows.Navigation;
-using System.Windows.Shapes;

@@ -17,5 +4,3 @@ namespace CarDealershipWPF.Pages
 {
-    /// <summary>
-    /// Interaction logic for HomePage.xaml
-    /// </summary>
+    // הדף מציג את הרקע המשותף ובתוכו עוברים בין הטפסים.
     public partial class HomePage : Page
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/LoginPage.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 23 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -8,2 +8,3 @@
     </Page.Resources>
+    <!-- ה־Viewbox משנה את גודל הטופס כולו באותו יחס ושומר על המרווחים. -->
     <Viewbox>
@@ -15,3 +16,3 @@
             <TextBlock Text="דוא״ל" Style="{StaticResource FieldLabel}"/>
-            <TextBox x:Name="EmailBox" MaxLength="255"/>
+            <TextBox x:Name="EmailBox" TextChanged="EmailBox_TextChanged" MaxLength="255"/>

@@ -20,6 +21,4 @@
                 <TextBlock x:Name="ForgotLink" FlowDirection="RightToLeft" HorizontalAlignment="Left"
-                           VerticalAlignment="Center" FontSize="16"
-                           IsEnabled="{Binding ElementName=RegisterButton, Path=IsEnabled}"
-                           Visibility="{Binding ElementName=RegisterButton, Path=Visibility}">
-                    <Hyperlink Foreground="{StaticResource Yellow}" Click="Forgot_Click">שכחתי סיסמה?</Hyperlink>
+                           VerticalAlignment="Center" FontSize="16">
+                    <Hyperlink Foreground="{StaticResource Yellow}" Click="ForgotLink_Click">שכחתי סיסמה?</Hyperlink>
                 </TextBlock>
@@ -30,5 +29,5 @@
                        FlowDirection="RightToLeft" TextWrapping="Wrap" Foreground="{StaticResource Yellow}"/>
-            <Button x:Name="LoginButton" Content="התחברות" Click="Login_Click" IsDefault="True"/>
+            <Button x:Name="LoginButton" Content="התחברות" Click="LoginButton_Click" IsDefault="True"/>
             <Button x:Name="RegisterButton" Content="יצירת חשבון" Style="{StaticResource Secondary}"
-                    Click="OpenRegistration"/>
+                    Click="RegisterButton_Click"/>
         </StackPanel>
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/LoginPage.xaml.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 37 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 32, 52, 53 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.

**לפני ואחרי**

~~~diff
@@ -11,10 +11,13 @@ public partial class LoginPage : Page
         InitializeComponent();
-        EmailBox.TextChanged += InputDirection.UpdateTextDirection;
     }

-    private void Forgot_Click(object sender, RoutedEventArgs e)
+    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
     {
-        ResetPage page = new ResetPage();
+        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
+    }
+
+    private void ForgotLink_Click(object sender, RoutedEventArgs e)
+    {
+        ResetPage page = new ResetPage(this);
         page.EmailBox.Text = EmailBox.Text;
-        page.Completed += PasswordChanged;
         NavigationService.Navigate(page);
@@ -22,3 +25,3 @@ public partial class LoginPage : Page

-    private void PasswordChanged(string email)
+    public void ShowPasswordChanged(string email)
     {
@@ -28,12 +31,18 @@ public partial class LoginPage : Page

-    private async void Login_Click(object sender, RoutedEventArgs e)
+    private async void LoginButton_Click(object sender, RoutedEventArgs e)
     {
         LoginRequest request = new LoginRequest { Email = EmailBox.Text, Password = PasswordInput.Password };
-        if (App.CurrentUser == null && request.Validate() is string error)
+        if (App.CurrentUser == null)
         {
-            Status.Text = error;
-            return;
+            string? error = request.Validate();
+            if (error != null)
+            {
+                Status.Text = error;
+                return;
+            }
         }

-        LoginButton.IsEnabled = RegisterButton.IsEnabled = false;
+        LoginButton.IsEnabled = false;
+        RegisterButton.IsEnabled = false;
+        ForgotLink.IsEnabled = false;
         Status.Text = "נא להמתין…";
@@ -51,6 +60,7 @@ public partial class LoginPage : Page
             bool connected = result.User != null;
-            LoginButton.Content = connected ? "התנתקות" : "התחברות";
             if (connected)
             {
+                LoginButton.Content = "התנתקות";
                 RegisterButton.Visibility = Visibility.Collapsed;
+                ForgotLink.Visibility = RegisterButton.Visibility;
             }
@@ -58,5 +68,8 @@ public partial class LoginPage : Page
             {
+                LoginButton.Content = "התחברות";
                 RegisterButton.Visibility = Visibility.Visible;
+                ForgotLink.Visibility = RegisterButton.Visibility;
             }
-            EmailBox.IsEnabled = PasswordInput.IsEnabled = !connected;
+            EmailBox.IsEnabled = !connected;
+            PasswordInput.IsEnabled = !connected;
             if (result.User != null) Status.Text = "התחברת בהצלחה, " + result.User.Name;
@@ -65,3 +78,5 @@ public partial class LoginPage : Page
         {
-            LoginButton.IsEnabled = RegisterButton.IsEnabled = true;
+            LoginButton.IsEnabled = true;
+            RegisterButton.IsEnabled = true;
+            ForgotLink.IsEnabled = true;
         }
@@ -69,7 +84,6 @@ public partial class LoginPage : Page

-    private void OpenRegistration(object sender, RoutedEventArgs e)
+    private void RegisterButton_Click(object sender, RoutedEventArgs e)
     {
         Status.Text = "";
-        RegisterPage page = new RegisterPage();
-        page.Registered += ShowRegisteredEmail;
+        RegisterPage page = new RegisterPage(this);
         NavigationService.Navigate(page);
@@ -77,3 +91,3 @@ public partial class LoginPage : Page

-    private void ShowRegisteredEmail(string email)
+    public void ShowRegisteredEmail(string email)
     {
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/PasswordEntry.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 14 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -9,5 +9,6 @@
     <Grid>
-        <PasswordBox x:Name="HiddenBox" PasswordChanged="HiddenBox_Changed"/>
+        <PasswordBox x:Name="HiddenBox" GotKeyboardFocus="HiddenBox_GotKeyboardFocus"
+                     PreviewKeyDown="HiddenBox_PreviewKeyDown"/>
         <TextBox x:Name="VisibleBox" Visibility="Collapsed" IsUndoEnabled="False"
-                 MaxLength="129" TextChanged="VisibleBox_Changed"/>
+                 MaxLength="129" TextChanged="VisibleBox_TextChanged"/>
         <ToggleButton x:Name="Eye" Click="Eye_Click" HorizontalAlignment="Right" Width="36"
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/PasswordEntry.xaml.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 43 — בדיקת אורך השדה בלי להעתיק את הסיסמה לטקסט גלוי. using משחרר את העותק הזמני.

**לפני ואחרי**

~~~diff
@@ -2,2 +2,3 @@ using System.Windows;
 using System.Windows.Controls;
+using System.Windows.Input;

@@ -7,3 +8,2 @@ public partial class PasswordEntry : UserControl
 {
-    public event EventHandler? Changed;

@@ -12,7 +12,3 @@ public partial class PasswordEntry : UserControl
         InitializeComponent();
-        HiddenBox.GotKeyboardFocus += InputDirection.UpdatePasswordDirection;
-        HiddenBox.PreviewKeyDown += InputDirection.UpdatePasswordDirection;
-        HiddenBox.GotKeyboardFocus += SetPadding;
-        HiddenBox.PreviewKeyDown += SetPadding;
-        SetPadding(HiddenBox, new RoutedEventArgs());
+        SetPadding(HiddenBox);
     }
@@ -25,5 +21,4 @@ public partial class PasswordEntry : UserControl
     // משאירים מקום לעין גם כשהכתיבה מתחילה מימין.
-    private void SetPadding(object sender, RoutedEventArgs e)
+    private void SetPadding(Control box)
     {
-        Control box = (Control)sender;
         if (box.FlowDirection == FlowDirection.RightToLeft)
@@ -34,8 +29,27 @@ public partial class PasswordEntry : UserControl

-    private void HiddenBox_Changed(object sender, RoutedEventArgs e)
+    private void HiddenBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
     {
-        if (Changed != null) Changed(this, EventArgs.Empty);
+        CheckKeyboardLanguage();
     }

-    private void VisibleBox_Changed(object sender, TextChangedEventArgs e)
+    private void HiddenBox_PreviewKeyDown(object sender, KeyEventArgs e)
+    {
+        CheckKeyboardLanguage();
+    }
+
+    private void CheckKeyboardLanguage()
+    {
+        // בודקים רק את האורך, כדי שלא לקרוא את הסיסמה עצמה בכל מקש.
+        using System.Security.SecureString password = HiddenBox.SecurePassword;
+        if (password.Length == 0)
+        {
+            if (InputLanguageManager.Current.CurrentInputLanguage.TextInfo.IsRightToLeft)
+                HiddenBox.FlowDirection = FlowDirection.RightToLeft;
+            else
+                HiddenBox.FlowDirection = FlowDirection.LeftToRight;
+        }
+        SetPadding(HiddenBox);
+    }
+
+    private void VisibleBox_TextChanged(object sender, TextChangedEventArgs e)
     {
@@ -43,4 +57,4 @@ public partial class PasswordEntry : UserControl
         {
-            InputDirection.UpdateTextDirection(sender, e);
-            SetPadding(sender, e);
+            VisibleBox.FlowDirection = App.GetWritingDirection(VisibleBox.Text);
+            SetPadding(VisibleBox);
             HiddenBox.Password = VisibleBox.Text;
@@ -56,3 +70,3 @@ public partial class PasswordEntry : UserControl
             VisibleBox.Text = Password;
-            SetPadding(VisibleBox, e);
+            SetPadding(VisibleBox);
             VisibleBox.CaretIndex = VisibleBox.Text.Length;
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/PasswordFields.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 25 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -4,3 +4,3 @@
              xmlns:local="clr-namespace:CarDealershipWPF.Pages"
-             IsKeyboardFocusWithinChanged="FocusChanged" Unloaded="Fields_Unloaded">
+             IsKeyboardFocusWithinChanged="PasswordFields_FocusChanged" Unloaded="PasswordFields_Unloaded">
     <UserControl.Resources>
@@ -8,3 +8,4 @@
     </UserControl.Resources>
-    <StackPanel>
+    <!-- שינוי סיסמה עולה מתיבת הסיסמה הפנימית אל הפאנל ומשם אל הדף. -->
+    <StackPanel PasswordBox.PasswordChanged="Passwords_PasswordChanged">
         <!-- המד נמצא בשורה של התווית, כדי לא להזיז את השדות שמתחתיה. -->
@@ -19,7 +20,7 @@
         </Grid>
-        <local:PasswordEntry x:Name="First" Changed="PasswordChanged"/>
+        <local:PasswordEntry x:Name="First"/>
         <TextBlock Text="אימות סיסמה" Style="{StaticResource FieldLabel}"/>
-        <local:PasswordEntry x:Name="Second" Changed="PasswordChanged"/>
+        <local:PasswordEntry x:Name="Second"/>
         <!-- ההסבר צף ליד השדות ואינו משנה את גודל הטופס. -->
-        <Popup x:Name="Hints" PlacementTarget="{Binding ElementName=First}" Placement="Left"
+        <Popup x:Name="Hints" Placement="Left"
                HorizontalOffset="-10" AllowsTransparency="True" IsHitTestVisible="False">
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/PasswordFields.xaml.cs

**לפני ואחרי**

~~~diff
@@ -9,3 +9,2 @@ public partial class PasswordFields : UserControl
 {
-    public event EventHandler? Edited;
     private string name = "";
@@ -16,5 +15,7 @@ public partial class PasswordFields : UserControl
         InitializeComponent();
+        // ההסבר מופיע ליד תיבת הסיסמה הראשונה.
+        Hints.PlacementTarget = First;
     }

-    public void SetIdentity(string fullName, string address)
+    public void CheckPassword(string fullName, string address)
     {
@@ -25,6 +26,5 @@ public partial class PasswordFields : UserControl

-    private void PasswordChanged(object? sender, EventArgs e)
+    private void Passwords_PasswordChanged(object sender, RoutedEventArgs e)
     {
         RefreshMeter();
-        if (Edited != null) Edited(this, EventArgs.Empty);
     }
@@ -78,3 +78,3 @@ public partial class PasswordFields : UserControl

-    private void FocusChanged(object sender, DependencyPropertyChangedEventArgs e)
+    private void PasswordFields_FocusChanged(object sender, DependencyPropertyChangedEventArgs e)
     {
@@ -84,3 +84,3 @@ public partial class PasswordFields : UserControl

-    private void Fields_Unloaded(object sender, RoutedEventArgs e)
+    private void PasswordFields_Unloaded(object sender, RoutedEventArgs e)
     {
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/RegisterPage.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 22 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -8,2 +8,3 @@
     </Page.Resources>
+    <!-- ה־Viewbox משנה את גודל הטופס כולו באותו יחס ושומר על המרווחים. -->
     <Viewbox>
@@ -15,8 +16,8 @@
             <TextBlock Text="שם מלא" Style="{StaticResource FieldLabel}"/>
-            <TextBox x:Name="FullNameBox" MaxLength="81"/>
+            <TextBox x:Name="FullNameBox" TextChanged="FullNameBox_TextChanged" MaxLength="81"/>

             <TextBlock Text="דוא״ל" Style="{StaticResource FieldLabel}"/>
-            <TextBox x:Name="EmailBox" MaxLength="255"/>
+            <TextBox x:Name="EmailBox" TextChanged="EmailBox_TextChanged" MaxLength="255"/>

-            <local:PasswordFields x:Name="Fields" Edited="Fields_Edited"/>
+            <local:PasswordFields x:Name="PasswordForm" PasswordBox.PasswordChanged="PasswordForm_PasswordChanged"/>

@@ -24,3 +25,3 @@
                        FlowDirection="RightToLeft" TextWrapping="Wrap" Foreground="{StaticResource Yellow}"/>
-            <Button x:Name="CreateAccountButton" Content="יצירת חשבון" Click="Register_Click" IsDefault="True"/>
+            <Button x:Name="CreateAccountButton" Content="יצירת חשבון" Click="CreateAccountButton_Click" IsDefault="True"/>
             <Button x:Name="BackButton" Content="חזרה להתחברות" Style="{StaticResource Secondary}"
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/RegisterPage.xaml.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 45 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 36, 57 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.

**לפני ואחרי**

~~~diff
@@ -8,3 +8,4 @@ public partial class RegisterPage : Page
 {
-    public event Action<string>? Registered;
+    // שומרים את מסך ההתחברות שפתח את הדף כדי לעדכן אותו כשחוזרים.
+    private LoginPage? loginPage;

@@ -13,14 +14,24 @@ public partial class RegisterPage : Page
         InitializeComponent();
-        FullNameBox.TextChanged += InputDirection.UpdateTextDirection;
-        EmailBox.TextChanged += InputDirection.UpdateTextDirection;
-        FullNameBox.TextChanged += IdentityChanged;
-        EmailBox.TextChanged += IdentityChanged;
     }

-    private void IdentityChanged(object sender, TextChangedEventArgs e)
+    public RegisterPage(LoginPage loginPage) : this()
     {
-        Fields.SetIdentity(FullNameBox.Text, EmailBox.Text);
+        this.loginPage = loginPage;
     }

-    private async void Register_Click(object sender, RoutedEventArgs e)
+    private void FullNameBox_TextChanged(object sender, TextChangedEventArgs e)
+    {
+        FullNameBox.FlowDirection = App.GetWritingDirection(FullNameBox.Text);
+        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
+        if (IsInitialized) PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
+    }
+
+    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
+    {
+        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
+        // שינוי שם או מייל יכול להפוך סיסמה קיימת לקלה לניחוש.
+        if (IsInitialized) PasswordForm.CheckPassword(FullNameBox.Text, EmailBox.Text);
+    }
+
+    private async void CreateAccountButton_Click(object sender, RoutedEventArgs e)
     {
@@ -30,4 +41,4 @@ public partial class RegisterPage : Page
             Email = EmailBox.Text,
-            Password = Fields.First.Password,
-            ConfirmPassword = Fields.Second.Password
+            Password = PasswordForm.First.Password,
+            ConfirmPassword = PasswordForm.Second.Password
         };
@@ -40,3 +51,4 @@ public partial class RegisterPage : Page

-        CreateAccountButton.IsEnabled = BackButton.IsEnabled = false;
+        CreateAccountButton.IsEnabled = false;
+        BackButton.IsEnabled = false;
         Status.Text = "נא להמתין…";
@@ -52,4 +64,4 @@ public partial class RegisterPage : Page
             if (NavigationService == null) return;
-            if (Registered != null) Registered(request.Email);
-            BackButton_Click(sender, e);
+            if (loginPage != null) loginPage.ShowRegisteredEmail(request.Email);
+            ReturnToLogin();
         }
@@ -57,3 +69,4 @@ public partial class RegisterPage : Page
         {
-            CreateAccountButton.IsEnabled = BackButton.IsEnabled = true;
+            CreateAccountButton.IsEnabled = true;
+            BackButton.IsEnabled = true;
         }
@@ -61,3 +74,3 @@ public partial class RegisterPage : Page

-    private void Fields_Edited(object? sender, EventArgs e)
+    private void PasswordForm_PasswordChanged(object sender, RoutedEventArgs e)
     {
@@ -67,2 +80,7 @@ public partial class RegisterPage : Page
     private void BackButton_Click(object sender, RoutedEventArgs e)
+    {
+        ReturnToLogin();
+    }
+
+    private void ReturnToLogin()
     {
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/ResetPage.xaml

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 21 — סגנונות, מיקוד, שינוי גודל, רקע, ניווט ואירועים מובנים של WPF. הסיבה המדויקת לפי הרכיב מוסברת בראש הדוח.

**לפני ואחרי**

~~~diff
@@ -8,2 +8,3 @@
     </Page.Resources>
+    <!-- ה־Viewbox משנה את גודל הטופס כולו באותו יחס ושומר על המרווחים. -->
     <Viewbox>
@@ -14,3 +15,3 @@
             <TextBlock Text="דוא״ל" Style="{StaticResource FieldLabel}"/>
-            <TextBox x:Name="EmailBox" MaxLength="255"/>
+            <TextBox x:Name="EmailBox" TextChanged="EmailBox_TextChanged" MaxLength="255"/>
             <StackPanel x:Name="CodePanel" Visibility="Collapsed">
@@ -19,9 +20,9 @@
             </StackPanel>
-            <local:PasswordFields x:Name="Fields" Edited="Fields_Edited" Visibility="Collapsed"/>
+            <local:PasswordFields x:Name="PasswordForm" PasswordBox.PasswordChanged="PasswordForm_PasswordChanged" Visibility="Collapsed"/>
             <TextBlock x:Name="Status" MinHeight="28" Margin="0,8,0,0" FontSize="17" FontWeight="Bold"
                        FlowDirection="RightToLeft" TextWrapping="Wrap" Foreground="{StaticResource Yellow}"/>
-            <Button x:Name="NextButton" Content="שליחת קוד" IsDefault="True" Click="Next_Click"/>
+            <Button x:Name="NextButton" Content="שליחת קוד" IsDefault="True" Click="NextButton_Click"/>
             <Button x:Name="ResendButton" Content="שליחה חוזרת" Visibility="Collapsed"
-                    Style="{StaticResource Secondary}" Click="Resend_Click"/>
-            <Button x:Name="BackButton" Content="חזרה להתחברות" Style="{StaticResource Secondary}" Click="Back_Click"/>
+                    Style="{StaticResource Secondary}" Click="ResendButton_Click"/>
+            <Button x:Name="BackButton" Content="חזרה להתחברות" Style="{StaticResource Secondary}" Click="BackButton_Click"/>
         </StackPanel>
~~~

### CarDealershipWPF/CarDealershipWPF/Pages/ResetPage.xaml.cs

**מה נשאר בקובץ הנוכחי ולמה**

- שורות 10, 47 — סימן שאלה אחרי טיפוס מציין אפשרות לערך חסר. לדוגמה, חיפוש משתמש עלול להיכשל.
- שורות 29, 34, 35, 36, 44, 54, 66, 71, 79, 87, 103, 119 — Task ו־await מאפשרים להמתין לתקשורת בלי לחסום את המסך או את השרת.

**לפני ואחרי**

~~~diff
@@ -8,3 +8,4 @@ public partial class ResetPage : Page
 {
-    public event Action<string>? Completed;
+    // שומרים את מסך ההתחברות שפתח את הדף כדי לעדכן אותו כשחוזרים.
+    private LoginPage? loginPage;
     private string token = "";
@@ -15,6 +16,15 @@ public partial class ResetPage : Page
         InitializeComponent();
-        EmailBox.TextChanged += InputDirection.UpdateTextDirection;
     }

-    private async void Next_Click(object sender, RoutedEventArgs e)
+    public ResetPage(LoginPage loginPage) : this()
+    {
+        this.loginPage = loginPage;
+    }
+
+    private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
+    {
+        EmailBox.FlowDirection = App.GetWritingDirection(EmailBox.Text);
+    }
+
+    private async void NextButton_Click(object sender, RoutedEventArgs e)
     {
@@ -23,3 +33,3 @@ public partial class ResetPage : Page
         {
-            if (Fields.Visibility == Visibility.Visible) await ChangePassword();
+            if (PasswordForm.Visibility == Visibility.Visible) await ChangePassword();
             else if (CodePanel.Visibility == Visibility.Visible) await VerifyCode();
@@ -55,3 +65,3 @@ public partial class ResetPage : Page

-    private async void Resend_Click(object sender, RoutedEventArgs e)
+    private async void ResendButton_Click(object sender, RoutedEventArgs e)
     {
@@ -83,7 +93,8 @@ public partial class ResetPage : Page
         token = result.ResetToken;
-        verifiedName = result.VerifiedName ?? "";
+        verifiedName = "";
+        if (result.VerifiedName != null) verifiedName = result.VerifiedName;
         CodePanel.Visibility = Visibility.Collapsed;
         ResendButton.Visibility = Visibility.Collapsed;
-        Fields.SetIdentity(verifiedName, EmailBox.Text);
-        Fields.Visibility = Visibility.Visible;
+        PasswordForm.CheckPassword(verifiedName, EmailBox.Text);
+        PasswordForm.Visibility = Visibility.Visible;
         NextButton.Content = "שמירת סיסמה חדשה";
@@ -93,3 +104,3 @@ public partial class ResetPage : Page
     {
-        PasswordCheck check = new PasswordCheck(Fields.First.Password, Fields.Second.Password,
+        PasswordCheck check = new PasswordCheck(PasswordForm.First.Password, PasswordForm.Second.Password,
             verifiedName, EmailBox.Text);
@@ -103,4 +114,4 @@ public partial class ResetPage : Page
             Email = EmailBox.Text,
-            Password = Fields.First.Password,
-            ConfirmPassword = Fields.Second.Password,
+            Password = PasswordForm.First.Password,
+            ConfirmPassword = PasswordForm.Second.Password,
             Token = token
@@ -111,3 +122,3 @@ public partial class ResetPage : Page
         {
-            if (Completed != null) Completed(EmailBox.Text);
+            if (loginPage != null) loginPage.ShowPasswordChanged(EmailBox.Text);
             ReturnToLogin();
@@ -116,3 +127,3 @@ public partial class ResetPage : Page

-    private void Fields_Edited(object? sender, EventArgs e)
+    private void PasswordForm_PasswordChanged(object sender, RoutedEventArgs e)
     {
@@ -121,3 +132,3 @@ public partial class ResetPage : Page

-    private void Back_Click(object sender, RoutedEventArgs e)
+    private void BackButton_Click(object sender, RoutedEventArgs e)
     {
@@ -140,3 +151,3 @@ public partial class ResetPage : Page
         ResendButton.Visibility = Visibility.Collapsed;
-        Fields.Visibility = Visibility.Collapsed;
+        PasswordForm.Visibility = Visibility.Collapsed;
         Status.Text = "";
~~~
