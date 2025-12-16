using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MyLearningApp.Views
{
    public partial class CourseDetailView : UserControl
    {
        public CourseDetailView()
        {
            InitializeComponent();
            // Saat halaman dibuka, kita cek status tombol (agar warnanya tersimpan)
            UpdateButtonStates();
        }

        // === FUNGSI 1: TOMBOL BACK (SOLUSI MASALAH GA BISA KLIK) ===
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // Kita panggil MainWindow dan ganti isinya kembali ke CourseView
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new CourseView();
        }

        // === FUNGSI 2: NAVIGASI KE PDF ===
        private void ChapterCard_Click(object sender, MouseButtonEventArgs e)
        {
            Border clickedBorder = sender as Border;
            if (clickedBorder != null && clickedBorder.Tag != null)
            {
                string tag = clickedBorder.Tag.ToString();
                string pdfName = "";

                switch (tag)
                {
                    case "1": pdfName = "CDM300 - CHAPTER 1 - SET.pdf"; break; // Sesuaikan nama file
                    case "2": pdfName = "Chapter2.pdf"; break;
                    case "3": pdfName = "Chapter3.pdf"; break;
                    case "4": pdfName = "Chapter4.pdf"; break;
                }

                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Materi", pdfName);

                if (File.Exists(path))
                {
                    var mainWindow = (MainWindow)Application.Current.MainWindow;
                    mainWindow.MainContent.Content = new MaterialView(path);
                }
                else
                {
                    MessageBox.Show("File PDF belum ada di folder Assets/Materi/ atau belum di-Copy to Output.");
                }
            }
        }

        // === FUNGSI 3: MARK AS READ (UPDATE GLOBAL DATA) ===
        private void BtnMarkAsRead_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true; // Supaya tidak klik kartu
            Button btn = sender as Button;

            if (btn != null)
            {
                string tag = btn.Tag.ToString();
                bool isDone = (btn.Content.ToString() == "Mark as Read"); // Kalau teksnya Mark as Read, berarti mau diselesaikan

                // Update Data Global
                switch (tag)
                {
                    case "1": GlobalData.IsChapter1Read = isDone; break;
                    case "2": GlobalData.IsChapter2Read = isDone; break;
                    case "3": GlobalData.IsChapter3Read = isDone; break;
                    case "4": GlobalData.IsChapter4Read = isDone; break;
                }

                // Update Tampilan Tombol Langsung
                UpdateButtonStyle(btn, isDone);
            }
        }

        // Helper untuk mewarnai tombol
        private void UpdateButtonStyle(Button btn, bool isDone)
        {
            if (isDone)
            {
                btn.Content = "Completed";
                btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50")); // Hijau
                btn.Foreground = Brushes.White;
            }
            else
            {
                btn.Content = "Mark as Read";
                btn.Background = Brushes.White;
                btn.Foreground = Brushes.Gray;
            }
        }

        // Helper untuk me-load status terakhir saat halaman dibuka lagi
        private void UpdateButtonStates()
        {
            // Kita cari tombol secara manual (Asumsi kamu kasih x:Name di XAML atau cari lewat Tag)
            // Tapi untuk simplenya, logic ini memastikan data tersimpan di GlobalData.
            // Jika kamu mau tombolnya tetap hijau saat kembali ke halaman ini, 
            // kamu perlu kasih x:Name ke tombol di XAML (misal BtnChap1) lalu set di sini:
            // UpdateButtonStyle(BtnChap1, GlobalData.IsChapter1Read);
        }
    }
}