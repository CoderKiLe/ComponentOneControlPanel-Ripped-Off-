using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class GacDll
    {
        public event EventHandler LogGenerated;
        public string Base { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }

        Log _operationLog;

        /// <summary>
        /// puts an assembly with the specified path
        /// to GAC
        /// </summary>
        /// <param name="path"></param>
        public void Gac(string path)
        {
            try
            {
                var gacUtilExe = SystemIO.Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe"
                );
                if (!File.Exists(gacUtilExe))
                    File.WriteAllBytes(gacUtilExe, Properties.Resources.gacutil);
                var gacUtilConfig = SystemIO.Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe.config"
                );
                if (!File.Exists(gacUtilConfig))
                    File.WriteAllBytes(gacUtilConfig, Properties.Resources.gacutil_exe);
                _operationLog = new Log { LogText = $"Gacing {path}", StartTime = DateTime.Now };
                if (!File.Exists(path))
                    return;
                string args = $"/i \"{path}\"";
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
                EndLog(true);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// puts an assembly to gac
        /// does not fail the operation
        /// when this action fails
        /// </summary>
        public void Gac()
        {
            try
            {
                var gacUtilExe = SystemIO.Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe"
                );
                if (!File.Exists(gacUtilExe))
                    File.WriteAllBytes(gacUtilExe, Properties.Resources.gacutil);
                var gacUtilConfig = SystemIO.Path.Combine(
                    RegistryOps.GetDownLoadFolderFromRegistry(),
                    "gacutil.exe.config"
                );
                if (!File.Exists(gacUtilConfig))
                    File.WriteAllBytes(gacUtilConfig, Properties.Resources.gacutil_exe);
                var path = DirectoryOps.DecodeBaseDirectory(Base);
                if (
                    string.IsNullOrEmpty(path)
                    || !Directory.Exists(path)
                    || !SystemIO.Path.IsPathRooted(path)
                )
                    return;
                path = SystemIO.Path.Combine(path, Path);
                if (!Directory.Exists(path))
                    return;
                _operationLog = new Log { LogText = $"Gacing {Name}", StartTime = DateTime.Now };
                path = SystemIO.Path.Combine(path, $"{Name}.dll");
                if (!File.Exists(path))
                    return;
                string args = $"/i \"{path}\"";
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
                EndLog(true);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result, string error = "")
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
