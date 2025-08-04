using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    internal enum HeaderButtonTypes
    {
        Minimize,
        Maximize,
        Close,
    }

    /// <summary>
    /// Determines what is the current status of installation
    /// </summary>
    public enum InstallationStates
    {
        NotInstalled = 0,
        IsInstalled,
        IsOlderVersionInstalled,
    }
}
