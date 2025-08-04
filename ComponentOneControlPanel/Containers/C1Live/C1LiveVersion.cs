using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Containers.Editions;
using C1.Tools.ComponentOneControlPanel.Operations;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for a version
    /// to be visible in the
    /// Build repository section
    /// </summary>
    public class C1LiveVersion : INotifyPropertyChanged
    {
        public event EventHandler OperationCompleted;
        public event EventHandler DownloadCompleted;
        public event PropertyChangedEventHandler PropertyChanged;
        #region ***vars
        int _currentState = 0;
        string _errorMessage;
        int _totalCount = 0;
        string _updateText;
        string _stateProgressText;
        Log _operationLog = new Log();
        Log _subLog = new Log();
        Activity OperationActivity = new Activity();
        bool _errorDownloadFiles;
        bool _aborted;
        private Action<MessageArg> _messageUpdatedChangedHandler;
        private Action<DownloadFileArg> _progressChangedHandler;
        #endregion

        #region ***Properties

        public bool IsAborted
        {
            get { return _aborted; }
            set
            {
                if (value != _aborted)
                {
                    _aborted = value;
                    if (value)
                    {
                        foreach (var directory in Directories)
                        {
                            directory.Abort();
                        }
                    }
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAborted)));
                }
            }
        }
        public string Version { get; set; }
        public string DownloadZip { get; set; }
        public string Prerelease { get; set; }
        public string ChangeLog { get; set; }
        public string ReadMe { get; set; }
        public ToolBox ToolBox { get; set; }
        public List<InstallationDirectory> Directories { get; set; }
        public List<RegistryEntry> RegistryEntries { get; set; }
        #endregion
        internal void Update(
            Action<DownloadFileArg> progresseventHandler,
            Action<MessageArg> progressTextChangedEventHandler,
            string downloadFolder,
            List<BackUpDirectory> backupDirectories,
            List<GacDll> ungacDlls,
            List<RegistryEntry> RemoveRegistryEntries,
            string installationDirectory
        )
        {
            _progressChangedHandler = progresseventHandler;
            _messageUpdatedChangedHandler = progressTextChangedEventHandler;

            _errorDownloadFiles = false;
            _operationLog = new Log();
            _subLog = new Log();
            _totalCount = Directories.Sum(directory => directory.Extracts?.Count ?? 0);
            _updateText = string.Format(
                App.Current.Resources["dwnLoadFlsStr"].ToString(),
                1,
                _totalCount
            );
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
            _stateProgressText = App.Current.Resources["dwnLoadFlsStr"].ToString();

            try
            {
                #region ***downloadfiles
                _subLog = new Log { LogText = "Downloading files", StartTime = DateTime.Now };
                foreach (var directory in Directories)
                {
                    if (directory == null)
                        continue;
                    if (_errorDownloadFiles || IsAborted)
                    {
                        return;
                    }
                    directory.DownloadCompleted += Directory_DownloadCompleted;
                    directory.ExtractionCompleted += Directory_ExtractionCompleted;
                    directory.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    directory.StateProgressed += Directory_StateProgressed;
                    directory.DownloadFiles(progresseventHandler, downloadFolder, null);
                }

                AddSubLog(_subLog);
                #endregion

                DownloadCompleted?.Invoke(this, EventArgs.Empty);

                #region *** Deleting residue directories
                _totalCount = backupDirectories == null ? 0 : backupDirectories.Count;
                _currentState = 0;
                _subLog = new Log
                {
                    LogText = "Deleting backing up directories",
                    StartTime = DateTime.Now,
                };

                DirectoryOps.LogGenerated += (sender, e) =>
                    Version_SubLogGenerated(sender, e, _subLog);

                if (backupDirectories?.Count > 0)
                {
                    foreach (var directory in backupDirectories)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["delBkDirsText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        if (!DirectoryOps.DeleteBackUpDirectory(directory))
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                }

                AddSubLog(_subLog);
                DirectoryOps.LogGenerated -= (sender, e) =>
                    Version_SubLogGenerated(sender, e, _subLog);
                #endregion

                #region *** Backing up directories
                _currentState = 0;
                _subLog = new Log { LogText = "Backing up directories", StartTime = DateTime.Now };

                DirectoryOps.LogGenerated += (sender, e) =>
                    Version_SubLogGenerated(sender, e, _subLog);

                if (backupDirectories?.Count > 0)
                {
                    foreach (var directory in backupDirectories)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["bkDirsText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        if (!DirectoryOps.BackUpDirectory(directory))
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                }

                AddSubLog(_subLog);
                #endregion

                #region *** removing files from GAC
                _totalCount = ungacDlls == null ? 0 : ungacDlls.Count;
                _currentState = 0;

                if (ungacDlls != null)
                {
                    _subLog = new Log
                    {
                        LogText = "Removing files from gac",
                        StartTime = DateTime.Now,
                    };

                    GacOps.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);

                    foreach (var gacDll in ungacDlls)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["ungacText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        GacOps.UnGac(gacDll.Name);
                    }
                    AddSubLog(_subLog);

                    GacOps.LogGenerated -= (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                }
                #endregion

                #region *** removing registry entries
                if (RemoveRegistryEntries != null)
                {
                    _totalCount = RemoveRegistryEntries.Count;
                    _currentState = 0;
                    _subLog = new Log
                    {
                        LogText = "Removing from registry",
                        StartTime = DateTime.Now,
                    };

                    foreach (var registryEntry in RemoveRegistryEntries)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["remRegText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        registryEntry.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        if (!registryEntry.Remove(out _errorMessage))
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }

                    AddSubLog(_subLog);
                }
                #endregion

                #region *** creat root directories
                _totalCount = Directories == null ? 0 : Directories.Count;
                _currentState = 0;
                _subLog = new Log { LogText = "Creating directories", StartTime = DateTime.Now };

                DirectoryOps.LogGenerated += (sender, e) =>
                    Version_SubLogGenerated(sender, e, _subLog);

                if (Directories?.Count > 0)
                {
                    foreach (var directory in Directories)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["crtDirText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        if (directory == null)
                            continue;
                        if (!directory.CreateDirectory())
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                }

                AddSubLog(_subLog);
                #endregion

                #region ***unzipping files
                _currentState = 1;
                _totalCount = Directories.Sum(directory => directory.Extracts?.Count ?? 0);
                _updateText = string.Format(
                    App.Current.Resources["UnzpFlText"].ToString(),
                    _currentState,
                    _totalCount
                );
                _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
                _stateProgressText = App.Current.Resources["UnzpFlText"].ToString();
                _subLog = new Log { LogText = "Extracting files", StartTime = DateTime.Now };

                if (Directories?.Count > 0)
                {
                    foreach (var directory in Directories)
                    {
                        directory.ExtractionCompleted += Progress_HandlerUpdated;
                        if (!directory.ExtractFiles(progresseventHandler, downloadFolder, null))
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                }

                AddSubLog(_subLog);
                #endregion

                #region *** making entries to GAC
                if (ungacDlls?.Count > 0)
                {
                    _subLog = new Log { LogText = "Gacing assemblies", StartTime = DateTime.Now };
                    _currentState = 1;
                    _totalCount = ungacDlls?.Count ?? 0;
                    _stateProgressText = App.Current.Resources["adgacText"].ToString();
                    Version_StateProgressed(null, null);

                    foreach (var gacDll in ungacDlls)
                    {
                        Progress_HandlerUpdated(null, null);
                        gacDll.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        gacDll.Gac();
                        Version_StateProgressed(null, null);
                        //var path = gacDll.Name+".dll";
                        //var installedLocation = installationDirectory;
                        //var parseLocation = Path.Combine(installedLocation,"MESCIUS");
                        //if(!Directory.Exists(parseLocation))
                        //{
                        //    parseLocation = Path.Combine(installedLocation, "ComponentOne");
                        //    if (!Directory.Exists(parseLocation))
                        //        parseLocation = installedLocation;
                        //}
                        //try
                        //{
                        //    var dllPath = Directory.GetFiles(parseLocation,path,SearchOption.AllDirectories)
                        //        ?.FirstOrDefault();
                        //    gacDll.Gac(dllPath);
                        //    Version_StateProgressed(null, null);
                        //}
                        //catch { }
                    }

                    AddSubLog(_subLog);
                }
                #endregion

                #region *** making registry entries
                if (RegistryEntries?.Count > 0)
                {
                    _subLog = new Log
                    {
                        LogText = "Creating registry entries",
                        StartTime = DateTime.Now,
                    };
                    _currentState = 0;
                    _totalCount = RegistryEntries?.Count ?? 0;

                    var is64Bit = RegistryOps.CheckIf64();
                    var vS2022NotInstalled =
                        string.IsNullOrEmpty(
                            DirectoryOps.DecodeBaseDirectory("vs2k22prvextensions")
                        )
                        && string.IsNullOrEmpty(
                            DirectoryOps.DecodeBaseDirectory("vs2k22proextensions")
                        )
                        && string.IsNullOrEmpty(
                            DirectoryOps.DecodeBaseDirectory("vs2k22comuextensions")
                        )
                        && string.IsNullOrEmpty(
                            DirectoryOps.DecodeBaseDirectory("vs2k22entextensions")
                        );

                    foreach (var registryEntry in RegistryEntries)
                    {
                        _currentState++;
                        Progress_HandlerUpdated(null, null);
                        _stateProgressText = App.Current.Resources["crtRegText"].ToString();
                        Version_StateProgressed(null, null);
                        registryEntry.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        if (
                            !registryEntry.Add(
                                false,
                                vS2022NotInstalled,
                                is64Bit,
                                null,
                                out _errorMessage
                            )
                        )
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }

                    AddSubLog(_subLog);
                }
                #endregion

                #region *** making toolbox entries
                if (ToolBox != null)
                {
                    ToolBox.LogGenerated += Version_SubLogGenerated;
                    if (
                        !ToolBox.InstallToolBoxItems(
                            Version,
                            DirectoryOps.DecodeBaseDirectory("pgmfls")
                        )
                    )
                        throw new Exception();
                }
                #endregion

                #region *** removing empty directories
                _subLog = new Log
                {
                    LogText = "Removing empty directories",
                    StartTime = DateTime.Now,
                };

                if (Directories?.Count > 0)
                {
                    foreach (var directory in Directories)
                    {
                        directory.RemoveEmptyDirectories();
                    }
                }

                AddSubLog(_subLog);
                #endregion

                #region *** deleting backup directories
                _totalCount = backupDirectories == null ? 0 : backupDirectories.Count;
                _currentState = 0;
                _subLog = new Log
                {
                    LogText = "Deleting backup directories",
                    StartTime = DateTime.Now,
                };
                if (backupDirectories?.Count > 0)
                {
                    foreach (var directory in backupDirectories)
                    {
                        _currentState++;
                        Progress_HandlerUpdated(null, null);
                        _updateText = string.Format(
                            App.Current.Resources["delBkDirsText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        DirectoryOps.DeleteBackUpDirectory(directory);
                    }
                }

                AddSubLog(_subLog);
                #endregion

                DirectoryOps.DeleteDirectory(downloadFolder);

                EndLog();

                OperationActivity = new Activity
                {
                    ID = Guid.NewGuid().ToString(),
                    Time = DateTime.UtcNow.Ticks,
                    Type = 3,
                    Version = Version,
                };
                OperationCompleted?.Invoke(
                    this,
                    new OperationArg
                    {
                        Success = true,
                        OperationLog = _operationLog,
                        OperationActivity = OperationActivity,
                    }
                );
            }
            catch (Exception ex)
            {
                try
                {
                    RevertInstallation(backupDirectories, ungacDlls, installationDirectory);
                }
                catch { }

                EndLog(ex.Message);
                DirectoryOps.DeleteDirectory(downloadFolder);
                OperationCompleted?.Invoke(
                    this,
                    new OperationArg { Success = false, OperationLog = _operationLog }
                );
            }
        }

        /// <summary>
        /// reverts the installation
        /// to an earlier stable state
        /// </summary>
        void RevertInstallation(
            List<BackUpDirectory> backupDirectories,
            List<GacDll> UngacDlls,
            string installationDirectory
        )
        {
            #region *** reverting backup directories
            _currentState = 0;
            _totalCount = backupDirectories == null ? 0 : backupDirectories.Count;
            _subLog = new Log
            {
                LogText = "Reverting Back up directories",
                StartTime = DateTime.Now,
            };

            DirectoryOps.LogGenerated += (sender, e) => Version_SubLogGenerated(sender, e, _subLog);

            if (backupDirectories?.Count > 0)
            {
                foreach (var directory in backupDirectories)
                {
                    _currentState++;
                    _updateText = string.Format(
                        App.Current.Resources["revrtBkDirTxt"].ToString(),
                        _currentState,
                        _totalCount
                    );
                    _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
                    Progress_HandlerUpdated(null, null);
                    DirectoryOps.DeleteBackUpDirectory(directory, true);
                    DirectoryOps.BackUpDirectory(directory, true);
                }
            }

            AddSubLog(_subLog);
            #endregion

            #region *** making entries to GAC
            if (UngacDlls?.Count > 0)
            {
                _subLog = new Log { LogText = "Gacing assemblies", StartTime = DateTime.Now };
                _currentState = 1;
                _totalCount = UngacDlls?.Count ?? 0;
                _stateProgressText = App.Current.Resources["adgacText"].ToString();
                Version_StateProgressed(null, null);

                foreach (var gacDll in UngacDlls)
                {
                    Progress_HandlerUpdated(null, null);
                    gacDll.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    var path = gacDll.Name + ".dll";
                    var installedLocation = installationDirectory;
                    var parseLocation = Path.Combine(installedLocation, "MESCIUS");
                    if (!Directory.Exists(parseLocation))
                    {
                        parseLocation = Path.Combine(installedLocation, "ComponentOne");
                        if (!Directory.Exists(parseLocation))
                            parseLocation = installedLocation;
                    }
                    try
                    {
                        var dllPath = Directory
                            .GetFiles(parseLocation, path, SearchOption.AllDirectories)
                            ?.FirstOrDefault();
                        gacDll.Gac(dllPath);
                        Version_StateProgressed(null, null);
                    }
                    catch { }
                }

                AddSubLog(_subLog);
            }
            #endregion

            #region *** making registry entries
            if (RegistryEntries?.Count > 0)
            {
                _subLog = new Log
                {
                    LogText = "Reverting registry entries",
                    StartTime = DateTime.Now,
                };
                _currentState = 0;
                _totalCount = RegistryEntries?.Count ?? 0;

                var is64Bit = RegistryOps.CheckIf64();
                var vS2022NotInstalled =
                    string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22prvextensions"))
                    && string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22proextensions"))
                    && string.IsNullOrEmpty(
                        DirectoryOps.DecodeBaseDirectory("vs2k22comuextensions")
                    )
                    && string.IsNullOrEmpty(
                        DirectoryOps.DecodeBaseDirectory("vs2k22entextensions")
                    );

                foreach (var registryEntry in RegistryEntries)
                {
                    _currentState++;
                    Progress_HandlerUpdated(null, null);
                    _stateProgressText = App.Current.Resources["crtRegText"].ToString();
                    Version_StateProgressed(null, null);
                    registryEntry.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    registryEntry.Add(false, vS2022NotInstalled, is64Bit, null, out _errorMessage);
                }

                AddSubLog(_subLog);
            }
            #endregion

            #region *** making toolbox entries
            if (ToolBox != null)
            {
                ToolBox.LogGenerated += Version_SubLogGenerated;
                ToolBox.InstallToolBoxItems(Version, DirectoryOps.DecodeBaseDirectory("pgmfls"));
            }
            #endregion
        }

        private void Version_SubLogGenerated(object sender, EventArgs e)
        {
            try
            {
                _operationLog.SubLogs.Add(((LogEventArgs)e).OperationLog);
            }
            catch { }
        }

        private void Version_StateProgressed(object sender, EventArgs e)
        {
            _currentState++;
            if (_currentState > _totalCount)
                return;
            _updateText = string.Format(_stateProgressText, _currentState, _totalCount);
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
        }

        private void Directory_StateProgressed(object sender, EventArgs e)
        {
            _currentState++;
            if (_currentState > _totalCount)
                return;
            _updateText = string.Format(_stateProgressText, _currentState, _totalCount);
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
        }

        private void Version_SubLogGenerated(object sender, EventArgs e, Log logElement)
        {
            try
            {
                var opLog = ((LogEventArgs)e).OperationLog;
                if (logElement != null)
                {
                    logElement.SubLogs.Add(opLog);
                }
            }
            catch { }
        }

        private void Directory_ExtractionCompleted(object sender, EventArgs e) { }

        private void Directory_DownloadCompleted(object sender, EventArgs e)
        {
            var downLoadDataArg = (DownloadedDataArg)e;
            _errorDownloadFiles = downLoadDataArg.DownloadError || downLoadDataArg.DownloadAborted;
            if (downLoadDataArg.DownloadError)
            {
                _operationLog.SubLogs.Add(_subLog);
                _operationLog.Result = false;
                OperationCompleted?.Invoke(
                    this,
                    new OperationArg { Success = false, OperationLog = _operationLog }
                );
            }
            if (downLoadDataArg.DownloadAborted)
            {
                OperationCompleted?.Invoke(
                    this,
                    new OperationArg { Success = true, Aborted = true }
                );
            }
        }

        /// <summary>
        /// sets the completed time for sublog
        /// adds it to the main log
        /// </summary>
        /// <param name="subLog"></param>
        void AddSubLog(Log subLog)
        {
            try
            {
                subLog.Result = subLog.SubLogs.All(s => s.Result);
                subLog.EndTime = DateTime.Now;
                var timeTaken = (subLog.EndTime - subLog.StartTime);
                subLog.TotalTime =
                    $"{timeTaken.Minutes}m:{timeTaken.Seconds}s:{timeTaken.Milliseconds}ms";
                _operationLog.SubLogs.Add(subLog);
            }
            catch { }
        }

        /// <summary>
        /// Adds the completed time to the main log
        /// </summary>
        void EndLog(string errorMsg = "")
        {
            _operationLog.Result = _operationLog.SubLogs.All(s => s.Result);
            _operationLog.Error = errorMsg;
            _operationLog.EndTime = DateTime.Now;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s:{timeTaken.Milliseconds}ms";
        }

        /// <summary>
        /// updates UI with the progress text
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Progress_HandlerUpdated(object sender, EventArgs e)
        {
            _progressChangedHandler?.Invoke(
                new DownloadFileArg
                {
                    DownloadPercentage = Convert.ToInt32(
                        (Convert.ToDouble(_currentState) / Convert.ToDouble(_totalCount)) * 100
                    ),
                }
            );
        }
    }
}
