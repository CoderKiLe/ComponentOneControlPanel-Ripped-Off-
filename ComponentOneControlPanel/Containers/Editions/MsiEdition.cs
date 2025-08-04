using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using C1.Tools.ComponentOneControlPanel.Operations;
using static C1.Tools.ComponentOneControlPanel.Containers.Editions.MsiEdition;
using static C1.Tools.ComponentOneControlPanel.Operations.MsiOps;

namespace C1.Tools.ComponentOneControlPanel.Containers.Editions
{
    /// <summary>
    /// container for an msi edition
    /// if the installation type is msi
    /// </summary>
    internal class MsiEdition
    {
        internal event EventHandler ProgressChanged;
        MsiOps.InstallUiHandlerRecord _installUiHandlerRecord;
        internal int InstallActions { get; set; }
        internal List<string> UninstallPGuids { get; set; }
        internal string MsiSKU { get; set; }

        int _currentProgress;
        int _currentMsi = 0;
        string _msiFileName;

        /// <summary>
        /// installs a downloaded msi
        /// </summary>
        /// <param name="downloadedMsi"></param>
        /// <param name="log"></param>
        /// <param name="args"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal bool InstallMsi(
            string downloadedMsi,
            string log,
            string args,
            out string error,
            out List<Log> logs
        )
        {
            error = "";
            logs = new List<Log>();
            var subLog = new Log();
            _msiFileName = Path.GetFileName(downloadedMsi);
            try
            {
                _installUiHandlerRecord = InstallUiHandlerRecord;
                _currentProgress = 1;
                var tx = (1 << (0x08000000 >> 24));
                var productHandle = IntPtr.Zero;
                MsiOps.InstallUiHandlerRecord prev = null;

                var setEx = MsiOps.MsiSetExternalUIRecord(
                    _installUiHandlerRecord,
                    tx,
                    productHandle,
                    out prev
                );
                log = Path.Combine(RegistryOps.GetDownLoadFolderFromRegistry(), log);
                subLog.LogText = $"Installing {Path.GetFileName(downloadedMsi)}.Log file at {log}";
                var result = MsiOps.InstallMsi(downloadedMsi, log, args);
                bool success = (result == 0) || (result == 1605);
                if (!success)
                    throw new Exception(
                        string.Format(
                            App.Current.Resources["msiErrorText"].ToString(),
                            downloadedMsi,
                            log
                        )
                    );
                subLog.Result = true;
                logs.Add(subLog);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                subLog.Result = false;
                subLog.Error = ex.Message;
                logs.Add(subLog);
                return false;
            }

            return true;
        }

        /// <summary>
        /// uninstalls all previous product Guids
        /// </summary>
        /// <returns></returns>
        internal bool UninstallMsi(out string error, out List<Log> logs)
        {
            error = "";
            logs = new List<Log>();
            var subLog = new Log();
            try
            {
                _installUiHandlerRecord = UnInstallUiHandlerRecord;
                foreach (var pGuid in UninstallPGuids)
                {
                    _currentProgress = 1;
                    _currentMsi++;
                    var tx = (1 << (0x08000000 >> 24));
                    var productHandle = IntPtr.Zero;
                    MsiOps.InstallUiHandlerRecord prev = null;

                    var setEx = MsiOps.MsiSetExternalUIRecord(
                        _installUiHandlerRecord,
                        tx,
                        productHandle,
                        out prev
                    );
                    var logFile = Path.Combine(
                        RegistryOps.GetDownLoadFolderFromRegistry(),
                        pGuid + ".log"
                    );
                    subLog.LogText = $"Uninstalling {pGuid}.Log file at {logFile}";
                    var result = MsiOps.UninstallMsi(
                        pGuid,
                        RegistryOps.GetDownLoadFolderFromRegistry(),
                        pGuid + ".log"
                    );
                    bool success = (result == 0) || (result == 1605);
                    if (!success)
                        throw new Exception(
                            string.Format(
                                App.Current.Resources["msiErrorText"].ToString(),
                                "",
                                logFile
                            )
                        );
                    subLog.Result = true;
                    logs.Add(subLog);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                subLog.Result = false;
                subLog.Error = ex.Message;
                logs.Add(subLog);
                return false;
            }

            return true;
        }

        int InstallUiHandlerRecord(IntPtr pvContext, uint iMessageType, IntPtr hRecord)
        {
            _currentProgress++;
            ProgressChanged?.Invoke(
                this,
                new ProgressArg
                {
                    Progress = Convert.ToInt32(
                        (Convert.ToDouble(_currentProgress) / Convert.ToDouble(InstallActions))
                            * 100
                    ),
                    Message = string.Format(
                        App.Current.Resources["installMsiFileText"].ToString(),
                        _msiFileName
                    ),
                }
            );

            return 0;
        }

        int UnInstallUiHandlerRecord(IntPtr pvContext, uint iMessageType, IntPtr hRecord)
        {
            _currentProgress++;
            ProgressChanged?.Invoke(
                this,
                new ProgressArg
                {
                    Progress = Convert.ToInt32(
                        (Convert.ToDouble(_currentProgress) / Convert.ToDouble(InstallActions))
                            * 100
                    ),
                    Message = string.Format(
                        App.Current.Resources["uninstallPrevMsiText"].ToString(),
                        _currentMsi,
                        UninstallPGuids.Count
                    ),
                }
            );

            return 0;
        }
    }
}
