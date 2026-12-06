using System.Diagnostics;
using System.Windows.Threading;

namespace MyApplication.Services
{
    public class CPUMonitor
    {
        private readonly PerformanceCounter cpu;
        private readonly DispatcherTimer timer;
        private Action<float>? onCpuUpdated;

        public CPUMonitor()
        {
            cpu = new PerformanceCounter(
                "Processor",
                "% Processor Time",
                "_Total"
            );
            cpu.NextValue();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateCPU;
        }

        public void Start()
        {
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            cpu.Dispose();
        }

        public void OnCpuUpdated(Action<float> callback)
        {
            onCpuUpdated = callback;
        }

        private void UpdateCPU(object? sender, EventArgs e)
        {
            float usage = cpu.NextValue();
            onCpuUpdated?.Invoke(usage);
        }
    }
}