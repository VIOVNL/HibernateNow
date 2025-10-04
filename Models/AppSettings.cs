using System;

namespace HibernateNow.Models
{
    public class AppSettings
    {
        public string HotkeyModifiers { get; set; } = "Control+Alt";
        public string HotkeyKey { get; set; } = "H";
        public int DelaySeconds { get; set; } = 5;
        public bool StartWithWindows { get; set; } = false;
    }
}
