using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.IO;

namespace server_monitor_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var hostname = Environment.MachineName;
            var uptimeHours = GetUptimeHours();
            var (memoryUsedMb, memoryTotalMb) = GetMemoryInfo();
            var (diskUsedGb, diskTotalGb) = GetDiskInfo();

            return Ok(new
            {
                hostname,
                uptimeHours,
                memoryUsedMb,
                memoryTotalMb,
                diskUsedGb,
                diskTotalGb
            });
        }

        private static double GetUptimeHours()
        {
            var uptimeText = System.IO.File.ReadAllText("/proc/uptime");
            var firstValue = uptimeText.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
            var uptimeSeconds = double.Parse(firstValue, CultureInfo.InvariantCulture);

            return Math.Round(uptimeSeconds / 3600.0, 2);
        }

        private static (double usedMb, double totalMb) GetMemoryInfo()
        {
            var lines = System.IO.File.ReadAllLines("/proc/meminfo");

            double totalKb = 0;
            double availableKb = 0;

            foreach (var line in lines)
            {
                if (line.StartsWith("MemTotal:"))
                {
                    totalKb = ParseKbLine(line);
                }
                else if (line.StartsWith("MemAvailable:"))
                {
                    availableKb = ParseKbLine(line);
                }
            }

            var usedKb = totalKb - availableKb;

            return (
                Math.Round(usedKb / 1024.0, 2),
                Math.Round(totalKb / 1024.0, 2)
            );
        }

        private static (double usedGb, double totalGb) GetDiskInfo()
        {
            var drive = new DriveInfo("/");

            var totalGb = drive.TotalSize / 1024.0 / 1024.0 / 1024.0;
            var freeGb = drive.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;
            var usedGb = totalGb - freeGb;

            return (
                Math.Round(usedGb, 2),
                Math.Round(totalGb, 2)
            );
        }

        private static double ParseKbLine(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return double.Parse(parts[1], CultureInfo.InvariantCulture);
        }
    }
}
