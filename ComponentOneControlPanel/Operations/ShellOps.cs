using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs Shell32 operations
    /// </summary>
    internal class ShellOps
    {
        [DllImport("Shell32.dll")]
        private static extern int SHChangeNotify(
            int eventId,
            int flags,
            IntPtr item1,
            IntPtr item2
        );

        /// <summary>
        /// refreshes the desktop
        /// </summary>
        internal static void RefreshDeskTop()
        {
            SHChangeNotify(0x8000000, 0x1000, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
