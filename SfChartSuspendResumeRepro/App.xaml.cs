using System;
using System.Windows;

namespace SfChartSuspendResumeRepro;

public partial class App : Application
{
    public App()
    {
        // Optional: avoids the trial license dialog.
        var licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
        if (!string.IsNullOrEmpty(licenseKey))
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);
    }
}
