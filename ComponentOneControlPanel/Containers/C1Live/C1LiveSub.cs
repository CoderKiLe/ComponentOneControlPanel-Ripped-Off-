using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using Newtonsoft.Json;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for an object
    /// in the build repository section
    /// </summary>
    public class C1LiveSub : INotifyPropertyChanged
    {
        #region ***vars
        string _controlPanelEntry;
        string _installationDirectory;
        bool _isInstalled;
        List<string> _lookupFiles = new List<string>();
        List<string> _installedLicenses = new List<string>();
        string _installedVersion = App.Current.Resources["livenIStr"].ToString();
        string _availableUpdate;
        string _availableLicenseUpdate;
        bool _includePreRelease;
        bool _isExpanded;
        bool _isDownloading;
        bool _isUpdateComplete;
        bool _isOperationSuccess;
        bool _isAborted;
        Log _operationLog = new Log();
        C1LiveVersion _updateVersion = new C1LiveVersion();
        ObservableCollection<C1LiveVersion> _updateableVersions =
            new ObservableCollection<C1LiveVersion>();
        private Action<MessageArg> _messageUpdatedChangedHandler;

        public event EventHandler OperationCompleted;
        public event EventHandler DownloadCompleted;
        #endregion

        #region ***properties

        public bool IsAborted
        {
            get { return _isAborted; }
            set
            {
                if (value != _isAborted)
                {
                    _isAborted = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsAborted"));
                }
            }
        }
        public bool IsOperationSuccess
        {
            get { return _isOperationSuccess; }
            set
            {
                if (value != _isOperationSuccess)
                {
                    _isOperationSuccess = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs("IsOperationSuccess")
                    );
                }
            }
        }
        public bool IsUpdateComplete
        {
            get { return _isUpdateComplete; }
            set
            {
                if (value != _isUpdateComplete)
                {
                    _isUpdateComplete = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsUpdateComplete"));
                }
            }
        }
        public bool IsDownloading
        {
            get { return _isDownloading; }
            set
            {
                if (value != _isDownloading)
                {
                    _isDownloading = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsDownloading"));
                }
            }
        }
        public string Name { get; set; }
        public string Order { get; set; }
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (value != _isExpanded)
                {
                    _isExpanded = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
                }
            }
        }

        /// <summary>
        /// used for display in all builds
        /// </summary>
        public ObservableCollection<C1LiveVersion> UpdateableVersions
        {
            get { return _updateableVersions; }
            set
            {
                if (value != _updateableVersions)
                {
                    _updateableVersions = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(UpdateableVersions))
                    );
                }
            }
        }
        public string AvailableLicenseUpdate
        {
            get { return _availableLicenseUpdate; }
            set
            {
                if (value != _availableLicenseUpdate)
                {
                    _availableLicenseUpdate = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AvailableLicenseUpdate))
                    );
                }
            }
        }
        public string AvailableUpdate
        {
            get { return _availableUpdate; }
            set
            {
                if (value != _availableUpdate)
                {
                    _availableUpdate = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AvailableUpdate))
                    );
                }
            }
        }
        public string ControlPanelEntry
        {
            get { return _controlPanelEntry; }
            set
            {
                if (value != _controlPanelEntry)
                {
                    _controlPanelEntry = value;
                    _installationDirectory = RegistryOps.GetProgramDirectoryForEdition(
                        _controlPanelEntry
                    );
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ControlPanelEntry))
                    );
                }
            }
        }

        /// <summary>
        /// sets whether prerelease should be included or not
        /// </summary>
        public bool IncludePreRelease
        {
            get { return _includePreRelease; }
            set
            {
                if (value != _includePreRelease)
                {
                    _includePreRelease = value;
                    var tempInstalledLicenses = InstalledLicenses;
                    InstalledLicenses = new List<string>();
                    if (value)
                    {
                        AvailableUpdate = Versions?.FirstOrDefault().Version;
                    }
                    else
                    {
                        AvailableUpdate = Versions
                            ?.Where(v => v.Prerelease == "0")
                            ?.FirstOrDefault()
                            .Version;
                    }
                    UpdateUpdateAbleVerions();
                    InstalledLicenses = tempInstalledLicenses;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IncludePreRelease))
                    );
                }
            }
        }

        /// <summary>
        /// installed version
        /// fetched from the version of the dll
        /// </summary>
        public string InstalledVersion
        {
            get { return _installedVersion; }
            set
            {
                if (value != _installedVersion)
                {
                    _installedVersion = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstalledVersion))
                    );
                }
            }
        }
        public string ID { get; set; }
        public List<string> LookUpDirectoryMains { get; set; }
        public List<string> LookUpDirectorySubs { get; set; }
        public bool IsInstalled
        {
            get { return _isInstalled; }
            set
            {
                _isInstalled = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsInstalled)));
            }
        }
        public List<string> LookUpFiles
        {
            get { return _lookupFiles; }
            set
            {
                _lookupFiles = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LookUpFiles)));
            }
        }
        public List<BackUpDirectory> BackedUpDirectories { get; set; }
        public List<GacDll> UnGacDlls { get; set; }
        public List<RegistryEntry> RemovableRegistries { get; set; }
        public List<string> LicenseIDs { get; set; }
        public List<string> BackUpFiles { get; set; }
        public string ParentID { get; set; }
        public List<C1LiveVersion> Versions { get; set; }
        public List<string> InstalledLicenses
        {
            get { return _installedLicenses; }
            set
            {
                if (value != _installedLicenses)
                {
                    _installedLicenses = value;
                    if (LicenseIDs?.Count > 0)
                    {
                        foreach (var lID in LicenseIDs)
                        {
                            var fndLIds = _installedLicenses.Where(l => l.StartsWith(lID));
                            if (fndLIds.Count() > 0)
                            {
                                var instdLcnse = fndLIds.First();
                                GetYearQuarterFromSerial(instdLcnse, out int year, out int quarter);
                                var expiry = Convert.ToInt64(
                                    string.Format("20{0}{1}", year + 1, quarter)
                                );
                                if (IncludePreRelease)
                                {
                                    try
                                    {
                                        AvailableLicenseUpdate = Versions
                                            ?.Where(v =>
                                                int.Parse(v.Version.Split(new char[] { '.' })[0])
                                                <= expiry
                                            )
                                            .FirstOrDefault()
                                            .Version;
                                        ;
                                    }
                                    catch { }
                                }
                                else
                                {
                                    try
                                    {
                                        AvailableLicenseUpdate = Versions
                                            ?.Where(v =>
                                                v.Prerelease == "0"
                                                && int.Parse(v.Version.Split(new char[] { '.' })[0])
                                                    <= expiry
                                            )
                                            ?.FirstOrDefault()
                                            .Version;
                                    }
                                    catch { }
                                }
                            }
                        }
                    }
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstalledLicenses))
                    );
                }
            }
        }
        public ObservableCollection<C1LiveSub> Subs { get; set; }

        /// <summary>
        /// log of the operation
        /// </summary>
        public Log OperationLog
        {
            get { return _operationLog; }
            set
            {
                if (value != _operationLog)
                {
                    _operationLog = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(OperationLog))
                    );
                }
            }
        }
        #endregion

        /// <summary>
        /// checks if the relevant dll is installed
        /// and sets the property accordingly
        /// </summary>
        public void UpdateInstallDetails()
        {
            if (Versions != null)
            {
                AvailableUpdate = Versions
                    .Where(v => v.Prerelease == "0")
                    ?.FirstOrDefault()
                    .Version;
                UpdateUpdateAbleVerions();
            }
            if (string.IsNullOrEmpty(_installationDirectory))
            {
                _installationDirectory = string.IsNullOrEmpty(
                    RegistryOps.GetProgramFilesFromRegistry()
                )
                    ? DirectoryOps.DecodeBaseDirectory("pgmfls")
                    : RegistryOps.GetProgramFilesFromRegistry();
            }
            try
            {
                foreach (var md in LookUpDirectoryMains)
                {
                    foreach (var sd in LookUpDirectorySubs)
                    {
                        var fileDirectory = string.Format(md, _installationDirectory, sd);
                        if (!Directory.Exists(fileDirectory))
                            continue;
                        foreach (var lf in _lookupFiles)
                        {
                            string lookUpFile;
                            if (!lf.StartsWith("*"))
                            {
                                lookUpFile = Path.Combine(fileDirectory, lf);
                                if (File.Exists(lookUpFile))
                                {
                                    SetInstallationStatus(lookUpFile);
                                    return;
                                }
                            }
                            else
                            {
                                foreach (var sbDir in Directory.GetDirectories(fileDirectory))
                                {
                                    lookUpFile = Path.Combine(sbDir, lf.Substring(1));
                                    if (File.Exists(lookUpFile))
                                    {
                                        SetInstallationStatus(lookUpFile);
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// sets the installation status
        /// </summary>
        /// <param name="filePath"></param>
        void SetInstallationStatus(string filePath)
        {
            IsInstalled = true;
            var version = new Version(FileVersionInfo.GetVersionInfo(filePath).FileVersion);
            InstalledVersion = $"{version.Build}.{version.Revision}";
        }

        void GetYearQuarterFromSerial(string serial, out int year, out int quarter)
        {
            year = quarter = 0;
            try
            {
                var split1 = serial.Split(new char[] { '-' })[0];
                year = int.Parse(split1.Substring(3, 2));
                quarter = int.Parse(split1.Substring(2, 1));
            }
            catch { }
        }

        void UpdateUpdateAbleVerions()
        {
            if (Versions == null)
                return;
            var filteredVersions = IncludePreRelease
                ? Versions
                : Versions.Where(v => v.Prerelease == "0");
            if (filteredVersions != null)
                UpdateableVersions = new ObservableCollection<C1LiveVersion>(filteredVersions);
        }

        public void Update(
            Action<DownloadFileArg> progresseventHandler,
            Action<MessageArg> progressTextChangedEventHandler,
            string downloadFolder,
            string updateVersion
        )
        {
            _messageUpdatedChangedHandler = progressTextChangedEventHandler;
            Task.Factory.StartNew(() =>
            {
                _updateVersion = UpdateableVersions.First(v => v.Version == updateVersion);
                _updateVersion.IsAborted = false;
                _updateVersion.OperationCompleted += UpdateableVersion_OperationCompleted;
                _updateVersion.DownloadCompleted += UpdateableVersion_DownloadCompleted;
                _updateVersion.Update(
                    progresseventHandler,
                    progressTextChangedEventHandler,
                    downloadFolder,
                    BackedUpDirectories,
                    UnGacDlls,
                    RemovableRegistries,
                    _installationDirectory
                );
            });
        }

        public void Abort()
        {
            _updateVersion.IsAborted = true;
        }

        private void UpdateableVersion_DownloadCompleted(object sender, EventArgs e)
        {
            DownloadCompleted?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateableVersion_OperationCompleted(object sender, EventArgs e)
        {
            var arg = (OperationArg)e;
            IsDownloading = false;
            IsUpdateComplete = true;
            IsOperationSuccess = arg.Success;
            IsAborted = arg.Aborted;
            _messageUpdatedChangedHandler?.Invoke(new MessageArg { Message = string.Empty });
            OperationLog = arg.OperationLog;
            if (IsOperationSuccess && !IsAborted)
            {
                UpdateInstallDetails();
            }

            ///writes the complete log to the temp folder
            try
            {
                var savedPath = Path.Combine(
                    new string[] { RegistryOps.GetDownLoadFolderFromRegistry(), Name + ".log" }
                );
                File.WriteAllText(
                    savedPath,
                    JsonConvert.SerializeObject(arg.OperationLog, Formatting.Indented),
                    Encoding.UTF8
                );
                OperationLog.SavedPath = savedPath;
            }
            catch { }
            if (arg.OperationActivity != null)
            {
                arg.OperationActivity.Edition = Name;
            }

            OperationCompleted?.Invoke(this, arg);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
