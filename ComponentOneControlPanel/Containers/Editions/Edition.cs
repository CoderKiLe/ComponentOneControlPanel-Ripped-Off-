using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using C1.Tools.ComponentOneControlPanel.Containers.Editions;
using C1.Tools.ComponentOneControlPanel.Operations;
using Newtonsoft.Json;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class Edition : INotifyPropertyChanged
    {
        #region ***event decalaration
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler DownloadProgressChanged;
        public event EventHandler ProgressTextChanged;
        public event EventHandler DownloadCompleted;
        public event EventHandler OperationCompleted;
        #endregion

        #region *** vars
        string _controlPanelEntry;
        EditionInstallationStatus _editionInstallationStatus;
        bool _isChecked = false;
        bool _isRepairChecked = false;
        int _actionProgress = 0;
        bool _isUpdating = false;
        bool _isUpdateComplete = false;
        bool _isDownloading = false;
        bool _isOperationSuccess = false;
        bool _isAborted = false;
        string _actionText;
        EditionVersion _usableVersion;
        Log _operationLog;
        bool _successFullyInstalled = false;
        string _toolTipp;
        string _installedVersion = App.Current.Resources["livenIStr"].ToString();
        string _installableVersion;
        ObservableCollection<InstallOption> _installOptions;
        ObservableCollection<string> _installCondition = null;
        bool _isInstallable = true;
        EditionVersion _selectedVersion;
        #endregion

        #region *** properties
        public string Name { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public bool UpdateJsIntellispell { get; set; }
        public bool IsMsi { get; set; }
        public int InstallActions { get; set; }
        public string GettingStarted { get; set; }
        public string LearnMore { get; set; }

        /// <summary>
        /// sets whether or not the edtion is installable
        /// based on installcondition
        /// </summary>
        public bool IsInstallable
        {
            get { return _isInstallable; }
            set
            {
                if (value != _isInstallable)
                {
                    _isInstallable = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsInstallable))
                    );
                }
            }
        }
        public ObservableCollection<string> InstallCondition
        {
            get { return _installCondition; }
            set
            {
                if (value != _installCondition)
                {
                    _installCondition = value;
                    if (_installCondition?.Count() > 0)
                        CheckIfInstallable();
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstallCondition))
                    );
                }
            }
        }
        public List<string> CommonInstallationItems { get; set; }
        public bool InstallationStatusChanged { get; set; }

        /// <summary>
        /// installation options
        /// </summary>
        public ObservableCollection<InstallOption> InstallOptions
        {
            get { return _installOptions; }
            set
            {
                if (value != _installOptions)
                {
                    _installOptions = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstallOptions))
                    );
                }
            }
        }

        /// <summary>
        /// gets/ sets the installed version in the machine
        /// tracks from DisplayVersion in the json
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
        public List<RegistryEntry> RemovableRegistries { get; set; }
        public List<DbFactoryProvider> RemoveDBFactories { get; set; }
        public List<BackUpDirectory> BackedUpDirectories { get; set; }
        public List<BackupFile> BackedUpFiles { get; set; }
        public ObservableCollection<EditionVersion> Versions { get; set; }

        public List<GacDll> UnGacDlls { get; set; }
        public List<string> UninstallPGuids { get; set; }
        public ToolBox ToolBox { get; set; }
        public string Group { get; set; }
        public bool ShowInTrial { get; set; }
        public string InstallationType { get; set; }
        public string InstallableVersion
        {
            get { return _installableVersion; }
            set
            {
                if (value != _installableVersion)
                {
                    _installableVersion = value;
                    var installableVersion = Versions.First(f =>
                        f.DisplayVersion == _installableVersion
                    );
                    var installOption = new InstallOption
                    {
                        Display =
                            $"{App.Current.Resources["actionInstlTxt"].ToString()} {Name} {_installableVersion}",
                        IsExpanded = true,
                        IsSelected = true,
                        Level = 0,
                        InstallOptions = new ObservableCollection<InstallOption>(),
                    };
                    installOption = CommonOps.PopulateInstallOptions(
                        installOption,
                        installableVersion.FrameWorkVersions,
                        InstallationStatus,
                        installableVersion.DefaultCheckFrameWorks
                    );
                    InstallOptions = new ObservableCollection<InstallOption>();
                    InstallOptions.Add(installOption);
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstallableVersion))
                    );
                }
            }
        }
        public ICommand ButtonActionCommand { get; }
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
        public string ActionText
        {
            get { return _actionText; }
            set
            {
                if (value != _actionText)
                {
                    _actionText = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ActionText"));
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

        public string ToolTipp
        {
            get { return _toolTipp; }
            set
            {
                if (value != _toolTipp)
                {
                    _toolTipp = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToolTipp)));
                }
            }
        }
        public bool IsSuccessFullyInstalled
        {
            get { return _successFullyInstalled; }
            set
            {
                if (value != _successFullyInstalled)
                {
                    _successFullyInstalled = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsSuccessFullyInstalled))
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

        public EditionVersion SelectedVersion
        {
            get { return _selectedVersion; }
            set
            {
                if (value != _selectedVersion)
                {
                    _selectedVersion = value;
                    InstallableVersion = _selectedVersion.DisplayVersion;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedVersion"));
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
        public bool IsUpdating
        {
            get { return _isUpdating; }
            set
            {
                if (value != _isUpdating)
                {
                    _isUpdating = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsUpdating"));
                }
            }
        }
        public int ActionProgress
        {
            get { return _actionProgress; }
            set
            {
                if (value != _actionProgress)
                {
                    _actionProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ActionProgress"));
                }
            }
        }
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                if (value != _isChecked)
                {
                    _isChecked = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsChecked"));
                }
            }
        }
        public bool IsRepairChecked
        {
            get { return _isRepairChecked; }
            set
            {
                if (value != _isRepairChecked)
                {
                    _isRepairChecked = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsRepairChecked"));
                }
            }
        }
        public string LatestVersion { get; set; }
        public string ControlPanelEntry
        {
            get { return _controlPanelEntry; }
            set
            {
                if (value != _controlPanelEntry)
                {
                    _controlPanelEntry = value;
                    InstallationStatus = RegistryOps.GetInstalledVersion(
                        ControlPanelEntry,
                        LatestVersion
                    );
                    if (
                        InstallationStatus.InstallationState == InstallationStates.IsInstalled
                        || InstallationStatus.InstallationState
                            == InstallationStates.IsOlderVersionInstalled
                    )
                    {
                        try
                        {
                            InstalledVersion = Versions
                                ?.Where(v =>
                                    v.Version == InstallationStatus.InstalledVersion.ToString()
                                )
                                ?.FirstOrDefault()
                                .DisplayVersion;
                        }
                        catch { }
                    }
                    IsChecked =
                        (InstallationStatus.InstallationState == InstallationStates.IsInstalled)
                        || InstallationStatus.InstallationState
                            == InstallationStates.IsOlderVersionInstalled;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs("ControlPanelEntry")
                    );
                }
            }
        }
        public EditionInstallationStatus InstallationStatus
        {
            get { return _editionInstallationStatus; }
            set
            {
                if (value != _editionInstallationStatus)
                {
                    _editionInstallationStatus = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs("InstallationStatus")
                    );
                }
            }
        }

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

        #region ***ctor
        public Edition()
        {
            ButtonActionCommand = new RelayCommand(OnButtonClicked);
        }
        #endregion

        #region ***methods

        /// <summary>
        /// checks if an edition is installable
        /// based in install conditions
        /// </summary>
        void CheckIfInstallable()
        {
            foreach (var installCondition in InstallCondition)
            {
                var condition = installCondition.ToString();
                switch (condition)
                {
                    case "ISEnterpriseInstalled":
                    {
                        try
                        {
                            if (
                                !File.Exists(
                                    "C:\\ProgramData\\GrapeCity\\331cf6cd-b73c-429f-ba79-fa2f85eebd68\\.data"
                                )
                            )
                            {
                                IsInstallable = false;
                                ToolTipp = App.Current.Resources["activeSUKeyNeeded"].ToString();
                                return;
                            }
                        }
                        catch { }

                        try
                        {
                            if (
                                !File.Exists(
                                    "C:\\ProgramData\\GrapeCity\\331cf6cd-b73c-429f-ba79-fa2f85eebd68\\.key"
                                )
                            )
                            {
                                IsInstallable = false;
                                ToolTipp = App.Current.Resources["activeSUKeyNeeded"].ToString();
                                return;
                            }
                        }
                        catch { }

                        try
                        {
                            if (
                                !File.Exists(
                                    "C:\\ProgramData\\GrapeCity\\331cf6cd-b73c-429f-ba79-fa2f85eebd68\\.license"
                                )
                            )
                            {
                                IsInstallable = false;
                                ToolTipp = App.Current.Resources["activeSUKeyNeeded"].ToString();
                                return;
                            }
                        }
                        catch { }

                        break;
                    }
                }
            }
        }

        /// <summary>
        /// gets the product guid string
        /// for a particular edition
        /// </summary>
        /// <returns></returns>
        string GetProductGuidString()
        {
            try
            {
                var licenseGuids = App.Current.Resources["licenseGuids"]?.ToString();
                if (string.IsNullOrEmpty(licenseGuids))
                    return string.Empty;

                var guidPair = licenseGuids
                    .Split(',')
                    .Select(g => g.Split(':'))
                    .FirstOrDefault(g => g.Length == 2 && g[0] == SKU);

                return guidPair?[1] ?? string.Empty;
            }
            catch { }

            return string.Empty;
        }

        private void OnButtonClicked(object parameter)
        {
            _usableVersion.Abort();
            IsRepairChecked = false;
            IsChecked =
                (InstallationStatus.InstallationState == InstallationStates.IsInstalled)
                || InstallationStatus.InstallationState
                    == InstallationStates.IsOlderVersionInstalled;
        }

        /// <summary>
        /// performing the actual installation, uninstallation task
        /// </summary>
        internal void PerformAction(bool isTrial, List<string> installedSKUList = null)
        {
            IsSuccessFullyInstalled = false;
            _usableVersion = string.IsNullOrEmpty(InstallableVersion)
                ? Versions.FirstOrDefault()
                : Versions.FirstOrDefault(v => v.DisplayVersion == InstallableVersion);
            _usableVersion.UngacDlls = UnGacDlls;
            _usableVersion.RemoveDbFactories = RemoveDBFactories;
            _usableVersion.RemoveRegistryEntries = RemovableRegistries;
            _usableVersion.UpdateJsIntellispell = UpdateJsIntellispell;
            _usableVersion.ControlPanelEntry = ControlPanelEntry;
            _usableVersion.ToolBox = ToolBox;
            _usableVersion.IsTrial = ShowInTrial;
            _usableVersion.ProductSKU = SKU;
            _usableVersion.ProductGuidString = GetProductGuidString();
            _usableVersion.OperationCompleted -= UsableVersion_OperationCompleted;
            _usableVersion.DownloadCompleted -= _usableVersion_DownloadCompleted;
            _usableVersion.OperationCompleted += UsableVersion_OperationCompleted;
            _usableVersion.DownloadCompleted += _usableVersion_DownloadCompleted;
            if (IsChecked)
            {
                IsDownloading = true;
            }
            IsAborted = false;
            IsUpdateComplete = false;
            IsUpdating = true;
            MsiEdition msiEdition = null;
            if (IsMsi)
            {
                msiEdition = new MsiEdition
                {
                    InstallActions = InstallActions,
                    UninstallPGuids = UninstallPGuids,
                    MsiSKU = SKU,
                };
            }
            var installableOptions = InstallOptions
                ?.First()
                .InstallOptions.Where(op => op.IsChecked == true)
                ?.Select(s => s.Tag)
                ?.ToList();
            _usableVersion.InstallAndUninstall(
                OnDownloadProgressChanged,
                OnProgressTextChanged,
                GetDownloadFolder(),
                BackedUpDirectories,
                BackedUpFiles,
                !IsChecked,
                msiEdition,
                installedSKUList,
                installableOptions,
                InstallationStatus,
                isTrial
            );
        }

        /// <summary>
        /// repopulates the installed version
        /// used when navigated from the trial window
        /// </summary>
        internal void RePopulateInstalledVersion()
        {
            if (
                InstallationStatus?.InstallationState == InstallationStates.IsInstalled
                || InstallationStatus?.InstallationState
                    == InstallationStates.IsOlderVersionInstalled
            )
            {
                try
                {
                    InstalledVersion = Versions
                        ?.Where(v => v.Version == InstallationStatus.InstalledVersion.ToString())
                        ?.FirstOrDefault()
                        .DisplayVersion;
                }
                catch { }
            }
        }

        private void _usableVersion_DownloadCompleted(object sender, EventArgs e)
        {
            IsDownloading = false;
        }

        /// <summary>
        /// fired when the install/uninstall action completes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UsableVersion_OperationCompleted(object sender, EventArgs e)
        {
            var arg = (OperationArg)e;
            IsDownloading = false;
            IsUpdateComplete = true;
            IsOperationSuccess = arg.Success;
            IsAborted = arg.Aborted;
            ActionText = string.Empty;
            OperationLog = arg.OperationLog;
            IsRepairChecked = false;
            if (IsOperationSuccess && !IsAborted)
            {
                InstallationStatus = RegistryOps.GetInstalledVersion(
                    ControlPanelEntry,
                    LatestVersion
                );
                IsChecked = (
                    InstallationStatus.InstallationState == InstallationStates.IsInstalled
                    || InstallationStatus.InstallationState
                        == InstallationStates.IsOlderVersionInstalled
                );
                IsSuccessFullyInstalled = (
                    InstallationStatus.InstallationState == InstallationStates.IsInstalled
                    || InstallationStatus.InstallationState
                        == InstallationStates.IsOlderVersionInstalled
                );
                InstallationStatusChanged = true;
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
                arg.OperationActivity.ProductSKU = SKU;
            }

            InstallationStatus = RegistryOps.GetInstalledVersion(ControlPanelEntry, LatestVersion);
            if (
                InstallationStatus.InstallationState == InstallationStates.IsInstalled
                || InstallationStatus.InstallationState
                    == InstallationStates.IsOlderVersionInstalled
            )
            {
                try
                {
                    InstalledVersion = Versions
                        ?.Where(v => v.Version == InstallationStatus.InstalledVersion.ToString())
                        ?.FirstOrDefault()
                        .DisplayVersion;
                }
                catch { }
            }
            IsChecked =
                (InstallationStatus.InstallationState == InstallationStates.IsInstalled)
                || InstallationStatus.InstallationState
                    == InstallationStates.IsOlderVersionInstalled;

            OperationCompleted?.Invoke(this, arg);
        }

        /// <summary>
        /// gets the temporary directory to
        /// download installable files to
        /// </summary>
        /// <returns></returns>
        string GetDownloadFolder()
        {
            var downloadFolder = RegistryOps.GetDownLoadFolderFromRegistry();
            downloadFolder = Path.Combine(downloadFolder, Guid.NewGuid().ToString());
            Directory.CreateDirectory(downloadFolder);
            return downloadFolder;
        }

        /// <summary>
        /// updates the progressbar with the
        /// downloaded progress
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnDownloadProgressChanged(DownloadFileArg e)
        {
            if (e.DownloadPercentage > 100)
            {
                ActionProgress = 100;
                return;
            }
            if (e.DownloadPercentage == ActionProgress)
                return;
            ActionProgress = e.DownloadPercentage;
            ToolTipp = e.FileName;
        }

        /// <summary>
        /// updates the text associated with the progess
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnProgressTextChanged(MessageArg e)
        {
            ActionText = e.Message;
        }
        #endregion
    }
}
