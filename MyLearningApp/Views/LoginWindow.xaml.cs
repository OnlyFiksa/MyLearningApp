using System.Windows;
using System.Windows.Controls;
using MyLearningApp.Views;

namespace MyLearningApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // ==========================================
        // 1. LOGIKA PLACEHOLDER (BARU!)
        // ==========================================

        // Cek input username
        private void TxtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Jika kosong -> Tampilkan Placeholder. Jika ada isi -> Sembunyikan.
            if (string.IsNullOrEmpty(TxtUsername.Text))
            {
                PlaceholderUser.Visibility = Visibility.Visible;
            }
            else
            {
                PlaceholderUser.Visibility = Visibility.Collapsed;
            }
        }

        // Cek input password
        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtPassword.Password))
            {
                PlaceholderPass.Visibility = Visibility.Visible;
            }
            else
            {
                PlaceholderPass.Visibility = Visibility.Collapsed;
            }
        }

        // ==========================================
        // 2. LOGIKA LOGIN & TOMBOL LAIN
        // ==========================================

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Validasi Sederhana
            string user = TxtUsername.Text;
            string pass = TxtPassword.Password;

            // Simulasi Login (Bisa diganti logika database nanti)
            // Di sini saya buat bebas login asal tidak kosong, atau sesuai request "Taufik"
            if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(pass))
            {
                // Buka MainWindow
                MainWindow main = new MainWindow();
                main.Show();

                // Tutup Login
                this.Close();
            }
            else
            {
                // Munculkan pesan error
                TxtError.Visibility = Visibility.Visible;
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}