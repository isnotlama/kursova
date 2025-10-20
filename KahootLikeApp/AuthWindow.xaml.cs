using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KahootLikeApp
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Button_Auth_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string pass = passBox.Password.Trim();

            bool hasErrors = false;

            ClearErrors();

            if (string.IsNullOrWhiteSpace(login) || login.Length < 5)
            {
                textBoxLogin.ToolTip = "Логін має містити щонайменше 5 символів!";
                textBoxLogin.Background = Brushes.DarkRed;
                hasErrors = true;
            }

            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 5)
            {
                passBox.ToolTip = "Пароль має містити щонайменше 5 символів!";
                passBox.Background = Brushes.DarkRed;
                hasErrors = true;
            }

            if (hasErrors)
            {
                MessageBox.Show("Будь ласка, виправте помилки в полях!");
                return;
            }

            User authUser = null;
            using (ApplicationContext db = new ApplicationContext())
            {
                authUser = db.Users.FirstOrDefault(u => u.Login == login);
            }

            if (authUser != null && BCrypt.Net.BCrypt.Verify(pass, authUser.Password))
            {
                UserPageWindow userPageWindow = new UserPageWindow();
                userPageWindow.Show();
                Hide();
            }
            else
            {
                SetErrorStyle(textBoxLogin, "Неправильний логін або пароль!");
                SetErrorStyle(passBox, "Неправильний логін або пароль!");
                MessageBox.Show("Ви ввели щось некоректно!");
            }
        }

        private void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Hide();
        }

        private void SetErrorStyle(Control control, string errorMessage)
        {
            control.Background = Brushes.DarkRed;
            control.ToolTip = errorMessage;
        }

        private void ClearErrors()
        {
            textBoxLogin.Background = Brushes.Transparent;
            textBoxLogin.ToolTip = null;
            passBox.Background = Brushes.Transparent;
            passBox.ToolTip = null;
        }
    }
}