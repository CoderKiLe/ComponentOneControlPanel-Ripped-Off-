using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class C1Live
    {
        public string Name { get; set; }
        public string Order { get; set; }
        public ObservableCollection<C1LiveSub> Subs { get; set; }
    }
}
