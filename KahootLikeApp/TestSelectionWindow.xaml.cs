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
    public partial class TestSelectionWindow : Window
    {
        private ApplicationContext db;
        private string selectedTestName;

        public TestSelectionWindow()
        {
            InitializeComponent();
            db = new ApplicationContext();
            LoadTests();
        }

        private void LoadTests()
        {
            var testNames = db.Tests.Select(t => t.TestName).Distinct().ToList();
            testListView.ItemsSource = testNames.Select(name => new { TestName = name });
        }

        private void TestListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (testListView.SelectedItem != null)
            {
                var selectedTest = testListView.SelectedItem as dynamic;
                selectedTestName = selectedTest.TestName;
            }
        }

        private void StartTest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedTestName))
            {
                MessageBox.Show("Будь ласка, виберіть тест!");
                return;
            }

            using (var context = new ApplicationContext())
            {
                var test = context.Tests.FirstOrDefault(t => t.TestName == selectedTestName);
                if (test == null)
                {
                    MessageBox.Show($"Тест '{selectedTestName}' не знайдено!");
                    return;
                }

                var questionsForTest = context.Questions.Where(q => q.TestId == test.Id).ToList();
                if (!questionsForTest.Any())
                {
                    MessageBox.Show($"Тест '{selectedTestName}' не містить питань. Додайте питання через меню редагування!");
                    return;
                }
            }

            TestConductWindow testConductWindow = new TestConductWindow(selectedTestName);
            testConductWindow.Show();
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close(); 
        }
    }
}
