using System.Windows;
using System.Windows.Controls;

namespace MyLearningApp.Views
{
    public partial class CourseView : UserControl
    {
        public CourseView()
        {
            InitializeComponent();
            LoadProgress();
        }

        private void LoadProgress()
        {
            // Ambil data terbaru
            double persen = GlobalData.GetDiscretePercentage();

            // Masukkan ke Teks (Pastikan di XAML namanya TxtProgressDiscrete)
            if (TxtProgressDiscrete != null)
            {
                TxtProgressDiscrete.Text = $"Progress: {persen}%";
            }
        }

        private void BtnOpenDiscreteMath_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new CourseDetailView();
        }
    }
}