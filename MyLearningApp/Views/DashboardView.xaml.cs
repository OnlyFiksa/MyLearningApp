using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input; // WAJIB ADA: Untuk menangani Event Klik

namespace MyLearningApp.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();

            // Panggil fungsi update saat halaman dibuka
            UpdateDashboardData();
        }

        // ============================================
        // 1. UPDATE DATA & TAMPILAN
        // ============================================
        private void UpdateDashboardData()
        {
            // --- A. UPDATE JUMLAH TUGAS (Sesuai Request Kamu) ---
            // Logika: Ada 2 Tugas yang sudah pasti selesai (MIS & Discrete Math)
            int totalTugas = 2;

            // Jika tugas HCI sudah selesai, tambahkan 1
            if (GlobalData.IsHciAssignmentDone)
            {
                totalTugas = totalTugas + 1; // Jadi 3
            }

            // Masukkan angka hasil hitungan ke layar
            if (TxtAssignment != null)
            {
                TxtAssignment.Text = totalTugas.ToString();
            }


            // --- B. UPDATE LOGIKA KARTU ASSIGNMENT (HCI) ---
            // Cek apakah tugas HCI sudah selesai atau belum untuk ganti kartu peringatan
            if (GlobalData.IsHciAssignmentDone)
            {
                // Jika Selesai: Sembunyikan Alert (Kuning), Tampilkan Done (Hijau)
                if (CardAssignmentAttention != null) CardAssignmentAttention.Visibility = Visibility.Collapsed;
                if (CardAssignmentDone != null) CardAssignmentDone.Visibility = Visibility.Visible;
            }
            else
            {
                // Jika Belum: Tampilkan Alert (Kuning), Sembunyikan Done (Hijau)
                if (CardAssignmentAttention != null) CardAssignmentAttention.Visibility = Visibility.Visible;
                if (CardAssignmentDone != null) CardAssignmentDone.Visibility = Visibility.Collapsed;
            }


            // --- C. UPDATE JUMLAH QUIZ ---
            // Asumsi: Ada 1 Kuis yang pasti selesai, ditambah Kuis E-Commerce
            int totalQuiz = 1;

            if (GlobalData.IsEcommerceQuizDone)
            {
                totalQuiz = totalQuiz + 1; // Jadi 2
            }

            if (TxtQuiz != null)
            {
                TxtQuiz.Text = totalQuiz.ToString();
            }


            // --- D. LOGIKA KARTU QUIZ (E-COMMERCE) ---
            if (GlobalData.IsEcommerceQuizDone)
            {
                if (CardQuizAttention != null) CardQuizAttention.Visibility = Visibility.Collapsed;
                if (CardQuizDone != null) CardQuizDone.Visibility = Visibility.Visible;
            }
            else
            {
                if (CardQuizAttention != null) CardQuizAttention.Visibility = Visibility.Visible;
                if (CardQuizDone != null) CardQuizDone.Visibility = Visibility.Collapsed;
            }


            // --- E. UPDATE PROGRESS BAR (OPTIONAL) ---
            double currentPercent = GlobalData.GetDiscretePercentage();
            if (TxtProgress != null) TxtProgress.Text = $"{currentPercent}%";
            if (TxtMathProgress != null) TxtMathProgress.Text = $"Progress: {currentPercent}%";
        }

        // ============================================
        // 2. FUNGSI NAVIGASI (PINDAH HALAMAN)
        // ============================================

        // 1. Pindah ke Halaman Assignment
        private void GoToAssignment(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new AssignmentView();
        }

        // 2. Pindah ke Halaman Quiz
        private void GoToQuiz(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new MyQuizView();
        }

        // 3. Pindah ke Detail Course (Discrete Math)
        private void GoToDetailCourse(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new CourseDetailView();
        }

        // 4. Pindah ke List Course (Untuk course lainnya)
        private void GoToCourseList(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new CourseView();
        }
    }
}