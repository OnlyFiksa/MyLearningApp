using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MyLearningApp.Views; // Pastikan namespace Views ada

namespace MyLearningApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Default Buka Dashboard
            OpenDashboard();
        }

        // --- FUNGSI NAVIGASI ---

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            OpenDashboard();
        }

        private void OpenDashboard()
        {
            // SAAT DI DASHBOARD: Tampilkan Tulisan Welcome
            if (TxtWelcome != null) TxtWelcome.Visibility = Visibility.Visible;

            MainContent.Content = new DashboardView();
        }

        private void BtnCourse_Click(object sender, RoutedEventArgs e)
        {
            // SAAT DI HALAMAN LAIN: Sembunyikan Tulisan Welcome
            if (TxtWelcome != null) TxtWelcome.Visibility = Visibility.Collapsed;

            MainContent.Content = new CourseView();
        }

        private void BtnAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (TxtWelcome != null) TxtWelcome.Visibility = Visibility.Collapsed;
            MainContent.Content = new AssignmentView();
        }

        private void BtnQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (TxtWelcome != null) TxtWelcome.Visibility = Visibility.Collapsed;
            MainContent.Content = new MyQuizView();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        // --- FUNGSI SEARCH BAR (KOSMETIK) ---
        private void TxtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TxtSearch.Text == "Search...")
            {
                TxtSearch.Text = "";
                TxtSearch.Opacity = 1;
                TxtSearch.Foreground = Brushes.White;
            }
        }

        private void TxtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                TxtSearch.Text = "Search...";
                TxtSearch.Opacity = 0.8;
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                MessageBox.Show("Searching for: " + TxtSearch.Text);
            }
        }
    }
}