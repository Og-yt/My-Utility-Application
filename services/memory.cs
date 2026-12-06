using System.Diagnostics;
using System.Windows.Threading;

namespace MyApplication.Services
{
    public class MemoryMonitor
    {
        private readonly PerformanceCounter memory;
        private readonly DispatcherTimer timer;
        private Action<float>? onMemoryUpdated;

        public MemoryMonitor()
        {
            memory = new PerformanceCounter(
                "Memory",
                "% Committed Bytes In Use"
            );
            memory.NextValue();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateMemory;
        }

        public void Start()
        {
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            memory.Dispose();
        }

        public void OnMemoryUpdated(Action<float> callBack)
        {
            onMemoryUpdated = callBack;
        }

        private void UpdateMemory(object? sender, EventArgs e)
        {
            float usage = memory.NextValue();
            onMemoryUpdated?.Invoke(usage);
        }
    }
}