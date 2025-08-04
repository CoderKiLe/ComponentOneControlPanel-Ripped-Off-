using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container to serialize the latest version details from data on server
    /// </summary>
    public class LatestVersionDetails
    {
        public string LatestVersion { get; set; }
        public string LatestSHA { get; set; }
        public string LatestUrl { get; set; }
        public string ControlPanelJsonSha { get; set; }
        public string UpdatesJsonSha { get; set; }
        public int ServiceConnectionType { get; set; }
    }
}
