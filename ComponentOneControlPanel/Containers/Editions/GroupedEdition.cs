using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers.Editions
{
    /// <summary>
    /// container for a group of editions
    /// </summary>
    public class GroupedEdition
    {
        public string Group { get; set; }
        public ObservableCollection<Edition> Editions { get; set; }
    }
}
