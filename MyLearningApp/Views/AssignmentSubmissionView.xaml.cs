using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace MyLearningApp.Views
{
    public partial class AssignmentSubmissionView : UserControl
    {
        public AssignmentSubmissionView()
        {
            InitializeComponent();

            // Load Data
            TxtComment.Text = GlobalData.SavedHciComment;
            TxtCommentDate.Text = GlobalData.SavedHciCommentDate; // Load tanggal juga

            UpdateUIState();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Content = new AssignmentView();
        }

        private void BtnAddFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Document Files|*.pdf;*.docx;*.doc;*.png;*.jpg";

            if (openFileDialog.ShowDialog() == true)
            {
                string fullPath = openFileDialog.FileName;
                if (TxtFileName != null) TxtFileName.Text = Path.GetFileName(fullPath);

                string fileExt = Path.GetExtension(fullPath).ToUpper();
                string typeName = "File";
                if (fileExt == ".PDF") typeName = "PDF Document";
                else if (fileExt == ".DOCX" || fileExt == ".DOC") typeName = "Word Document";

                if (TxtFileType != null) TxtFileType.Text = typeName;
                if (FilePreviewCard != null) FilePreviewCard.Visibility = Visibility.Visible;
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (FilePreviewCard.Visibility != Visibility.Visible)
            {
                MessageBox.Show("Harap upload file tugas terlebih dahulu!", "Peringatan");
                return;
            }
            if (PopupValidation != null) PopupValidation.Visibility = Visibility.Visible;
        }

        private void BtnCancelPopup_Click(object sender, RoutedEventArgs e)
        {
            if (PopupValidation != null) PopupValidation.Visibility = Visibility.Collapsed;
        }

        // --- SUBMIT TUGAS (FILE) ---
        private void BtnConfirmSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (PopupValidation != null) PopupValidation.Visibility = Visibility.Collapsed;

            // 1. Update Status
            GlobalData.IsHciAssignmentDone = true;

            UpdateUIState();
        }

        private void BtnCancelSubmission_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Apakah Anda yakin ingin membatalkan pengiriman tugas?",
                                         "Konfirmasi", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                GlobalData.IsHciAssignmentDone = false;
                UpdateUIState();
            }
        }

        // --- KIRIM KOMENTAR ---
        private void BtnSendComment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtComment.Text)) return;

            // 1. Ambil Waktu Sekarang (Format: 7 Desember 2025)
            // Menggunakan format tanggal Indonesia agar sesuai gambar
            string currentDate = DateTime.Now.ToString("d MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));

            // 2. Simpan Data
            GlobalData.SavedHciComment = TxtComment.Text;
            GlobalData.SavedHciCommentDate = currentDate; // Simpan Tanggal
            GlobalData.IsHciCommentSent = true;

            // 3. Update UI (Tampilkan Tanggal)
            TxtCommentDate.Text = currentDate;

            UpdateUIState();
        }

        // --- PENGATUR TAMPILAN ---
        private void UpdateUIState()
        {
            // A. STATUS FILE TUGAS
            if (GlobalData.IsHciAssignmentDone)
            {
                if (GroupActionButtons != null) GroupActionButtons.Visibility = Visibility.Collapsed;
                if (BtnCancelSubmission != null) BtnCancelSubmission.Visibility = Visibility.Visible;
                if (FilePreviewCard != null) FilePreviewCard.Visibility = Visibility.Visible;
            }
            else
            {
                if (GroupActionButtons != null) GroupActionButtons.Visibility = Visibility.Visible;
                if (BtnCancelSubmission != null) BtnCancelSubmission.Visibility = Visibility.Collapsed;
            }

            // B. STATUS KOMENTAR
            if (GlobalData.IsHciCommentSent)
            {
                // Jika sudah terkirim:
                if (BtnSendComment != null) BtnSendComment.Visibility = Visibility.Collapsed;
                if (CommentHeader != null) CommentHeader.Visibility = Visibility.Visible; // Munculkan Header (Nama & Tanggal)

                if (TxtComment != null)
                {
                    TxtComment.IsReadOnly = true;
                    TxtComment.BorderThickness = new Thickness(0); // Hilangkan Border
                    TxtComment.Focusable = false;
                }
            }
            else
            {
                // Jika belum terkirim:
                if (BtnSendComment != null) BtnSendComment.Visibility = Visibility.Visible;
                if (CommentHeader != null) CommentHeader.Visibility = Visibility.Collapsed; // Sembunyikan Header

                if (TxtComment != null)
                {
                    TxtComment.IsReadOnly = false;
                    TxtComment.BorderThickness = new Thickness(1);
                    TxtComment.Focusable = true;
                }
            }
        }
    }
}