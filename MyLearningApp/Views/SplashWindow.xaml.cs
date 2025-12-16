using System;
using System.Windows;
using System.Windows.Threading; // Untuk Timer

namespace MyLearningApp
{
    public partial class SplashWindow : Window
    {
        DispatcherTimer timer;

        public SplashWindow()
        {
            InitializeComponent();

            // Mulai Timer 3 Detik
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);

            // Perbaikan ada di baris bawah ini (Target Delegate)
            timer.Tick += Timer_Tick;

            timer.Start();
        }

        // PERBAIKAN: Tambahkan tanda tanya '?' pada 'object? sender'
        private void Timer_Tick(object? sender, EventArgs e)
        {
            timer.Stop();

            // Pindah ke Login Window
            LoginWindow login = new LoginWindow();
            login.Show();

            // Tutup Splash Screen
            this.Close();
        }
    }
}