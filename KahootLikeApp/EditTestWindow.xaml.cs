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
    public partial class EditTestWindow : Window
    {
        private ApplicationContext db;
        private string testName;
        private List<Question> questions;
        private Test currentTest;

        public EditTestWindow(string testName)
        {
            InitializeComponent();
            this.testName = testName;
            db = new ApplicationContext();
            currentTest = db.Tests.FirstOrDefault(t => t.TestName == testName);
            if (currentTest == null)
            {
                MessageBox.Show("Тест не знайдено!");
                Close();
                return;
            }
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            questions = db.Questions.Where(q => q.TestId == currentTest.Id).ToList();
            questionsListView.ItemsSource = questions.Select(q => new
            {
                q.Id,
                q.QuestionText,
                Options = q.Options,
                CorrectAnswer = q.CorrectAnswer,
                Difficulty = q.Difficulty
            });
        }

        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            string questionText = questionTextBox.Text.Trim();
            if (questionText.Length > 250)
            {
                MessageBox.Show("Текст питання не може перевищувати 250 символів!");
                return;
            }

            ComboBoxItem selectedDifficulty = difficultyComboBox.SelectedItem as ComboBoxItem;
            if (selectedDifficulty == null)
            {
                MessageBox.Show("Оберіть рівень складності!");
                return;
            }
            int difficulty = int.Parse(selectedDifficulty.Content.ToString());

            List<string> optionsList = new List<string>
            {
                option1TextBox.Text.Trim(),
                option2TextBox.Text.Trim(),
                option3TextBox.Text.Trim(),
                option4TextBox.Text.Trim()
            };
            optionsList = optionsList.Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
            if (optionsList.Count < 2)
            {
                MessageBox.Show("Введіть принаймні 2 непорожні варіанти відповідей!");
                return;
            }
            string options = string.Join(",", optionsList);

            ComboBoxItem selectedCorrectAnswer = correctAnswerComboBox.SelectedItem as ComboBoxItem;
            if (selectedCorrectAnswer == null)
            {
                MessageBox.Show("Оберіть правильну відповідь!");
                return;
            }
            int correctAnswer = int.Parse(selectedCorrectAnswer.Content.ToString());
            if (correctAnswer < 1 || correctAnswer > optionsList.Count)
            {
                MessageBox.Show($"Правильна відповідь має бути числом від 1 до {optionsList.Count}!");
                return;
            }

            if (string.IsNullOrEmpty(questionText))
            {
                MessageBox.Show("Введіть текст питання!");
                return;
            }

            var question = new Question
            {
                TestId = currentTest.Id,
                QuestionText = questionText,
                Difficulty = difficulty,
                Options = options,
                CorrectAnswer = correctAnswer
            };

            db.Questions.Add(question);
            db.SaveChanges();
            MessageBox.Show("Питання успішно додано!");

            questionTextBox.Text = "";
            difficultyComboBox.SelectedIndex = 0;
            option1TextBox.Text = "";
            option2TextBox.Text = "";
            option3TextBox.Text = "";
            option4TextBox.Text = "";
            correctAnswerComboBox.SelectedIndex = 0;

            LoadQuestions();
        }

        private void DeleteQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (questionsListView.SelectedItem == null)
            {
                MessageBox.Show("Будь ласка, виберіть питання для видалення!");
                return;
            }

            var selectedQuestion = questionsListView.SelectedItem as dynamic;
            int questionId = selectedQuestion.Id;

            var questionToDelete = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (questionToDelete != null)
            {
                MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити питання: '{questionToDelete.QuestionText}'?",
                    "Підтвердження видалення", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    db.Questions.Remove(questionToDelete);
                    db.SaveChanges();
                    MessageBox.Show("Питання успішно видалено!");
                    LoadQuestions();
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
