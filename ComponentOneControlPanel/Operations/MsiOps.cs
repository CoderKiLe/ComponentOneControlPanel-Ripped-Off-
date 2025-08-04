using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// handles the msi installation/uninstallation
    /// </summary>
    internal static class MsiOps
    {
        [DllImport("msi.dll", CharSet = CharSet.Unicode)]
        static extern int MsiQueryFeatureState(string product, string featureBuffer);

        [DllImport("msi.dll", CharSet = CharSet.Unicode)]
        internal static extern uint MsiEnableLog(
            uint dwLogMode,
            string szLogFile,
            uint dwLogAttributes
        );

        [DllImport("msi.dll", CharSet = CharSet.Unicode)]
        internal static extern uint MsiInstallProduct(string szPackagePath, string szCommandLine);

        [DllImport("msi.dll", CharSet = CharSet.Unicode)]
        internal static extern uint MsiSetInternalUI(uint dwUILevel, IntPtr phWnd);

        [DllImport("msi.dll", CharSet = CharSet.Unicode)]
        internal static extern uint MsiCloseAllHandles();

        [DllImport("Msi")]
        internal static extern uint MsiConfigureProductEx(
            string szProduct,
            int iInstallLevel,
            int eInstallState,
            string szCommandLine
        );

        [DllImport("Msi")]
        public static extern uint MsiSetExternalUIRecord(
            InstallUiHandlerRecord puiHandler,
            int dwMessageFilter,
            IntPtr pvContext,
            out InstallUiHandlerRecord ppuiPrevHandler
        );

        public delegate int InstallUiHandlerRecord(
            IntPtr pvContext,
            uint iMessageType,
            IntPtr hRecord
        );

        internal static int QueryFeatureState(string product, string feature)
        {
            return MsiQueryFeatureState(product, feature);
        }

        internal static uint UninstallMsi(
            string productCode,
            string tempDirectory,
            string logFile,
            string args = ""
        )
        {
            try
            {
                MsiSetInternalUI(2, IntPtr.Zero);
                MsiEnableLog(8092, Path.Combine(tempDirectory, logFile), 0u + 0u);
                return MsiConfigureProductEx(productCode, 0, 2, args + " REBOOT=ReallySuppress");
            }
            catch
            {
                return 1;
            }
        }

        internal static uint InstallMsi(string path, string logFile, string args = "")
        {
            try
            {
                MsiSetInternalUI(2, IntPtr.Zero);
                MsiEnableLog(8092, logFile, 0u + 0u);
                return MsiInstallProduct(path, args + " REBOOT=ReallySuppress");
            }
            catch
            {
                return 1;
            }
        }
    }
}
