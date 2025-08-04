using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Containers;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs various GAC related operations
    /// </summary>
    internal class GacOps
    {
        internal static event EventHandler LogGenerated;
        static Log _operationLog;

        /// <summary>
        /// removes an assembly from GAC
        /// by using gacutil
        /// </summary>
        internal static void UnGac(string assembly)
        {
            try
            {
                var gacUtilExe = Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe"
                );
                if (!File.Exists(gacUtilExe))
                    File.WriteAllBytes(gacUtilExe, Properties.Resources.gacutil);
                var gacUtilConfig = Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe.config"
                );
                if (!File.Exists(gacUtilConfig))
                    File.WriteAllBytes(gacUtilConfig, Properties.Resources.gacutil_exe);
                string args = $"/u {assembly}";
                _operationLog = new Log
                {
                    LogText = $"Ungacing {assembly}",
                    StartTime = DateTime.Now,
                };
                var processInfo = new ProcessStartInfo(gacUtilExe, args)
                {
                    CreateNoWindow = !Properties.Settings.Default.DisplayUnZip,
                    WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden,
                };
                using (Process process = Process.Start(processInfo))
                {
                    process.WaitForExit();
                }
                EndLog(true, string.Empty);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        static void EndLog(bool result, string error)
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = error;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
        }
    }
}
