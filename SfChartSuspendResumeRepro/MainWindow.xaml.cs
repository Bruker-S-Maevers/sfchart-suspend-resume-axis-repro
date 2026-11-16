using Syncfusion.UI.Xaml.Charts;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace SfChartSuspendResumeRepro;

public sealed class DataPoint(double x, double y)
{
    public double X { get; } = x;
    public double Y { get; } = y;
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<DataPoint> _lineData = [];
    private readonly ObservableCollection<DataPoint> _bitmapData = [];
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private double _nextX;

    public MainWindow()
    {
        InitializeComponent();
        LineSeries.ItemsSource = _lineData;
        BitmapSeries.ItemsSource = _bitmapData;
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    private void OnTimerTick(object sender, EventArgs e)
    {
        // Both charts get the same point, added the same way.
        var point = new DataPoint(_nextX, Math.Sin(_nextX / 5) * 10);
        _nextX++;
        AddPoint(LineChart, _lineData, point);
        AddPoint(BitmapChart, _bitmapData, point);

        // Show the axis ranges once the charts have processed the update.
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(UpdateStatus));
    }

    private void AddPoint(SfChart chart, ObservableCollection<DataPoint> data, DataPoint point)
    {
        var suspend = UseSuspend.IsChecked == true;
        if (suspend)
            chart.SuspendSeriesNotification();

        data.Add(point);

        if (suspend)
            chart.ResumeSeriesNotification();
    }

    private void UpdateStatus()
    {
        var lastX = _nextX - 1;
        ShowStatus(LineStatus, LineXAxis, lastX);
        ShowStatus(BitmapStatus, BitmapXAxis, lastX);
    }

    private static void ShowStatus(TextBlock status, NumericalAxis xAxis, double lastX)
    {
        var range = xAxis.VisibleRange;
        status.Text = string.Format(CultureInfo.InvariantCulture,
            "last x: {0:F1}   x-axis: {1:F1} .. {2:F1}", lastX, range.Start, range.End);
        status.Foreground = range.End < lastX ? Brushes.Red : Brushes.DarkGreen;
    }
}
