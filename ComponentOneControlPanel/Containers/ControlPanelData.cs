using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class ControlPanelData
    {
        public ObservableCollection<Edition> Editions { get; set; }
        public ObservableCollection<C1LiveSub> BuildRepository { get; set; }
        public ObservableCollection<C1App> Apps { get; set; }
        public List<FallBackFolder> FallBackFolders { get; set; }
        public int ServiceConnectionType { get; set; }
        public string Service1Url { get; set; }
        public string LatestNewsLink { get; set; }
        public List<string> CommonInstallationItems { get; set; }
    }
}
