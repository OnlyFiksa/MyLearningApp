using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MyLearningApp.Views
{
    public partial class QuizResultView : UserControl
    {
        private List<ResultItemModel> _results;
        private int _currentViewIndex = 0; // Soal mana yang sedang dilihat

        // KITA SIMPAN DATA SOAL DISINI JUGA AGAR TAMPILAN BISA BERUBAH
        private List<string[]> optionData = new List<string[]>() {
            new string[] { "Transactions between businesses", "Selling to consumers", "Government to citizen", "Peer to peer selling" },
            new string[] { "A wholesaler selling to a retailer", "Amazon selling to a customer", "A factory selling parts", "Internal employee portal" },
            new string[] { "High cost", "Global reach & lower cost", "Requires physical store", "Slow feedback" },
            new string[] { "HTTP", "FTP", "HTTPS", "SMTP" },
            new string[] { "Search Engine Optimization", "Social Engine Online", "Secure Electronic Option", "Site Engine Operation" },
            new string[] { "Shopify", "eBay / Facebook Marketplace", "Salesforce", "Magento" },
            new string[] { "Authorize payments between banks", "Deliver the product", "Design the website", "Manage inventory" },
            new string[] { "Brand Awareness", "Customer Engagement", "Increased Privacy", "Cost Effective" }
        };

        // Kunci Jawaban untuk pewarnaan
        private int[] correctAnswers = { 0, 1, 1, 2, 0, 1, 0, 2 };

        // 1. Constructor Kosong (Dari Dashboard)
        public QuizResultView()
        {
            InitializeComponent();
            if (GlobalData.IsEcommerceQuizDone)
            {
                LoadData(GlobalData.SavedResultsEcommerce, GlobalData.SavedScoreEcommerce);
            }
        }

        // 2. Constructor Khusus (Dari Soal)
        public QuizResultView(List<ResultItemModel> results, int score)
        {
            InitializeComponent();
            LoadData(results, score);
        }

        private void LoadData(List<ResultItemModel> results, int score)
        {
            _results = results;

            // Hitung Nilai Akhir
            double finalGrade = ((double)score / 8.0) * 100;
            TxtFinalScore.Text = ((int)finalGrade).ToString();

            // Warnai Kotak Nomor di Kanan (Merah/Hijau)
            UpdateNumberGridColors();

            // Tampilkan Soal Pertama secara default
            ShowQuestionResult(0);
        }

        // --- UPDATE WARNA NOMOR KANAN ---
        private void UpdateNumberGridColors()
        {
            for (int i = 0; i < PanelNumbers.Children.Count; i++)
            {
                if (PanelNumbers.Children[i] is Border box && i < _results.Count)
                {
                    var textBlock = box.Child as TextBlock;
                    bool isCorrect = _results[i].IsCorrect;

                    // Hijau (Benar) atau Merah (Salah)
                    box.Background = isCorrect
                        ? (Brush)new BrushConverter().ConvertFrom("#10B981")  // Green
                        : (Brush)new BrushConverter().ConvertFrom("#EF4444"); // Red

                    if (textBlock != null) textBlock.Foreground = Brushes.White;
                }
            }
        }

        // --- KLIK NOMOR DI KANAN ---
        private void Number_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border clickedBox)
            {
                // Ambil index dari Tag (0, 1, 2...)
                int index = int.Parse(clickedBox.Tag.ToString());
                ShowQuestionResult(index);
            }
        }

        // --- TAMPILKAN DETAIL SOAL DI KIRI ---
        private void ShowQuestionResult(int index)
        {
            _currentViewIndex = index;
            var data = _results[index];

            // 1. Update Header Soal
            TxtQuestionNum.Text = "QUESTION " + (index + 1);
            TxtQuestion.Text = data.Question;

            // 2. Ambil Teks Pilihan Jawaban
            string[] opts = optionData[index];
            TextA.Text = opts[0];
            TextB.Text = opts[1];
            TextC.Text = opts[2];
            TextD.Text = opts[3];

            // 3. Reset Warna Indikator (Semua jadi Abu)
            ResetOptionColors();

            // 4. Warnai Jawaban
            int userAns = data.UserAnswerIndex; // Jawaban User (0-3)
            int correctAns = correctAnswers[index]; // Kunci Jawaban (0-3)

            // Tandai Kunci Jawaban (Selalu Hijau)
            ColorizeOption(correctAns, "#10B981"); // Hijau

            // Jika User Salah, Tandai Jawaban User dengan Merah
            if (userAns != -1 && userAns != correctAns)
            {
                ColorizeOption(userAns, "#EF4444"); // Merah
            }
        }

        // Helper: Reset Warna
        private void ResetOptionColors()
        {
            IconA.Fill = Brushes.LightGray; IconB.Fill = Brushes.LightGray;
            IconC.Fill = Brushes.LightGray; IconD.Fill = Brushes.LightGray;

            TextA.Foreground = Brushes.Black; TextB.Foreground = Brushes.Black;
            TextC.Foreground = Brushes.Black; TextD.Foreground = Brushes.Black;
        }

        // Helper: Warnai Opsi Tertentu
        private void ColorizeOption(int index, string hexColor)
        {
            var brush = (Brush)new BrushConverter().ConvertFrom(hexColor);

            if (index == 0) { IconA.Fill = brush; TextA.Foreground = brush; }
            if (index == 1) { IconB.Fill = brush; TextB.Foreground = brush; }
            if (index == 2) { IconC.Fill = brush; TextC.Foreground = brush; }
            if (index == 3) { IconD.Fill = brush; TextD.Foreground = brush; }
        }

        private void BtnFinishReview_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new DashboardView();
        }
    }
}