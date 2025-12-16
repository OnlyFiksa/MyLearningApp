using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media; // PENTING: Untuk mengatur warna

namespace MyLearningApp.Views
{
    public partial class MyQuizView : UserControl
    {
        public MyQuizView()
        {
            InitializeComponent();

            // PENTING: Cek status kuis saat halaman dibuka
            CheckQuizStatus();
        }

        // ===============================================
        // FUNGSI BARU: CEK STATUS KUIS
        // ===============================================
        private void CheckQuizStatus()
        {
            // Jika kuis E-commerce sudah selesai (Data dari GlobalData)
            if (GlobalData.IsEcommerceQuizDone)
            {
                // 1. Ubah Tag Border agar filter "Finished" bekerja
                if (ItemEcommerce != null) ItemEcommerce.Tag = "Finished";

                // 2. Ubah Tampilan Tombol jadi Hijau & Teks Finished
                if (BtnStatusEcommerce != null)
                {
                    BtnStatusEcommerce.Content = "Finished";

                    // Mengambil warna hijau (AccentGreen) dari Resources
                    // Jika Resource tidak ketemu, dia akan default (aman)
                    var greenBrush = this.FindResource("AccentGreen") as Brush;
                    if (greenBrush != null)
                    {
                        BtnStatusEcommerce.Background = greenBrush;
                    }

                    BtnStatusEcommerce.Foreground = Brushes.White;
                }
            }
        }

        // 1. FILTER LOGIC
        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var radioButton = sender as RadioButton;
            string filter = radioButton.Tag.ToString();

            foreach (UIElement element in QuizList.Children)
            {
                if (element is Border item)
                {
                    string status = item.Tag.ToString();
                    if (filter == "All" || filter == status)
                        item.Visibility = Visibility.Visible;
                    else
                        item.Visibility = Visibility.Collapsed;
                }
            }
        }

        // 2. KLIK KARTU E-COMMERCE -> MUNCUL POPUP
        private void ItemEcommerce_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // 1. CEK STATUS: Apakah kuis sudah selesai?
            if (GlobalData.IsEcommerceQuizDone)
            {
                // Kalau SUDAH selesai, langsung pindah ke halaman Nilai (ResultView)
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                // Pastikan kamu sudah punya file ResultView.xaml ya
                mainWindow.MainContent.Content = new QuizResultView();
                return; // Stop, jangan jalankan kode di bawahnya
            }

            // 2. Kalau BELUM selesai, baru munculkan Popup Start
            PopupStartQuiz.Visibility = Visibility.Visible;
        }

        // 3. POPUP: KLIK CANCEL
        private void BtnCancelPopup_Click(object sender, RoutedEventArgs e)
        {
            PopupStartQuiz.Visibility = Visibility.Collapsed;
        }

        // 4. POPUP: KLIK YES, START -> PINDAH KE HALAMAN SOAL
        private void BtnConfirmStart_Click(object sender, RoutedEventArgs e)
        {
            PopupStartQuiz.Visibility = Visibility.Collapsed;

            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new QuizQuestionView();
        }
    }
}