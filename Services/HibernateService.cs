using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace HibernateNow.Services
{
    public class HibernateService
    {
        [DllImport("powrprof.dll", SetLastError = true)]
        private static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

        public async Task HibernateAfterDelayAsync(int seconds, Action<int>? onCountdown = null)
        {
            for (int i = seconds; i > 0; i--)
            {
                onCountdown?.Invoke(i);
                await Task.Delay(1000);
            }

            HibernateNow();
        }

        public void HibernateNow()
        {
            try
            {
                // Try using Windows API first
                SetSuspendState(true, false, false);
            }
            catch
            {
                // Fallback to command line if API fails
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "shutdown",
                        Arguments = "/h",
                        CreateNoWindow = true,
                        UseShellExecute = false
                    });
                }
                catch
                {
                    // Ignore if both methods fail
                }
            }
        }
    }
}
