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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KahootLikeApp
{
    public partial class MainWindow : Window
    {
        ApplicationContext db;

        public MainWindow()
        {
            InitializeComponent();
            db = new ApplicationContext();

            DoubleAnimation btnAnimation = new DoubleAnimation();
            btnAnimation.From = 0;
            btnAnimation.To = 450;
            btnAnimation.Duration = TimeSpan.FromSeconds(3);
            regButton.BeginAnimation(Button.WidthProperty, btnAnimation);
        }

        private void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string pass = passBox.Password.Trim();
            string pass_2 = passBox_2.Password.Trim();
            string email = textBoxEmail.Text.Trim().ToLower();

            bool hasErrors = false;

            ClearErrors();

            if (string.IsNullOrWhiteSpace(login) || login.Length < 5)
            {
                textBoxLogin.ToolTip = "Логін має містити щонайменше 5 символів!";
                textBoxLogin.Background = Brushes.DarkRed;
                hasErrors = true;
            }
            else
            {
                using (ApplicationContext dbCheck = new ApplicationContext())
                {
                    if (dbCheck.Users.Any(u => u.Login == login))
                    {
                        textBoxLogin.ToolTip = "Цей логін уже зайнятий!";
                        textBoxLogin.Background = Brushes.DarkRed;
                        hasErrors = true;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 5)
            {
                passBox.ToolTip = "Пароль має містити щонайменше 5 символів!";
                passBox.Background = Brushes.DarkRed;
                hasErrors = true;
            }

            if (string.IsNullOrWhiteSpace(pass_2) || pass != pass_2)
            {
                passBox_2.ToolTip = "Паролі не збігаються!";
                passBox_2.Background = Brushes.DarkRed;
                hasErrors = true;
            }

            if (string.IsNullOrWhiteSpace(email) || email.Length < 5 || !email.Contains("@") || !email.Contains("."))
            {
                textBoxEmail.ToolTip = "Невірний формат email!";
                textBoxEmail.Background = Brushes.DarkRed;
                hasErrors = true;
            }
            else
            {
                using (ApplicationContext dbCheck = new ApplicationContext())
                {
                    if (dbCheck.Users.Any(u => u.Email == email))
                    {
                        textBoxEmail.ToolTip = "Цей email уже зайнятий!";
                        textBoxEmail.Background = Brushes.DarkRed;
                        hasErrors = true;
                    }
                }
            }

            if (hasErrors)
            {
                MessageBox.Show("Будь ласка, виправте помилки в полях!");
                return;
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(pass);
            User user = new User(login, email, hashedPassword);

            db.Users.Add(user);
            db.SaveChanges();

            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();
            Hide();
        }

        private void Button_Window_Auth_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();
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
            passBox_2.Background = Brushes.Transparent;
            passBox_2.ToolTip = null;
            textBoxEmail.Background = Brushes.Transparent;
            textBoxEmail.ToolTip = null;
        }
    }
}