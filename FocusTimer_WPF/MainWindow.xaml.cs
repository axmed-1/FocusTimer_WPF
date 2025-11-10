using System;
using System.Windows;
using System.Windows.Threading;

namespace FocusTimer_WPF
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private int _secondsLeft = 25 * 60;
        private bool _isRunning = false;
        public MainWindow()
        {
            InitializeComponent();
            SetupTimer();
            UpdateTimerDisplay();
        }
        private void SetupTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                _secondsLeft--;
                UpdateTimerDisplay();
                if (_secondsLeft <= 0)
                {
                    _timer.Stop();
                    _isRunning = false;
                    MessageBox.Show("Время вышло!", "Focus Timer", MessageBoxButton.OK);
                }
            };
        }
        private void UpdateTimerDisplay()
        {
            int minutes = _secondsLeft / 60;
            int seconds = _secondsLeft % 60;
            TimerText.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning) return;

            int selectedIndex = DurationComboBox.SelectedIndex;
            int minutes;

            if (selectedIndex == 0)
                minutes = 15;
            else if (selectedIndex == 1)
                minutes = 25;
            else if (selectedIndex == 2)
                minutes = 45;
            else
                minutes = 25;

            _secondsLeft = minutes * 60;
            UpdateTimerDisplay();
            _timer.Start();
            _isRunning = true;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _isRunning = false;
            _secondsLeft = 25 * 60;
            UpdateTimerDisplay();
        }
    }
}