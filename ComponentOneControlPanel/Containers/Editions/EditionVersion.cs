using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Containers.Editions;
using C1.Tools.ComponentOneControlPanel.Operations;
using Newtonsoft.Json;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class EditionVersion
    {
        public event EventHandler OperationCompleted;
        public event EventHandler DownloadCompleted;
        private Action<MessageArg> _messageUpdatedChangedHandler;
        private Action<DownloadFileArg> _progressChangedHandler;
        public string ControlPanelEntry { get; set; }
        public string Version { get; set; }
        public bool UpdateJsIntellispell { get; set; }
        public string DisplayVersion { get; set; }
        public string ToolBoxVersion { get; set; }
        public string FrameWorkVersions { get; set; }
        public string DefaultCheckFrameWorks { get; set; }
        public List<GacDll> UngacDlls { get; set; }
        public List<GacDll> GacDlls { get; set; }
        public List<DbFactoryProvider> RemoveDbFactories { get; set; }
        public List<DbFactoryProvider> DbFactoryEntries { get; set; }
        public List<RegistryEntry> RemoveRegistryEntries { get; set; }
        public List<RegistryEntry> RegistryEntries { get; set; }
        public List<InstallationDirectory> Directories { get; set; }
        public List<FileDeposit> FileDeposits { get; set; }
        public List<ShortCut> ShortCuts { get; set; }
        public ToolBox ToolBox { get; set; }

        //public bool InstallSamples { get; set; }
        internal bool IsTrial { get; set; }
        internal string ProductGuidString { get; set; }
        internal string ProductSKU { get; set; }
        List<BackUpDirectory> _backupDirectories;
        InstallationDirectory _currentDirectory;
        bool _errorDownloadFiles = false;
        int _currentState = 0;
        int _totalCount = 0;
        string _updateText;
        string _stateProgressText;
        bool _abort = false;
        string _errorMessage;
        Log _operationLog = new Log();
        Log _subLog = new Log();
        List<Log> _msiSubLogs = new List<Log>();
        Activity OperationActivity = new Activity();

        /// <summary>
        /// performs the actual installation
        /// </summary>
        internal void InstallAndUninstall(
            Action<DownloadFileArg> progresseventHandler,
            Action<MessageArg> progressTextChangedEventHandler,
            string downloadFolder,
            List<BackUpDirectory> backupDirectories,
            List<BackupFile> backupFiles,
            bool unInstall,
            MsiEdition msiEdition,
            List<string> installedSKUList,
            List<string> installOptions,
            EditionInstallationStatus installationStatus,
            bool trial
        )
        {
            try
            {
                _errorDownloadFiles = _abort = false;
                FrameWorkVersions = PopulateInstalledFrameWorksForRegistry(installOptions);
                _messageUpdatedChangedHandler = progressTextChangedEventHandler;
                _progressChangedHandler = progresseventHandler;
                _operationLog.LogText +=
                    "Starting " + (!unInstall ? "Installation" : "Uninstallation");
                _operationLog.StartTime = DateTime.Now;

                if (Directories == null)
                    return;
                IsTrial = trial;
                //InstallSamples = IsTrial ? true : InstallSamples;
                _backupDirectories = backupDirectories;
                bool requiredEditionInstalled = true;

                _operationLog = new Log();
                _subLog = new Log();
                _msiSubLogs = new List<Log>();

                #region *** Downloading if not uninstall
                if (!unInstall)
                {
                    _updateText = App.Current.Resources["dwnLoadFlsStr"].ToString();
                    _totalCount = Directories.Sum(directory => directory.Extracts?.Count ?? 0);

                    if (FileDeposits != null)
                    {
                        _totalCount += FileDeposits.Sum(fileDeposit =>
                            fileDeposit.Files?.Count ?? 0
                        );
                    }

                    _updateText = string.Format(
                        App.Current.Resources["dwnLoadFlsStr"].ToString(),
                        1,
                        _totalCount
                    );
                    _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
                    _stateProgressText = App.Current.Resources["dwnLoadFlsStr"].ToString();
                    _subLog = new Log { LogText = "Downloading files", StartTime = DateTime.Now };

                    ///looping through directories to download files
                    foreach (var directory in Directories)
                    {
                        if (directory == null)
                            continue;
                        if (_abort || _errorDownloadFiles)
                        {
                            return;
                        }
                        _currentDirectory = directory;
                        directory.DownloadCompleted += Directory_DownloadCompleted;
                        directory.StateProgressed += Version_StateProgressed;
                        directory.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        if (installedSKUList != null && directory.InstallSKUs != null)
                        {
                            requiredEditionInstalled = directory.InstallSKUs.Any(item =>
                                installedSKUList.Contains(item)
                            );
                            if (!requiredEditionInstalled)
                                continue;
                        }
                        directory.DownloadFiles(
                            progresseventHandler,
                            downloadFolder,
                            installOptions
                        );
                    }

                    ///looping through file deposits to download files
                    if (FileDeposits != null)
                    {
                        foreach (var fileDeposit in FileDeposits)
                        {
                            if (fileDeposit == null)
                                continue;
                            if (_abort || _errorDownloadFiles)
                            {
                                return;
                            }
                            fileDeposit.StateProgressed += Version_StateProgressed;
                            fileDeposit.DownloadCompleted += Directory_DownloadCompleted;
                            fileDeposit.LogGenerated += (sender, e) =>
                                Version_SubLogGenerated(sender, e, _subLog);
                            fileDeposit.DownloadFiles(
                                progresseventHandler,
                                downloadFolder,
                                installOptions
                            );
                        }
                    }

                    AddSubLog(_subLog);
                    DownloadCompleted?.Invoke(this, EventArgs.Empty);
                }
                #endregion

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

                if (_backupDirectories?.Count > 0)
                {
                    foreach (var directory in _backupDirectories)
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

                if (_backupDirectories?.Count > 0)
                {
                    foreach (var directory in _backupDirectories)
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

                #region *** Backing up files
                _totalCount = backupFiles == null ? 0 : backupFiles.Count;
                _currentState = 0;
                DirectoryOps.LogGenerated -= (sender, e) =>
                    Version_SubLogGenerated(sender, e, _subLog);

                if (backupFiles != null)
                {
                    #region *** removing residue files

                    _subLog = new Log
                    {
                        LogText = "Deleting backup files",
                        StartTime = DateTime.Now,
                    };

                    FileOps.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);

                    foreach (var file in backupFiles)
                    {
                        _currentState++;
                        _updateText = string.Format(
                            App.Current.Resources["dlFilsText"].ToString(),
                            _currentState,
                            _totalCount
                        );
                        _messageUpdatedChangedHandler?.Invoke(
                            new MessageArg { Message = _updateText }
                        );
                        Progress_HandlerUpdated(null, null);
                        if (!FileOps.DeleteBackupFiles(file))
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }

                    AddSubLog(_subLog);
                    #endregion

                    #region *** Backing up files
                    _currentState = 0;
                    FileOps.LogGenerated -= (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    _subLog = new Log { LogText = "Backing up files", StartTime = DateTime.Now };

                    FileOps.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    if (backupFiles?.Count > 0)
                    {
                        foreach (var file in backupFiles)
                        {
                            _currentState++;
                            _updateText = string.Format(
                                App.Current.Resources["bkFilsText"].ToString(),
                                _currentState,
                                _totalCount
                            );
                            _messageUpdatedChangedHandler?.Invoke(
                                new MessageArg { Message = _updateText }
                            );
                            Progress_HandlerUpdated(null, null);
                            if (!FileOps.BackUpFile(file))
                            {
                                _subLog.Result = false;
                                _operationLog.SubLogs.Add(_subLog);
                                throw new Exception();
                            }
                        }
                    }

                    AddSubLog(_subLog);
                    #endregion
                }
                #endregion

                #region *** removing files from GAC
                _totalCount = UngacDlls == null ? 0 : UngacDlls.Count;
                _currentState = 0;

                if (UngacDlls != null)
                {
                    _subLog = new Log
                    {
                        LogText = "Removing files from gac",
                        StartTime = DateTime.Now,
                    };

                    GacOps.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);

                    foreach (var gacDll in UngacDlls)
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

                #region *** removing dbfactoryentries
                if (RemoveDbFactories != null)
                {
                    DbfactoryProviderOps.LogGenerated += Version_SubLogGenerated;
                    var machineConfigFile =
                        @"C:\Windows\Microsoft.NET\Framework\v4.0.30319\Config\machine.config";
                    DbfactoryProviderOps.RemoveEntries(machineConfigFile, RemoveDbFactories);
                    machineConfigFile =
                        @"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Config\machine.config";
                    DbfactoryProviderOps.RemoveEntries(machineConfigFile, RemoveDbFactories);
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

                #region *** removing more registries
                RegistryOps.LogGenerated += Version_SubLogGenerated;

                ///removes a registry entry for a js intellisense
                if (UpdateJsIntellispell)
                {
                    RegistryOps.UpdateJsIntelliSense("", "", false);
                }

                ///removes the entry to mark the presense of the edition
                if (!RegistryOps.RemoveUninstallRegistry(ControlPanelEntry))
                    throw new Exception();

                #endregion

                #region ***uninstalling msi
                if (msiEdition != null)
                {
                    _subLog = new Log { LogText = "Uninstalling msi", StartTime = DateTime.Now };
                    if (msiEdition.MsiSKU == "S7")
                    {
                        try
                        {
                            var depositFolder = "";
                            var depositFile = "";
                            depositFolder = DirectoryOps.CreateDirectoryViaLoop(
                                new string[]
                                {
                                    depositFolder = DirectoryOps.DecodeBaseDirectory("pgmfls"),
                                    "ComponentOne",
                                    "ActiveX",
                                    "ActiveXUtilities",
                                }
                            );

                            if (Directory.Exists(depositFolder))
                            {
                                depositFile = Path.Combine(depositFolder, "c1regserver.exe");
                                File.WriteAllBytes(depositFile, Properties.Resources.c1regserver);
                                depositFile = Path.Combine(depositFolder, "c1regserver.exe.config");
                                File.WriteAllBytes(
                                    depositFile,
                                    Properties.Resources.c1regserver_exe
                                );
                            }

                            depositFolder = DirectoryOps.CreateDirectoryViaLoop(
                                new string[]
                                {
                                    depositFolder = DirectoryOps.DecodeBaseDirectory("pgmfls"),
                                    "ComponentOne",
                                    "ActiveX64",
                                    "ActiveXUtilities",
                                }
                            );

                            if (Directory.Exists(depositFolder))
                            {
                                depositFile = Path.Combine(depositFolder, "c1regserver64.exe");
                                File.WriteAllBytes(depositFile, Properties.Resources.c1regserver64);
                                depositFile = Path.Combine(
                                    depositFolder,
                                    "c1regserver64.exe.config"
                                );
                                File.WriteAllBytes(
                                    depositFile,
                                    Properties.Resources.c1regserver64_exe
                                );
                            }
                        }
                        catch { }
                    }
                    _totalCount = msiEdition.UninstallPGuids.Count;
                    _currentState = 1;
                    msiEdition.ProgressChanged += MsiEdition_ProgressChanged;
                    if (!msiEdition.UninstallMsi(out _errorMessage, out _msiSubLogs))
                    {
                        _subLog.Result = false;
                        _subLog.SubLogs.AddRange(_msiSubLogs);
                        _operationLog.SubLogs.Add(_subLog);
                        throw new Exception();
                    }
                    _subLog.SubLogs.AddRange(_msiSubLogs);
                    AddSubLog(_subLog);
                }
                #endregion

                ///ends the operation if uninstallation
                if (unInstall)
                {
                    #region *** deleting backup directories
                    _totalCount = backupDirectories == null ? 0 : backupDirectories.Count;
                    _currentState = 0;
                    _subLog = new Log
                    {
                        LogText = "Deleting backup directories",
                        StartTime = DateTime.Now,
                    };
                    if (_backupDirectories?.Count > 0)
                    {
                        foreach (var directory in _backupDirectories)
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
                        Type = 2,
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
                    return;
                }

                #region *** installing msi
                if (msiEdition != null)
                {
                    _subLog = new Log { LogText = "Installing msi", StartTime = DateTime.Now };
                    foreach (var msi in Directory.GetFiles(downloadFolder, "*.msi"))
                    {
                        var args = "ARPSYSTEMCOMPONENT=\"1\"";
                        if (installOptions == null)
                            args += " INSTALLSAMPLES=\"1\"";
                        else if (installOptions.Contains("0"))
                            args += " INSTALLSAMPLES=\"1\"";
                        if (
                            !msiEdition.InstallMsi(
                                msi,
                                msi + ".log",
                                args,
                                out _errorMessage,
                                out _msiSubLogs
                            )
                        )
                        {
                            _subLog.Result = false;
                            _subLog.SubLogs.AddRange(_msiSubLogs);
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                    _subLog.SubLogs.AddRange(_msiSubLogs);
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
                        if (installedSKUList != null && directory.InstallSKUs != null)
                        {
                            requiredEditionInstalled = directory.InstallSKUs.Any(item =>
                                installedSKUList.Contains(item)
                            );
                            if (!requiredEditionInstalled)
                                continue;
                        }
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
                        if (installedSKUList != null && directory.InstallSKUs != null)
                        {
                            requiredEditionInstalled = directory.InstallSKUs.Any(item =>
                                installedSKUList.Contains(item)
                            );
                            if (!requiredEditionInstalled)
                                continue;
                        }
                        if (
                            !directory.ExtractFiles(
                                progresseventHandler,
                                downloadFolder,
                                installOptions
                            )
                        )
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                    }
                }

                AddSubLog(_subLog);
                #endregion

                #region *** creating shortcuts
                if (ShortCuts?.Count > 0)
                {
                    _subLog = new Log { LogText = "Creating shortcuts", StartTime = DateTime.Now };
                    _currentState = 0;
                    _totalCount = ShortCuts.Count;
                    _stateProgressText = App.Current.Resources["CreatingShortCutText"].ToString();
                    Version_StateProgressed(null, null);
                    foreach (var shortCut in ShortCuts)
                    {
                        shortCut.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        Progress_HandlerUpdated(null, null);
                        if (!shortCut.InstallShortCut())
                        {
                            _subLog.Result = false;
                            _operationLog.SubLogs.Add(_subLog);
                            throw new Exception();
                        }
                        Version_StateProgressed(null, null);
                    }
                    AddSubLog(_subLog);
                }
                #endregion

                #region *** creating files
                if (FileDeposits?.Count > 0)
                {
                    _subLog = new Log { LogText = "Creating files", StartTime = DateTime.Now };
                    _currentState = 0;
                    _totalCount = FileDeposits.Sum(fileDeposit => fileDeposit.Files?.Count ?? 0);
                    _stateProgressText = App.Current.Resources["DepositingFileText"].ToString();
                    Version_StateProgressed(null, null);

                    foreach (var fileDeposit in FileDeposits)
                    {
                        Progress_HandlerUpdated(null, null);
                        fileDeposit.StateProgressed += Version_StateProgressed;
                        fileDeposit.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        fileDeposit.DepositFile(downloadFolder);
                    }

                    AddSubLog(_subLog);
                }
                #endregion

                #region *** making entries to GAC
                if (GacDlls?.Count > 0)
                {
                    _subLog = new Log { LogText = "Gacing assemblies", StartTime = DateTime.Now };
                    _currentState = 1;
                    _totalCount = GacDlls?.Count ?? 0;
                    _stateProgressText = App.Current.Resources["adgacText"].ToString();
                    Version_StateProgressed(null, null);

                    foreach (var gacDll in GacDlls)
                    {
                        Progress_HandlerUpdated(null, null);
                        gacDll.LogGenerated += (sender, e) =>
                            Version_SubLogGenerated(sender, e, _subLog);
                        gacDll.Gac();
                        Version_StateProgressed(null, null);
                    }

                    AddSubLog(_subLog);
                }
                #endregion

                #region *** making dbfactory entries
                if (DbFactoryEntries?.Count > 0)
                {
                    var machineConfigFile =
                        @"C:\Windows\Microsoft.NET\Framework\v4.0.30319\Config\machine.config";
                    DbfactoryProviderOps.AddEntries(machineConfigFile, DbFactoryEntries);
                    machineConfigFile =
                        @"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Config\machine.config";
                    DbfactoryProviderOps.AddEntries(machineConfigFile, DbFactoryEntries);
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
                                trial,
                                vS2022NotInstalled,
                                is64Bit,
                                installOptions,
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
                            ToolBoxVersion,
                            DirectoryOps.DecodeBaseDirectory("pgmfls")
                        )
                    )
                        throw new Exception();
                }
                #endregion

                if (ProductSKU == "S8")
                {
                    CommonOps.ModifyC1ReportsDataPath(downloadFolder);
                }

                ///writes a intellispell file for mvc
                if (UpdateJsIntellispell)
                {
                    try
                    {
                        var jsIntelliSenseDirectory = Path.Combine(
                            new[]
                            {
                                DirectoryOps.DecodeBaseDirectory("pgmfls"),
                                "MESCIUS",
                                "ComponentOne",
                            }
                        );
                        var jsIntelliSenseFile = Directory.GetFiles(
                            jsIntelliSenseDirectory,
                            "c1.intellisense.js",
                            SearchOption.AllDirectories
                        );
                        if (jsIntelliSenseFile?.Count() != 0)
                        {
                            RegistryOps.UpdateJsIntelliSense(jsIntelliSenseFile[0], "11.0");
                            RegistryOps.UpdateJsIntelliSense(jsIntelliSenseFile[0], "12.0");
                            RegistryOps.UpdateJsIntelliSense(jsIntelliSenseFile[0], "14.0");
                        }
                    }
                    catch { }
                }

                ///creates the registry entry to mark the edition as installed
                if (!string.IsNullOrEmpty(ControlPanelEntry))
                {
                    if (
                        !RegistryOps.CreateUninstallRegistry(
                            ControlPanelEntry,
                            Version,
                            IsTrial ? true : installOptions.Contains("0"),
                            FrameWorkVersions
                        )
                    )
                        throw new Exception();
                }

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
                if (_backupDirectories?.Count > 0)
                {
                    foreach (var directory in _backupDirectories)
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

                #region writes file to be recognized by gclm
                if (!string.IsNullOrEmpty(ProductGuidString))
                {
                    try
                    {
                        var prodSplits = ProductGuidString.Split(
                            new char[] { '+' },
                            StringSplitOptions.RemoveEmptyEntries
                        );
                        var baseDirectory = Path.Combine(
                            DirectoryOps.DecodeBaseDirectory("pgmdata"),
                            "GrapeCity"
                        );
                        if (!Directory.Exists(baseDirectory))
                            Directory.CreateDirectory(baseDirectory);
                        foreach (var prod in prodSplits)
                        {
                            try
                            {
                                var splits = prod.Split(
                                    new char[] { '=' },
                                    StringSplitOptions.RemoveEmptyEntries
                                );
                                if (splits.Length != 2)
                                    continue;
                                var folder = Path.Combine(baseDirectory, splits[0]);
                                if (!Directory.Exists(folder))
                                    Directory.CreateDirectory(folder);
                                var infoFile = new XDocument();
                                infoFile.Add(
                                    new XElement(
                                        "Product",
                                        new XAttribute("Name", splits[1]),
                                        new XAttribute("Version", Version)
                                    )
                                );
                                infoFile.Save(Path.Combine(folder, ".info"), SaveOptions.None);
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
                #endregion

                DirectoryOps.DeleteDirectory(downloadFolder);
                EndLog();
                OperationActivity = new Activity
                {
                    ID = Guid.NewGuid().ToString(),
                    Time = DateTime.UtcNow.Ticks,
                    Type = 1,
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
                    RevertInstallation(
                        backupDirectories,
                        backupFiles,
                        IsTrial,
                        installOptions.Contains("0"),
                        installationStatus
                    );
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
        /// populates the string to be put in registry
        /// to represent the installed frameworks
        /// </summary>
        /// <param name="installOptions"></param>
        /// <returns></returns>
        string PopulateInstalledFrameWorksForRegistry(List<string> installOptions)
        {
            if (installOptions == null)
                return FrameWorkVersions;
            var allEditionFrameWorks = App
                .Current.Resources["EditionFrameWorks"]
                .ToString()
                .Split(';')
                .Select(edFrameWork => edFrameWork.Split(','))
                .Where(splits => installOptions.Contains(splits[2]))
                .Select(splits => splits[0]);

            return string.Join(",", allEditionFrameWorks);
        }

        private void MsiEdition_ProgressChanged(object sender, EventArgs e)
        {
            var progressArg = (ProgressArg)e;
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = progressArg.Message });
            _progressChangedHandler?.Invoke(
                new DownloadFileArg { DownloadPercentage = progressArg.Progress }
            );
        }

        /// <summary>
        /// reverts the installation
        /// to an earlier stable state
        /// </summary>
        void RevertInstallation(
            List<BackUpDirectory> backupDirectories,
            List<BackupFile> backupFiles,
            bool trial,
            bool installSamples,
            EditionInstallationStatus installationStatus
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

            #region *** reverting backup files
            if (backupFiles != null)
            {
                _currentState = 0;
                _totalCount = backupFiles == null ? 0 : backupFiles.Count;

                _subLog = new Log { LogText = "Reverting backup files", StartTime = DateTime.Now };

                FileOps.LogGenerated += (sender, e) => Version_SubLogGenerated(sender, e, _subLog);

                foreach (var file in backupFiles)
                {
                    _currentState++;
                    _updateText = string.Format(
                        App.Current.Resources["revrtBkFlsTxt"].ToString(),
                        _currentState,
                        _totalCount
                    );
                    _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
                    Progress_HandlerUpdated(null, null);
                    FileOps.DeleteBackupFiles(file, true);
                    FileOps.BackUpFile(file, true);
                }

                AddSubLog(_subLog);
            }
            #endregion

            if (installationStatus.InstallationState == InstallationStates.NotInstalled)
                return;

            #region *** making entries to GAC
            if (GacDlls?.Count > 0)
            {
                _subLog = new Log { LogText = "Gacing assemblies", StartTime = DateTime.Now };
                _currentState = 1;
                _totalCount = GacDlls?.Count ?? 0;
                _stateProgressText = App.Current.Resources["adgacText"].ToString();
                Version_StateProgressed(null, null);

                foreach (var gacDll in GacDlls)
                {
                    Progress_HandlerUpdated(null, null);
                    gacDll.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    gacDll.Gac();
                    Version_StateProgressed(null, null);
                }

                AddSubLog(_subLog);
            }
            #endregion

            #region *** making dbfactory entries
            if (DbFactoryEntries?.Count > 0)
            {
                var machineConfigFile =
                    @"C:\Windows\Microsoft.NET\Framework\v4.0.30319\Config\machine.config";
                DbfactoryProviderOps.AddEntries(machineConfigFile, DbFactoryEntries);
                machineConfigFile =
                    @"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Config\machine.config";
                DbfactoryProviderOps.AddEntries(machineConfigFile, DbFactoryEntries);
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
                    registryEntry.Add(
                        trial,
                        vS2022NotInstalled,
                        is64Bit,
                        new List<string>(),
                        out _errorMessage
                    );
                }

                AddSubLog(_subLog);
            }
            #endregion

            #region *** making toolbox entries
            if (ToolBox != null)
            {
                ToolBox.LogGenerated += Version_SubLogGenerated;
                ToolBox.InstallToolBoxItems(
                    ToolBoxVersion,
                    DirectoryOps.DecodeBaseDirectory("pgmfls")
                );
            }
            #endregion

            RegistryOps.CreateUninstallRegistry(
                ControlPanelEntry,
                Version,
                installSamples,
                FrameWorkVersions
            );
        }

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

        private void Version_SubLogGenerated(object sender, EventArgs e)
        {
            try
            {
                _operationLog.SubLogs.Add(((LogEventArgs)e).OperationLog);
            }
            catch { }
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

        private void Version_StateProgressed(object sender, EventArgs e)
        {
            _currentState++;
            if (_currentState > _totalCount)
                return;
            _updateText = string.Format(_stateProgressText, _currentState, _totalCount);
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = _updateText });
        }

        private void Directory_DownloadCompleted(object sender, EventArgs e)
        {
            var downLoadDataArg = (DownloadedDataArg)e;
            _errorDownloadFiles = downLoadDataArg.DownloadError;
            if (_errorDownloadFiles)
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

        internal void Abort()
        {
            _abort = true;
            _currentDirectory.Abort();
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
    }
}
