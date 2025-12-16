using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace MyLearningApp.Views
{
    public partial class QuizQuestionView : UserControl
    {
        private DispatcherTimer quizTimer;
        private int timeSeconds = 900;
        private int currentQuestionIndex = 0;
        private int totalQuestions = 8;
        private int[] userAnswers;

        // 1. DATA SOAL
        private List<string> questionData = new List<string>() {
            "What is the primary definition of B2B E-Commerce?",
            "Which of the following is a classic example of B2C?",
            "What is the main advantage of Digital Marketing?",
            "Which protocol ensures secure data transmission online?",
            "What does SEO stand for?",
            "Which platform is an example of C2C?",
            "What is the function of a Payment Gateway?",
            "Which is NOT a benefit of Social Media Marketing?"
        };

        // 2. DATA PILIHAN JAWABAN (SESUAIKAN URUTAN SOAL)
        // Setiap baris adalah 4 pilihan untuk 1 soal
        private List<string[]> optionData = new List<string[]>() {
            new string[] { "Transactions between businesses", "Selling to consumers", "Government to citizen", "Peer to peer selling" }, // Soal 1
            new string[] { "A wholesaler selling to a retailer", "Amazon selling to a customer", "A factory selling parts", "Internal employee portal" }, // Soal 2
            new string[] { "High cost", "Global reach & lower cost", "Requires physical store", "Slow feedback" }, // Soal 3
            new string[] { "HTTP", "FTP", "HTTPS", "SMTP" }, // Soal 4
            new string[] { "Search Engine Optimization", "Social Engine Online", "Secure Electronic Option", "Site Engine Operation" }, // Soal 5
            new string[] { "Shopify", "eBay / Facebook Marketplace", "Salesforce", "Magento" }, // Soal 6
            new string[] { "Authorize payments between banks", "Deliver the product", "Design the website", "Manage inventory" }, // Soal 7
            new string[] { "Brand Awareness", "Customer Engagement", "Increased Privacy", "Cost Effective" } // Soal 8
        };

        // 3. KUNCI JAWABAN (0=A, 1=B, 2=C, 3=D)
        private int[] correctAnswers = { 0, 1, 1, 2, 0, 1, 0, 2 };

        public QuizQuestionView()
        {
            InitializeComponent();
            userAnswers = Enumerable.Repeat(-1, totalQuestions).ToArray();
            StartTimer();
            LoadQuestion();
        }

        // LOGIKA UPDATE WARNA (Navy = Sedang Dibuka, Kuning = Sudah Dijawab)
        private void UpdateIndicatorColors()
        {
            for (int i = 0; i < totalQuestions; i++)
            {
                if (i < PanelIndicators.Children.Count && PanelIndicators.Children[i] is Border box)
                {
                    var textBlock = box.Child as TextBlock;

                    // A. POSISI KITA SEKARANG -> NAVY
                    if (i == currentQuestionIndex)
                    {
                        box.Background = (Brush)new BrushConverter().ConvertFrom("#1E293B");
                        if (textBlock != null) textBlock.Foreground = Brushes.White;
                    }
                    // B. SUDAH DIJAWAB -> KUNING
                    else if (userAnswers[i] != -1)
                    {
                        box.Background = (Brush)new BrushConverter().ConvertFrom("#FDE047");
                        if (textBlock != null) textBlock.Foreground = Brushes.Black;
                    }
                    // C. DEFAULT -> ABU-ABU
                    else
                    {
                        box.Background = (Brush)new BrushConverter().ConvertFrom("#E2E8F0");
                        if (textBlock != null) textBlock.Foreground = Brushes.Black;
                    }
                }
            }
        }

        private void LoadQuestion()
        {
            // Matikan Event Handler
            foreach (RadioButton rb in PanelOptions.Children) rb.Checked -= RadioButton_Checked;

            // Update Nomor & Teks Soal
            TxtQuestionNumber.Text = "QUESTION " + (currentQuestionIndex + 1);
            if (currentQuestionIndex < questionData.Count)
                TxtQuestionText.Text = questionData[currentQuestionIndex];

            // --- BAGIAN PENTING: UPDATE TEKS PILIHAN JAWABAN ---
            if (currentQuestionIndex < optionData.Count)
            {
                string[] options = optionData[currentQuestionIndex];
                // Pastikan ada 4 RadioButton di PanelOptions
                for (int i = 0; i < 4; i++)
                {
                    if (i < PanelOptions.Children.Count && i < options.Length)
                    {
                        var rb = PanelOptions.Children[i] as RadioButton;
                        if (rb != null) rb.Content = options[i];
                    }
                }
            }

            // Atur Navigasi
            BtnPrevious.Visibility = (currentQuestionIndex == 0) ? Visibility.Hidden : Visibility.Visible;
            BtnNext.Content = (currentQuestionIndex == totalQuestions - 1) ? "Finish" : "Next";

            // Reset Centang
            foreach (RadioButton rb in PanelOptions.Children) rb.IsChecked = false;

            // Restore Jawaban Lama
            int savedAnswer = userAnswers[currentQuestionIndex];
            if (savedAnswer != -1 && savedAnswer < PanelOptions.Children.Count)
            {
                ((RadioButton)PanelOptions.Children[savedAnswer]).IsChecked = true;
            }

            // Nyalakan Event Handler
            foreach (RadioButton rb in PanelOptions.Children) rb.Checked += RadioButton_Checked;
            UpdateIndicatorColors();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var rb = sender as RadioButton;
            int index = PanelOptions.Children.IndexOf(rb);

            if (index != -1)
            {
                userAnswers[currentQuestionIndex] = index;
                UpdateIndicatorColors();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestionIndex < totalQuestions - 1)
            {
                currentQuestionIndex++;
                LoadQuestion();
            }
            else
            {
                PopupFinishQuiz.Visibility = Visibility.Visible;
            }
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                LoadQuestion();
            }
        }

        private void StartTimer()
        {
            quizTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            quizTimer.Tick += Timer_Tick; quizTimer.Start();
        }
        private void Timer_Tick(object? s, EventArgs e)
        {
            if (timeSeconds > 0)
            {
                timeSeconds--;
                TxtTimer.Text = TimeSpan.FromSeconds(timeSeconds).ToString(@"mm\:ss");
            }
            else
            {
                quizTimer.Stop(); FinishQuiz();
            }
        }
        private void BtnCancelPopup_Click(object s, RoutedEventArgs e) { PopupFinishQuiz.Visibility = Visibility.Collapsed; }
        private void BtnConfirmFinish_Click(object sender, RoutedEventArgs e) { FinishQuiz(); }

        private void FinishQuiz()
        {
            quizTimer.Stop();
            PopupFinishQuiz.Visibility = Visibility.Collapsed;

            if (!GlobalData.IsEcommerceQuizDone)
            {
                GlobalData.FinishedQuizCount++;
                GlobalData.IsEcommerceQuizDone = true;
            }

            int score = 0;
            var resultList = new List<ResultItemModel>();

            for (int i = 0; i < totalQuestions; i++)
            {
                bool isCorrect = (userAnswers[i] == correctAnswers[i]);
                if (isCorrect) score++;

                // Ambil Teks Jawaban Benar dari OptionData
                string realAnsText = " - ";
                if (i < optionData.Count)
                {
                    // Misal Kunci=0, Ambil Teks Opsi ke-0
                    int keyIndex = correctAnswers[i];
                    string[] opts = optionData[i];
                    if (keyIndex < opts.Length)
                        realAnsText = opts[keyIndex] + " (" + ((char)('A' + keyIndex)) + ")";
                }

                resultList.Add(new ResultItemModel
                {
                    No = i + 1,
                    Question = questionData[i],
                    UserAnswerIndex = userAnswers[i],
                    IsCorrect = isCorrect,
                    RealAnswerText = realAnsText // Kirim teks jawaban benar ke result
                });
            }

            GlobalData.SavedScoreEcommerce = score;
            GlobalData.SavedResultsEcommerce = resultList;

            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new QuizResultView(resultList, score);
        }
    }
}