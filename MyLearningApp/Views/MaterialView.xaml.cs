using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Win32; // Untuk SaveFileDialog

namespace MyLearningApp.Views
{
    public partial class MaterialView : UserControl
    {
        private string currentPdfPath;

        // Constructor Default
        public MaterialView()
        {
            InitializeComponent();
        }

        // Constructor Penerima Data (Dipanggil dari CourseDetailView)
        public MaterialView(string path) : this()
        {
            this.currentPdfPath = path;
            InitializePdfViewer();
        }

        private async void InitializePdfViewer()
        {
            if (!string.IsNullOrEmpty(currentPdfPath) && File.Exists(currentPdfPath))
            {
                await PdfViewer.EnsureCoreWebView2Async();
                PdfViewer.Source = new Uri(currentPdfPath);
            }
            else
            {
                MessageBox.Show("Gagal memuat materi. File path error.");
            }
        }

        private void BtnBackToChapters_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            if (nav != null && nav.CanGoBack)
            {
                nav.GoBack();
            }
            else
            {
                // Fallback jika tombol back error
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.MainContent.Content = new CourseDetailView();
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (PdfViewer.CoreWebView2 != null)
            {
                PdfViewer.CoreWebView2.ExecuteScriptAsync("window.print();");
            }
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentPdfPath) || !File.Exists(currentPdfPath)) return;

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.FileName = Path.GetFileName(currentPdfPath);
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";

                if (saveFileDialog.ShowDialog() == true)
                {
                    File.Copy(currentPdfPath, saveFileDialog.FileName, true);
                    MessageBox.Show("File berhasil didownload!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error download: " + ex.Message);
            }
        }
    }
}