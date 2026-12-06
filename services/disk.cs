using System.Diagnostics;
using System.Windows.Threading;

namespace MyApplication.Services
{
    public class DiskMonitor
    {
        private readonly PerformanceCounter disk;
        private readonly DispatcherTimer timer;
        private Action<float>? onDiskUpdated;

        public DiskMonitor()
        {
            disk = new PerformanceCounter(
                "PhysicalDisk",
                "Disk Read Bytes/sec",
                "_Total"
            );
            disk.NextValue();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateDisk;
        }

        public void Start()
        {
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            disk.Dispose();
        }

        public void OnDiskupdated(Action<float> callback)
        {
            onDiskUpdated = callback;
        }

        private void UpdateDisk(object? sender, EventArgs e)
        {
            float usage = disk.NextValue();
            onDiskUpdated?.Invoke(usage);
        }
    }
}