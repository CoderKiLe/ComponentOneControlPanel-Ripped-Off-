using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class ProductCondition
    {
        public string Product { get; set; }
        public string Version { get; set; }
        public EditionInstallationStatus InstallationState { get; set; }
    }
}
