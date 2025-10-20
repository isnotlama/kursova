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
    public partial class UserPageWindow : Window
    {
        public UserPageWindow()
        {
            InitializeComponent();

            using (ApplicationContext db = new ApplicationContext())
            {
                List<User> users = db.Users.ToList();
                listOfUsers.ItemsSource = users;
            }
        }

        private void CreateTest_Click(object sender, RoutedEventArgs e)
        {
            TestCreationWindow testCreationWindow = new TestCreationWindow();
            testCreationWindow.Show();
        }

        private void StartTest_Click(object sender, RoutedEventArgs e)
        {
            TestSelectionWindow testSelectionWindow = new TestSelectionWindow();
            testSelectionWindow.Show();
        }
    }
}
