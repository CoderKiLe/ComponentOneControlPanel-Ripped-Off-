using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for the backup directory
    /// if existing it will be backed up during installation
    /// at the end of installation it will be deleted
    ///
    /// </summary>
    public class BackUpDirectory
    {
        public string Base { get; set; }
        public string Value { get; set; }
        public string BackedupValue { get; set; }
    }
}
