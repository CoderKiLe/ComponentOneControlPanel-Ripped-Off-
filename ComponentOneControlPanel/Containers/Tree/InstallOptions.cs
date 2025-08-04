using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class InstallOption
    {
        public string Display { get; set; }
        public int Level { get; set; }
        public bool IsExpanded { get; set; }
        public bool IsSelected { get; set; }
        public bool IsChecked { get; set; }
        public string Tag { get; set; }
        public ObservableCollection<InstallOption> InstallOptions { get; set; }
    }
}
