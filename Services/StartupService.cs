using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using Microsoft.Win32;

namespace HibernateNow.Services
{
    public class StartupService
    {
        private const string AppName = "HibernateNow";
        private const string RegistryRunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string RegistryExplorerKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        
        public string LastError { get; private set; } = string.Empty;

        public bool IsStartupEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryRunKey, false);
                var value = key?.GetValue(AppName);
                return value != null && !string.IsNullOrWhiteSpace(value.ToString());
            }
            catch
            {
                return false;
            }
        }

        public string GetCurrentExePath()
        {
            // For single-file published apps, use Environment.ProcessPath
            var exePath = Environment.ProcessPath;
            
            // Fallback to Assembly location if ProcessPath is null
            if (string.IsNullOrEmpty(exePath))
            {
                exePath = Assembly.GetExecutingAssembly().Location;
                
                // If it's a .dll, try to get the .exe path
                if (!string.IsNullOrEmpty(exePath) && exePath.EndsWith(".dll"))
                {
                    exePath = exePath.Replace(".dll", ".exe");
                }
            }

            return exePath ?? string.Empty;
        }

        public bool SetStartupEnabled(bool enabled)
        {
            LastError = string.Empty;
            
            try
            {
                // Ensure the Run key exists
                using var key = Registry.CurrentUser.OpenSubKey(RegistryRunKey, true) 
                    ?? Registry.CurrentUser.CreateSubKey(RegistryRunKey);
                
                if (key == null)
                {
                    LastError = "Failed to open/create registry key";
                    return false;
                }

                if (enabled)
                {
                    var exePath = GetCurrentExePath();

                    if (string.IsNullOrEmpty(exePath))
                    {
                        LastError = "Could not determine executable path";
                        return false;
                    }
                    
                    if (!File.Exists(exePath))
                    {
                        LastError = $"Executable not found at: {exePath}";
                        return false;
                    }

                    // Set the Run key with quoted path
                    key.SetValue(AppName, $"\"{exePath}\"", RegistryValueKind.String);
                    
                    // Enable it in the StartupApproved key for Windows 10/11
                    EnableInStartupApproved();
                    
                    // Verify it was set
                    var verifyValue = key.GetValue(AppName);
                    if (verifyValue == null)
                    {
                        LastError = "Registry value was not set successfully";
                        return false;
                    }
                    
                    return true;
                }
                else
                {
                    key.DeleteValue(AppName, false);
                    RemoveFromStartupApproved();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LastError = $"Exception: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"SetStartupEnabled error: {ex}");
                return false;
            }
        }

        private void EnableInStartupApproved()
        {
            try
            {
                // Create or open the StartupApproved key
                using var key = Registry.CurrentUser.OpenSubKey(RegistryExplorerKey, true)
                    ?? Registry.CurrentUser.CreateSubKey(RegistryExplorerKey);
                    
                if (key != null)
                {
                    // Set enabled status (bytes: enabled = 02,00,00,00,00,00,00,00,00,00,00,00)
                    byte[] enabledBytes = new byte[] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                    key.SetValue(AppName, enabledBytes, RegistryValueKind.Binary);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnableInStartupApproved error: {ex.Message}");
                // If the key doesn't exist, Windows will create it automatically
                // when the user opens Settings > Apps > Startup
            }
        }

        private void RemoveFromStartupApproved()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryExplorerKey, true);
                key?.DeleteValue(AppName, false);
            }
            catch
            {
                // Ignore if doesn't exist
            }
        }
    }
}
