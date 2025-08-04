using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// Container for InstallationStatus
    /// </summary>
    public class EditionInstallationStatus
    {
        public InstallationStates InstallationState { get; set; }
        public bool IsSamplesInstalled { get; set; }
        public string UninstallString { get; set; }
        public List<string> FrameWorkInstalled { get; set; }
        public Version InstalledVersion { get; set; }
    }
}
