# SfChart: FastLineBitmapSeries x-axis stops growing after Suspend/ResumeSeriesNotification

> **Status: fixed in Syncfusion.SfChart.WPF 35.2.15.** With 35.2.15 the `FastLineBitmapSeries` x-axis follows the
> data like the `FastLineSeries` one (after ~10 s both show `0 .. 53`); with 35.1.46 it still stays at `0 .. 1`. The
> sample intentionally keeps referencing 35.1.46 so that the issue can still be reproduced.

When points are added to a `FastLineBitmapSeries` between `SfChart.SuspendSeriesNotification()` and
`SfChart.ResumeSeriesNotification()`, the x-axis keeps the range of the first update and no longer follows the data.
The same code with a `FastLineSeries` works.

Syncfusion.SfChart.WPF 35.1.46 (latest on nuget.org), .NET Framework 4.8.

![Left: FastLineSeries, x-axis 0..50. Right: FastLineBitmapSeries with the same points, x-axis stuck at 0..1.](screenshot.png)

## Steps to reproduce

1. Clone the repository and open `SfChartSuspendResumeRepro.sln` in Visual Studio.
2. Start the app (F5).
3. Both charts receive the same point every 200 ms, added like this:
   ```csharp
   chart.SuspendSeriesNotification();
   data.Add(point);                 // ObservableCollection bound to ItemsSource
   chart.ResumeSeriesNotification();
   ```

**Expected:** both x-axes grow with the data.
**Actual:** the left chart (`FastLineSeries`) grows; the right chart (`FastLineBitmapSeries`) stays at `0 .. 1`.
The line under each chart shows the last x value and the current x-axis range.

Clearing the checkbox at the top adds the points without suspend/resume; then both charts work.

## Root cause

In 35.1.46:

1. `FastLineBitmapSegment.SetRange()` takes the x range from `Series.MinimumXValue` / `Series.MaximumXValue` while
   the x values are ascending (`isLinearData`).
2. These cached values are only updated per point in `ChartSeriesBase.SetIndividualPoint()` and when
   `FastLineBitmapSeries.CreateSegments()` creates the segment.
3. While notifications are suspended, `ChartSeriesBase.OnDataCollectionChanged()` skips `SetIndividualPoint()` for
   `Add`. `ChartSeriesBase.ResumeNotification()` then regenerates the points with `GeneratePoints(...)`, but does not
   update `MinimumXValue` / `MaximumXValue`, and `CreateSegments()` only calls `Segment.SetData(...)` on the existing
   segment.
4. `SetRange()` keeps using the stale `MaximumXValue` from the first update.

`FastLineSegment.SetRange()` (`FastLineSeries`) computes the range from the actual x values, so it is not affected.

## Suggested fix

Update the cached range whenever the points are regenerated, for example at the end of `GeneratePoints` or before
`Segment.SetData(...)` in `FastLineBitmapSeries.CreateSegments()`:

```csharp
if (ActualXValues is IList<double> xValues && xValues.Count > 0)
{
    MinimumXValue = xValues.Min();
    MaximumXValue = xValues.Max();
}
```
