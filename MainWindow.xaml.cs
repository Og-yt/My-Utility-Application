using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using MyApplication.Services;

namespace MyApplication
{
    public partial class MainWindow : Window
    {
        private readonly CPUMonitor cpuMonitor;
        private readonly MemoryMonitor memoryMonitor;
        private readonly DiskMonitor diskMonitor;

        public MainWindow()
        {
            InitializeComponent();

            // CPU
            cpuMonitor = new CPUMonitor();
            cpuMonitor.OnCpuUpdated(UpdateCPU);
            cpuMonitor.Start();

            Closed += (sender, e) =>
            {
                cpuMonitor.Stop();
            };

            // Memory
            memoryMonitor = new MemoryMonitor();
            memoryMonitor.OnMemoryUpdated(UpdateMemory);
            memoryMonitor.Start();

            Closed += (sender, e) =>
            {
                memoryMonitor.Stop();
            };

            // Disk
            diskMonitor = new DiskMonitor();
            diskMonitor.OnDiskUpdated(UpdateDisk);
            diskMonitor.Start();

            Closed += (sender, e) =>
            {
                diskMonitor.Stop();
            };
        }

        private void UpdateCPU(float usage)
        {
            CpuText.Text = $"{usage:F2}%";
            CpuBar.Value = usage;
        }

        private void UpdateMemory(float usage)
        {
            MemoryText.Text = $"{usage:F2}%";
            MemoryBar.Value = usage;
        }

        private void UpdateDisk(float usage)
        {
            DiskText.Text = $"{usage:F2}%";
            DiskBar.Value = usage;
        }

        private void OnExitClicked(object sender, RoutedEventArgs e)
        {
            cpuMonitor.Stop();
            memoryMonitor.Stop();
            diskMonitor.Stop();
            Close();
        }
    }
}