using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media; // Perlu ini untuk ganti warna Brush

namespace MyLearningApp.Views
{
    public partial class AssignmentView : UserControl
    {
        public AssignmentView()
        {
            InitializeComponent();

            // PENTING: Cek status tugas saat halaman dimuat
            CheckAssignmentStatus();
        }

        // =========================================================
        // FUNGSI BARU: CEK STATUS TUGAS DARI GLOBAL DATA
        // =========================================================
        private void CheckAssignmentStatus()
        {
            // Cek apakah tugas HCI sudah selesai (dari variabel Global yang kamu set di SubmissionView)
            if (GlobalData.IsHciAssignmentDone)
            {
                // 1. Ubah Tag Border jadi "Finished" supaya filter jalan
                if (ItemHCI != null)
                {
                    ItemHCI.Tag = "Finished";
                }

                // 2. Ubah Tampilan Tombol Status jadi Hijau dan teks "Finished"
                if (BtnStatusHCI != null)
                {
                    BtnStatusHCI.Content = "Finished";

                    // Ambil warna hijau dari Resources (GreenButton)
                    BtnStatusHCI.Background = (SolidColorBrush)FindResource("GreenButton");
                    BtnStatusHCI.Foreground = Brushes.White; // Ubah tulisan jadi putih
                }
            }
        }

        // =========================================================
        // 1. FUNGSI FILTER (ALL / FINISHED / UNFINISHED)
        // =========================================================
        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var radioButton = sender as RadioButton;
            if (radioButton == null) return;

            string filter = radioButton.Tag.ToString();

            foreach (UIElement element in AssignmentList.Children)
            {
                if (element is Border item)
                {
                    string status = item.Tag.ToString();

                    if (filter == "All")
                        item.Visibility = Visibility.Visible;
                    else if (filter == status)
                        item.Visibility = Visibility.Visible;
                    else
                        item.Visibility = Visibility.Collapsed;
                }
            }
        }

        // =========================================================
        // 2. NAVIGASI: KLIK KARTU HCI
        // =========================================================
        private void ItemHCI_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow != null)
            {
                // Buka halaman submission
                mainWindow.MainContent.Content = new AssignmentSubmissionView();
            }
        }

        // =========================================================
        // 3. NAVIGASI: TOMBOL FINISHED (LIHAT NILAI)
        // =========================================================
        private void BtnOpenGrade_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tugas ini sudah selesai dinilai.\nNilai Anda: 100", "Info Nilai");
        }
    }
}