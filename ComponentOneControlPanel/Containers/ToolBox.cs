using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// Container for the toolbox items
    /// </summary>
    public class ToolBox
    {
        public event EventHandler LogGenerated;
        string _toolBoxItems;
        public string ToolBoxItems
        {
            get { return _toolBoxItems; }
            set
            {
                var convertedString = Encoding.UTF8.GetString(Convert.FromBase64String(value));
                if (convertedString != _toolBoxItems)
                {
                    _toolBoxItems = convertedString;
                }
            }
        }
        public string File { get; set; }
        public List<ToolBoxItemPath> Paths { get; set; }

        /// <summary>
        /// creates the .pkgdef file
        /// for displaying toolbox items in
        /// visual studio
        /// </summary>
        /// <returns></returns>
        public bool InstallToolBoxItems(string toolboxVersion, string programFilesPath)
        {
            try
            {
                var toolBoxitems = string.Format(ToolBoxItems, toolboxVersion, programFilesPath);
                foreach (var path in Paths)
                {
                    path.LogGenerated += (sender, e) => LogGenerated(this, e);
                    path.InstallToolBoxItems(File, toolBoxitems);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
