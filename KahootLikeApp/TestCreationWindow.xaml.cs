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
    public partial class TestCreationWindow : Window
    {
        private ApplicationContext db;

        public TestCreationWindow()
        {
            InitializeComponent();
            db = new ApplicationContext();
            LoadExistingTests();
        }

        private void LoadExistingTests()
        {
            var testNames = db.Tests.Select(t => t.TestName).Distinct().ToList();
            existingTestComboBox.ItemsSource = testNames;
        }

        private void SaveTest_Click(object sender, RoutedEventArgs e)
        {
            string testName = testNameTextBox.Text.Trim();
            string selectedExistingTest = existingTestComboBox.SelectedItem as string;

            if (!string.IsNullOrEmpty(selectedExistingTest))
            {
                testName = selectedExistingTest;
                MessageBox.Show($"Тест '{testName}' уже існує. Ви можете редагувати його через меню редагування.");
                return;
            }

            if (string.IsNullOrEmpty(testName))
            {
                MessageBox.Show("Введіть назву тесту!");
                return;
            }

            if (db.Tests.Any(t => t.TestName == testName))
            {
                MessageBox.Show("Ця назва вже зайнята, придумайте нову!");
                return;
            }

            var test = new Test
            {
                TestName = testName
            };

            db.Tests.Add(test);
            db.SaveChanges();
            MessageBox.Show("Тест успішно створено! Додайте питання через меню редагування.");

            testNameTextBox.Text = "";
            LoadExistingTests();
        }

        private void EditTest_Click(object sender, RoutedEventArgs e)
        {
            string selectedTestName = existingTestComboBox.SelectedItem as string;
            if (string.IsNullOrEmpty(selectedTestName))
            {
                MessageBox.Show("Будь ласка, виберіть тест для редагування!");
                return;
            }

            EditTestWindow editTestWindow = new EditTestWindow(selectedTestName);
            editTestWindow.ShowDialog();
            LoadExistingTests();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}