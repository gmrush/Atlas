using Avalonia.Controls;
using Avalonia.Threading;
using System;

namespace Atlas.Core.Views
{
    public partial class MainWindow : Window
    {
        private readonly string[] _states =
        {
            "Connecting.",
            "Connecting..",
            "Connecting..."
        };
        private int _stateIndex = 0;
        private int _timerIntervalMs = 400;
        private DispatcherTimer? _timer;

        public MainWindow()
        {
            InitializeComponent();
        }

        public void ConnectButtonHandler(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            _stateIndex = 0;

            _timer?.Stop();
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(_timerIntervalMs)
            };

            _timer.Tick += (_, _) =>
            {
                connectStatusText.Text = _states[_stateIndex];
                _stateIndex = (_stateIndex + 1) % _states.Length;
            };

            _timer.Start();
        }

    }
}