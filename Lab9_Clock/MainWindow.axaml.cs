using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Threading;
using System;

namespace Lab9_Clock
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1000);
            timer.Tick += (s, e) => UpdateClock();
            timer.Start();

            UpdateClock();
        }

        private void UpdateClock()
        {
            DateTime now = DateTime.Now;
            
            var digitalLabel = this.FindControl<TextBlock>("DigitalTimeLabel");
            if (digitalLabel != null) digitalLabel.Text = now.ToString("HH:mm:ss");

            double secondAngle = now.Second * 6;
            double minuteAngle = now.Minute * 6 + now.Second * 0.1;
            double hourAngle = (now.Hour % 12) * 30 + now.Minute * 0.5;

            var secondHand = this.FindControl<Line>("SecondHand");
            var minuteHand = this.FindControl<Line>("MinuteHand");
            var hourHand = this.FindControl<Line>("HourHand");

            if (secondHand != null) SetHandPosition(secondHand, secondAngle, 150);
            if (minuteHand != null) SetHandPosition(minuteHand, minuteAngle, 130);
            if (hourHand != null) SetHandPosition(hourHand, hourAngle, 90);
        }

        private void SetHandPosition(Line hand, double angleDegrees, double length)
        {
            double angleRadians = (angleDegrees - 90) * Math.PI / 180.0;
            double endX = 200 + length * Math.Cos(angleRadians);
            double endY = 200 + length * Math.Sin(angleRadians);
            hand.EndPoint = new Point(endX, endY);
        }
    }
}