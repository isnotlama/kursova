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
using System.Windows.Threading;

namespace KahootLikeApp
{
    public partial class TestConductWindow : Window
    {
        private ApplicationContext db;
        private List<Question> questions = new List<Question>();
        private List<Question> allQuestions = new List<Question>();
        private List<Question> incorrectQuestions = new List<Question>();
        private int currentQuestionIndex = 0;
        private int totalQuestionsPassed = 0;
        private int userScore = 0;
        private int currentDifficulty;
        private DispatcherTimer timer;
        private int timeLeft = 30;
        private string selectedTestName;
        private bool isMistakesMode = false;

        public TestConductWindow(string testName)
        {
            InitializeComponent();
            selectedTestName = testName;
            db = new ApplicationContext();
            LoadAllQuestions();
            if (!allQuestions.Any())
            {
                MessageBox.Show($"Для тесту '{selectedTestName}' немає питань.");
                Close();
                return;
            }
            currentDifficulty = allQuestions.Min(q => q.Difficulty);
            LoadQuestions();
            if (!questions.Any())
            {
                MessageBox.Show($"Для тесту '{selectedTestName}' немає питань зі складністю {currentDifficulty}.");
                Close();
                return;
            }
            InitializeTimer();
            DisplayQuestion();
        }

        private void InitializeTimer()
        {
            if (timer == null)
            {
                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;
            }
        }

        private void LoadAllQuestions()
        {
            var test = db.Tests.FirstOrDefault(t => t.TestName == selectedTestName);
            if (test != null)
            {
                allQuestions = db.Questions.Where(q => q.TestId == test.Id).OrderBy(q => q.Difficulty).ToList();
            }
        }

        private void LoadQuestions()
        {
            questions = allQuestions.Where(q => q.Difficulty == currentDifficulty).ToList();
            Console.WriteLine($"Loaded {questions.Count} questions for difficulty {currentDifficulty}");
        }

        private void DisplayQuestion()
        {
            if (currentQuestionIndex < questions.Count)
            {
                questionTextBlock.Text = questions[currentQuestionIndex].QuestionText;
                var options = questions[currentQuestionIndex].Options.Split(',');

                option1Button.Visibility = Visibility.Collapsed;
                option2Button.Visibility = Visibility.Collapsed;
                option3Button.Visibility = Visibility.Collapsed;
                option4Button.Visibility = Visibility.Collapsed;

                for (int i = 0; i < options.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(options[i])) continue; 
                    switch (i)
                    {
                        case 0:
                            option1Button.Content = options[i];
                            option1Button.Visibility = Visibility.Visible;
                            option1Button.Tag = i + 1; 
                            break;
                        case 1:
                            option2Button.Content = options[i];
                            option2Button.Visibility = Visibility.Visible;
                            option2Button.Tag = i + 1;
                            break;
                        case 2:
                            option3Button.Content = options[i];
                            option3Button.Visibility = Visibility.Visible;
                            option3Button.Tag = i + 1;
                            break;
                        case 3:
                            option4Button.Content = options[i];
                            option4Button.Visibility = Visibility.Visible;
                            option4Button.Tag = i + 1;
                            break;
                    }
                }

                timeLeft = 30;
                timerTextBlock.Text = $"Час: {timeLeft} сек";

                InitializeTimer();
                timer.Start();
                Console.WriteLine($"Displaying question {currentQuestionIndex + 1} of {questions.Count} (Difficulty: {currentDifficulty})");
            }
            else if (!isMistakesMode && allQuestions.Any(q => q.Difficulty > currentDifficulty))
            {
                currentDifficulty = allQuestions.Where(q => q.Difficulty > currentDifficulty).Min(q => q.Difficulty);
                LoadQuestions();
                currentQuestionIndex = 0;
                DisplayQuestion();
            }
            else
            {
                ShowResults();
            }
        }

        private void Option_Click(object sender, RoutedEventArgs e)
        {
            if (timer == null)
            {
                MessageBox.Show("Тест не завантажено коректно. Спробуйте ще раз.");
                Close();
                return;
            }

            timer.Stop();
            int selectedAnswer = int.Parse((sender as Button).Tag.ToString());
            if (selectedAnswer == questions[currentQuestionIndex].CorrectAnswer)
            {
                userScore++;
            }
            else
            {
                incorrectQuestions.Add(questions[currentQuestionIndex]);
            }
            currentQuestionIndex++;
            totalQuestionsPassed++;
            if (currentQuestionIndex >= questions.Count)
            {
                if (!isMistakesMode && allQuestions.Any(q => q.Difficulty > currentDifficulty))
                {
                    currentDifficulty = allQuestions.Where(q => q.Difficulty > currentDifficulty).Min(q => q.Difficulty);
                    LoadQuestions();
                    currentQuestionIndex = 0;
                }
                else
                {
                    ShowResults();
                    return;
                }
            }
            DisplayQuestion();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            timerTextBlock.Text = $"Час: {timeLeft} сек";
            if (timeLeft <= 0)
            {
                timer.Stop();
                MessageBox.Show("Ви не встигли дати відповідь на питання.");
                incorrectQuestions.Add(questions[currentQuestionIndex]);
                currentQuestionIndex++;
                totalQuestionsPassed++;
                if (currentQuestionIndex >= questions.Count)
                {
                    if (!isMistakesMode && allQuestions.Any(q => q.Difficulty > currentDifficulty))
                    {
                        currentDifficulty = allQuestions.Where(q => q.Difficulty > currentDifficulty).Min(q => q.Difficulty);
                        LoadQuestions();
                        currentQuestionIndex = 0;
                    }
                    else
                    {
                        ShowResults();
                        return;
                    }
                }
                DisplayQuestion();
            }
        }

        private void ShowResults()
        {
            timer?.Stop();
            int totalQuestions = isMistakesMode ? questions.Count : allQuestions.Count;

            if (userScore == totalQuestions)
            {
                MessageBox.Show("Ви успішно склали тест!");
                this.Close();
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Тест завершено! Ваш результат: {userScore}/{totalQuestions}\nЧи бажаєте зробити роботу над помилками?", "Результати", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes && incorrectQuestions.Any())
            {
                TestConductWindow mistakesWindow = new TestConductWindow(incorrectQuestions);
                mistakesWindow.Show();
            }
            this.Close();
        }

        public TestConductWindow(List<Question> mistakes)
        {
            InitializeComponent();
            db = new ApplicationContext();
            questions = new List<Question>(mistakes);
            allQuestions = new List<Question>(mistakes);
            currentQuestionIndex = 0;
            userScore = 0;
            totalQuestionsPassed = 0;
            currentDifficulty = 1;
            isMistakesMode = true;
            if (!questions.Any())
            {
                MessageBox.Show("Немає питань для роботи над помилками.");
                Close();
                return;
            }
            InitializeTimer();
            DisplayQuestion();
        }
    }
}