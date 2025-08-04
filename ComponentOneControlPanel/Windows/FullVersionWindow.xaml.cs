using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Containers.Editions;
using C1.Tools.ComponentOneControlPanel.Controls;
using C1.Tools.ComponentOneControlPanel.Operations;
using C1.Tools.ComponentOneControlPanel.UserControls;
using C1.WPF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Log = C1.Tools.ComponentOneControlPanel.Containers.Log;

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for FullVersionWindow.xaml
    /// </summary>
    public partial class FullVersionWindow : Window, INotifyPropertyChanged
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        const int SW_RESTORE = 9;

        #region ***vars
        bool _isCloseButtonEnabled = true;
        bool _isSettingsButtonEnabled = true;
        bool _gettingData = true;
        string _controlPanelDataHash;
        string _c1liveDataHash;
        public event PropertyChangedEventHandler PropertyChanged;
        string _toSaveJsonData;
        bool _controlPanelDataDownloaded = true;
        bool _updateJsonDataDownloaded = true;
        ObservableCollection<Edition> _editionList = new ObservableCollection<Edition>();
        Edition _commonedition = new Edition();
        List<FallBackFolder> _fallbackFolders = new List<FallBackFolder>();
        bool _isEditionChecked = false;
        ControlPanelData _controlPanelData;
        string _downloadDataProgressString;
        WebOps _webOps = new WebOps();
        string _latestNews;
        ObservableCollection<FeatureItem> _featureItems;
        ObservableCollection<GroupedEdition> _groupedEditions =
            new ObservableCollection<GroupedEdition>();
        string _selectedView;
        ObservableCollection<string> _commonInstallationItemList =
            new ObservableCollection<string>();
        bool _installUninstallProgress = false;
        bool _showError = false;
        string _errorMessage;
        bool _viewLog = false;
        ObservableCollection<Log> _operationLogs;
        ObservableCollection<YearGroupedActivity> _activities =
            new ObservableCollection<YearGroupedActivity>();
        bool _installCommon = false;
        bool _showUpdateVS = false;
        bool _performExtraAction = false;
        bool _firstTimeViewed = true;
        ObservableCollection<C1App> _c1Apps = new ObservableCollection<C1App>();
        ObservableCollection<C1LiveSub> _c1Lives = new ObservableCollection<C1LiveSub>();
        List<string> _installedLicenses;
        bool _updateC1Live;
        bool _c1LiveUpdating;
        C1LiveSub _updateAbleC1Live;
        bool _c1LiveHidden = false;
        bool _isAppUpdating = false;
        string _appUpdateHeader;
        string _appUpdateProgressString;
        int _appUpdatePercent;
        bool _appAborted;
        bool _appUpdateErrored;
        C1App _updateAbleApp;
        bool _appDownloadCompleted;
        bool _displayEula;
        bool _displaySettings;
        bool _acceptSettingsChanged;
        string _customerName;
        string _customerCompanyName;
        bool _displayUser;
        bool _settingsOpenedFromInstallation;
        int _updateVersionCount;
        int _updateCompletedCount;

        bool _showNewVersionAvailableBtn = false;
        bool _showAlertDialog = false;
        string _alertDialogMessage;
        string _alertDialogTitle;
        string _positiveButtonText;
        string _versionTxt;
        string _curDecodedTxt = string.Empty;
        bool _showNewContentAvailableMsg = false;
        bool _showUpdateCheckingProgressbar = false;
        #endregion

        #region ***properties
        public bool ShowUpdateCheckingProgressbar
        {
            get { return _showUpdateCheckingProgressbar; }
            set
            {
                if (value != _showUpdateCheckingProgressbar)
                {
                    _showUpdateCheckingProgressbar = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowUpdateCheckingProgressbar))
                    );
                }
            }
        }

        public bool ShowNewContentAvailableMsg
        {
            get { return _showNewContentAvailableMsg; }
            set
            {
                _showNewContentAvailableMsg = value;
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(ShowNewContentAvailableMsg))
                );
            }
        }

        public string VersionTxt { get; set; }

        public string AlertDialogMessage
        {
            get { return _alertDialogMessage; }
            set
            {
                if (_alertDialogMessage != value)
                {
                    _alertDialogMessage = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AlertDialogMessage))
                    );
                }
            }
        }

        public string AlertDialogTitle
        {
            get { return _alertDialogTitle; }
            set
            {
                if (_alertDialogTitle != value)
                {
                    _alertDialogTitle = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AlertDialogTitle))
                    );
                }
            }
        }

        public string PositiveButtonText
        {
            get { return _positiveButtonText; }
            set
            {
                if (_positiveButtonText != value)
                {
                    _positiveButtonText = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(PositiveButtonText))
                    );
                }
            }
        }

        /// <summary>
        /// Show or hide alert dialog box for update
        /// </summary>
        public bool ShowAlertDialog
        {
            get { return _showAlertDialog; }
            set
            {
                if (value != _showAlertDialog)
                {
                    _showAlertDialog = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowAlertDialog))
                    );
                }
            }
        }

        /// <summary>
        /// display new download available text button
        /// </summary>
        public bool ShowNewVersionAvailableBtn
        {
            get { return _showNewVersionAvailableBtn; }
            set
            {
                if (value != _showNewVersionAvailableBtn)
                {
                    _showNewVersionAvailableBtn = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowNewVersionAvailableBtn))
                    );
                }
            }
        }

        /// <summary>
        /// displays the logged in user
        /// </summary>
        public bool DisplayUser
        {
            get { return _displayUser; }
            set
            {
                if (value != _displayUser)
                {
                    _displayUser = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DisplayUser))
                    );
                }
            }
        }

        /// <summary>
        /// name of the customer company
        /// </summary>
        public string CustomerCompanyName
        {
            get { return _customerCompanyName; }
            set
            {
                if (value != _customerCompanyName)
                {
                    _customerCompanyName = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(CustomerCompanyName))
                    );
                }
            }
        }

        /// <summary>
        /// name of the logged in customer
        /// </summary>
        public string CustomerName
        {
            get { return _customerName; }
            set
            {
                if (value != _customerName)
                {
                    _customerName = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(CustomerName))
                    );
                }
            }
        }

        /// <summary>
        /// temporary property to update
        /// the visibility of the settings button
        /// after user has accepted the settings.
        /// </summary>
        public bool AcceptSettingsChanged
        {
            get { return _acceptSettingsChanged; }
            set
            {
                if (value != _acceptSettingsChanged)
                {
                    _acceptSettingsChanged = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AcceptSettingsChanged))
                    );
                }
            }
        }

        /// <summary>
        /// sets when the eula is accepted
        /// and settings are to be displayed
        /// </summary>
        public bool DisplaySettings
        {
            get { return _displaySettings; }
            set
            {
                if (value != _displaySettings)
                {
                    _displaySettings = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DisplaySettings))
                    );
                }
            }
        }

        /// <summary>
        /// sets whether or not to display the EULA
        /// </summary>
        public bool DisplayEula
        {
            get { return _displayEula; }
            set
            {
                if (value != _displayEula)
                {
                    _displayEula = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DisplayEula))
                    );
                }
            }
        }

        /// <summary>
        /// sets when the app has been downloaded
        /// used to set display of the cancel button
        /// </summary>
        public bool AppDownloadCompleted
        {
            get { return _appDownloadCompleted; }
            set
            {
                if (_appDownloadCompleted != value)
                {
                    _appDownloadCompleted = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AppDownloadCompleted))
                    );
                }
            }
        }

        /// <summary>
        /// sets if an app has been updated
        /// </summary>
        public bool AppUpdateErrored
        {
            get { return _appUpdateErrored; }
            set
            {
                if (_appUpdateErrored != value)
                {
                    _appUpdateErrored = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AppUpdateErrored))
                    );
                }
            }
        }

        /// <summary>
        /// sets whether the app installation is aborted
        /// </summary>
        public bool AppAborted
        {
            get { return _appAborted; }
            set
            {
                if (value != _appAborted)
                {
                    _appAborted = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AppAborted)));
                }
            }
        }

        /// <summary>
        /// percentage of app update
        /// </summary>
        public int AppUpdatePercent
        {
            get { return _appUpdatePercent; }
            set
            {
                if (value != _appUpdatePercent)
                {
                    _appUpdatePercent = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AppUpdatePercent))
                    );
                }
            }
        }

        /// <summary>
        /// progress string to be displayed
        /// while updating an app
        /// </summary>
        public string AppUpdateProgressString
        {
            get { return _appUpdateProgressString; }
            set
            {
                if (value != _appUpdateProgressString)
                {
                    _appUpdateProgressString = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AppUpdateProgressString))
                    );
                }
            }
        }

        /// <summary>
        /// header to be displayed
        /// while updating an app
        /// </summary>
        public string AppUpdateHeader
        {
            get { return _appUpdateHeader; }
            set
            {
                if (value != _appUpdateHeader)
                {
                    _appUpdateHeader = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(AppUpdateHeader))
                    );
                }
            }
        }

        /// <summary>
        /// sets status that an app is
        /// being installed
        /// </summary>
        public bool IsAppUpdating
        {
            get { return _isAppUpdating; }
            set
            {
                if (value != _isAppUpdating)
                {
                    _isAppUpdating = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsAppUpdating))
                    );
                }
            }
        }

        /// <summary>
        /// display the section where
        /// a c1Live object is getting updated
        /// </summary>
        public bool C1LiveUpdating
        {
            get { return _c1LiveUpdating; }
            set
            {
                if (value != _c1LiveUpdating)
                {
                    _c1LiveUpdating = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(C1LiveUpdating))
                    );
                }
            }
        }

        /// <summary>
        /// The Update object
        /// that will be updated
        /// via the Update section
        /// </summary>
        public C1LiveSub UpdateAbleC1Live
        {
            get { return _updateAbleC1Live; }
            set
            {
                if (value != _updateAbleC1Live)
                {
                    _updateAbleC1Live = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(UpdateAbleC1Live))
                    );
                }
            }
        }

        /// <summary>
        /// property to determine
        /// whether to show/hide
        /// the updatation from the Build repository section
        /// </summary>
        public bool UpdateC1Live
        {
            get { return _updateC1Live; }
            set
            {
                if (value != _updateC1Live)
                {
                    _updateC1Live = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(UpdateC1Live))
                    );
                }
            }
        }

        /// <summary>
        /// c1 lives
        /// </summary>
        public ObservableCollection<C1LiveSub> C1Lives
        {
            get { return _c1Lives; }
            set
            {
                if (value != _c1Lives)
                {
                    _c1Lives = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(C1Lives)));
                }
            }
        }

        /// <summary>
        /// c1 apps
        /// </summary>
        public ObservableCollection<C1App> C1Apps
        {
            get { return _c1Apps; }
            set
            {
                if (value != _c1Apps)
                {
                    _c1Apps = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(C1Apps)));
                }
            }
        }

        /// <summary>
        /// collection of acivities
        /// performed by C1ControlPanel
        /// </summary>
        public ObservableCollection<YearGroupedActivity> Activities
        {
            get { return _activities; }
            set
            {
                if (value != _activities)
                {
                    _activities = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Activities)));
                }
            }
        }

        /// <summary>
        /// show spinner to display VS is updating
        /// </summary>
        public bool ShowUpdateVS
        {
            get { return _showUpdateVS; }
            set
            {
                if (value != _showUpdateVS)
                {
                    _showUpdateVS = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowUpdateVS))
                    );
                }
            }
        }

        /// <summary>
        /// gets sets when the log is to be viewed
        /// </summary>
        public bool ViewLog
        {
            get { return _viewLog; }
            set
            {
                if (value != _viewLog)
                {
                    _viewLog = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ViewLog)));
                }
            }
        }

        /// <summary>
        /// operation logs
        /// </summary>
        public ObservableCollection<Log> OperationLogs
        {
            get { return _operationLogs; }
            set
            {
                if (value != _operationLogs)
                {
                    _operationLogs = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(OperationLogs))
                    );
                }
            }
        }

        //displays the error message
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                if (value != _errorMessage)
                {
                    _errorMessage = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ErrorMessage))
                    );
                }
            }
        }

        /// <summary>
        /// hides/shows error message
        /// </summary>
        public bool ShowError
        {
            get { return _showError; }
            set
            {
                if (value != _showError)
                {
                    _showError = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowError)));
                }
            }
        }

        /// <summary>
        /// property used to display progress
        /// of installation/uninstallation
        /// </summary>
        public bool InstallUninstallProgress
        {
            get { return _installUninstallProgress; }
            set
            {
                if (value != _installUninstallProgress)
                {
                    _installUninstallProgress = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstallUninstallProgress))
                    );
                }
            }
        }
        public List<string> CommonInstallationItems { get; set; }

        /// <summary>
        /// The display to make
        /// </summary>
        public string SelectedView
        {
            get { return _selectedView; }
            set
            {
                if (value != _selectedView)
                {
                    _selectedView = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(SelectedView))
                    );
                }
            }
        }

        /// <summary>
        /// groups of products to be displayed in the c1 tab
        /// </summary>
        public ObservableCollection<GroupedEdition> GroupedEditions
        {
            get { return _groupedEditions; }
            set
            {
                if (value != _groupedEditions)
                {
                    _groupedEditions = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(GroupedEditions))
                    );
                }
            }
        }

        /// <summary>
        /// list of commoninstallationfiles
        /// </summary>
        public ObservableCollection<string> CommonInstallationItemList
        {
            get { return _commonInstallationItemList; }
            set
            {
                if (value != _commonInstallationItemList)
                {
                    _commonInstallationItemList = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(CommonInstallationItemList))
                    );
                }
            }
        }

        /// <summary>
        /// Items to be displayed on the left hand treeview
        /// </summary>
        public ObservableCollection<FeatureItem> FeatureItems
        {
            get { return _featureItems; }
            set
            {
                if (value != _featureItems)
                {
                    _featureItems = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(FeatureItems))
                    );
                }
            }
        }

        /// <summary>
        /// display the download progress of data
        /// </summary>
        public string LatestNews
        {
            get { return _latestNews; }
            set
            {
                if (value != _latestNews)
                {
                    _latestNews = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LatestNews)));
                }
            }
        }

        /// <summary>
        /// display the download progress of data
        /// </summary>
        public string DownloadDataProgressString
        {
            get { return _downloadDataProgressString; }
            set
            {
                if (value != _downloadDataProgressString)
                {
                    _downloadDataProgressString = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DownloadDataProgressString))
                    );
                }
            }
        }

        /// <summary>
        /// determines whether an edition is
        /// to be checked or repaired
        /// </summary>
        public bool IsEditionChecked
        {
            get { return _isEditionChecked; }
            set
            {
                if (value != _isEditionChecked)
                {
                    _isEditionChecked = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEditionChecked"));
                }
            }
        }

        /// <summary>
        /// property to display the loading spinner
        /// </summary>
        public bool GettingData
        {
            get { return _gettingData; }
            set
            {
                if (value != _gettingData)
                {
                    _gettingData = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("GettingData"));
                }
            }
        }

        /// <summary>
        /// sets when the settings button is
        /// to be enabled/disabled
        /// </summary>
        public bool IsSettingsButtonEnabled
        {
            get { return _isSettingsButtonEnabled; }
            set
            {
                if (value != _isSettingsButtonEnabled)
                {
                    _isSettingsButtonEnabled = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsSettingsButtonEnabled))
                    );
                }
            }
        }

        /// <summary>
        /// sets when the close button is
        /// to be enabled/disabled
        /// </summary>
        public bool IsCloseButtonEnabled
        {
            get { return _isCloseButtonEnabled; }
            set
            {
                if (value != _isCloseButtonEnabled)
                {
                    _isCloseButtonEnabled = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsCloseButtonEnabled))
                    );
                }
            }
        }

        /// <summary>
        /// actual list of editions
        /// </summary>
        public ObservableCollection<Edition> EditionList
        {
            get { return _editionList; }
            set
            {
                if (value != _editionList)
                {
                    _editionList = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("EditionList"));
                }
            }
        }

        /// <summary>
        /// common edition
        /// </summary>
        public Edition CommonEdition
        {
            get { return _commonedition; }
            set
            {
                if (value != _commonedition)
                {
                    _commonedition = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(CommonEdition))
                    );
                }
            }
        }

        /// <summary>
        /// gets sets when the common Files will be installed
        /// </summary>
        public bool InstallCommonFiles
        {
            get { return _installCommon; }
            set
            {
                if (value != _installCommon)
                {
                    _installCommon = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(InstallCommonFiles))
                    );
                }
            }
        }

        /// <summary>
        /// gets sets when some extra action like license activation is performed
        /// displays the extra spinner
        /// </summary>
        public bool PerformExtraAction
        {
            get { return _performExtraAction; }
            set
            {
                if (value != _performExtraAction)
                {
                    _performExtraAction = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(PerformExtraAction))
                    );
                }
            }
        }

        /// <summary>
        /// used to set the display of the banner at the top
        /// </summary>
        public bool FirstTimeViewed
        {
            get { return _firstTimeViewed; }
            set
            {
                if (value != _firstTimeViewed)
                {
                    _firstTimeViewed = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(FirstTimeViewed))
                    );
                }
            }
        }
        #endregion

        /// <summary>
        /// Brings the window at the front
        /// </summary>
        /// <param name="e"></param>
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            ShowWindow(hwnd, SW_RESTORE);
            SetForegroundWindow(hwnd);
        }

        public FullVersionWindow(
            string controlPanelDataHash,
            string c1LiveDataHash,
            ControlPanelData controlPanelData = null,
            bool controlPanelDataDownloaded = true,
            bool fromTrial = false
        )
        {
            InitializeComponent();
            SetAppVersion();
            _controlPanelDataHash = controlPanelDataHash;
            _c1liveDataHash = c1LiveDataHash;
            _controlPanelData = controlPanelData;
            _controlPanelDataDownloaded = controlPanelDataDownloaded;
            extraActionProgressControl.AnimatedBitmap = (System.Drawing.Bitmap)
                Properties.Resources.HourGlass;
            FirstTimeViewed = !fromTrial ? RegistryOps.CheckIfFirstTimeViewed() : false;
            var customerID = RegistryOps.GetCustomerID(out string cName, out string cCmpany);
            if (customerID != 0)
            {
                CustomerName = cName;
                CustomerCompanyName = cCmpany;
            }
            this.DataContext = this;
            this.Loaded += FullVersionWindow_Loaded;
        }

        private async void FullVersionWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var isStagging = (bool)App.Current.Properties["Stagging"];

            var downloadLink = isStagging
                ? App.Current.Resources["StaggingJsonLink"].ToString()
                : (
                    !string.IsNullOrEmpty(Properties.Settings.Default.ProductJsonLink)
                        ? Properties.Settings.Default.ProductJsonLink
                        : App.Current.Resources["ProdJsonLink"].ToString()
                );

            CheckForNewVerionsOfInstaller();

            await Task.Factory.StartNew(() =>
            {
                //_webOps.DownloadCompleted += WebOps_DownloadCompleted;
                //_webOps.DownloadProgressChanged += WebOps_DownloadProgressChanged;

                //try
                //{
                //    _webOps.GetMainData();
                //}
                //catch (Exception ex)
                //{
                //    Dispatcher.BeginInvoke(
                //        DispatcherPriority.Render,
                //        new Action(() =>
                //        {
                //            var errorWindow = new ErrorWindow(
                //                string.Format(
                //                    App.Current.Resources["ErrDeserTxt"].ToString(),
                //                    "Products",
                //                    ex.Message
                //                )
                //            );
                //            errorWindow.Show();
                //            this.Close();
                //        })
                //    );
                //}

                string tempFolder = System.IO.Path.GetTempPath();
                string pathToControlPanelTxt = System.IO.Path.Combine(
                    tempFolder,
                    "c1ControlPanelEN.txt"
                );
                string resourceName = Properties.Resources.c1ControlPanelENResourceName;

                // checks if UI file exist in temp folder
                CreateCacheFile(pathToControlPanelTxt, resourceName);

                byte[] txtBytes = GetTextBytes(pathToControlPanelTxt);

                WebOps_DownloadCompleted(
                    null,
                    new DownloadedDataArg { DownloadedData = txtBytes, FileName = "ProdJson" }
                );
            });

            CheckForNewVersionOfJsonFiles(downloadLink, "ProdJson");
            //CheckForEditionsToChange();
        }

        private void CreateCacheFile(string path, string resourceName)
        {
            bool doesFileExist = File.Exists(path);

            if (!doesFileExist)
            {
                var assembly = Assembly.GetExecutingAssembly();

                string content = string.Empty;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    content = reader.ReadToEnd();
                }

                File.WriteAllText(path, content);
            }
        }

        private void CheckForEditionsToChange()
        {
            string tempPath = System.IO.Path.GetTempPath();
            string editionsToChangeFile = System.IO.Path.Combine(
                tempPath,
                Properties.Resources.editionsToChangeFileName
            );
            bool hasAdminPremission = IsRunningAsAdministrator();
            if (
                File.Exists(editionsToChangeFile)
                && new FileInfo(editionsToChangeFile).Length > 0
                && hasAdminPremission
            )
            {
                string json = File.ReadAllText(editionsToChangeFile);
                List<Dictionary<string, object>> listOfDicts = JsonConvert.DeserializeObject<
                    List<Dictionary<string, object>>
                >(json);

                File.Delete(editionsToChangeFile);

                List<string> editionNames = listOfDicts.Select(e => e["Name"].ToString()).ToList();

                foreach (Edition ed in EditionList)
                {
                    if (editionNames.Contains(ed.Name))
                    {
                        Dictionary<string, object> tempEd = listOfDicts.FirstOrDefault(e =>
                            e["Name"].ToString() == ed.Name
                        );
                        ed.IsChecked = (bool)tempEd["IsChecked"];
                        ed.IsRepairChecked = (bool)tempEd["IsRepairChecked"];
                    }
                }

                MakeChangesToEditions();
            }
        }

        private byte[] GetTextBytes(string path)
        {
            return File.ReadAllBytes(path);
        }

        private void WebOps_DownloadProgressChanged(object sender, EventArgs e)
        {
            try
            {
                DownloadDataProgressString = ((MessageArg)e).Message;
            }
            catch { }
        }

        /// <summary>
        /// handles the encrypted prodjson data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WebOps_DownloadCompleted(object sender, EventArgs e)
        {
            var dataArg = (DownloadedDataArg)e;
            try
            {
                var decodedData = Encoding.UTF8.GetString(dataArg.DownloadedData);
                switch (dataArg.FileName)
                {
                    case "ProdJson":
                    {
                        _curDecodedTxt = decodedData;
                        _controlPanelData = JsonConvert.DeserializeObject<ControlPanelData>(
                            CryptOps.Decrypt(decodedData)
                        );
                        if (_controlPanelDataDownloaded)
                        {
                            _toSaveJsonData = decodedData;
                        }
                        //_webOps.DownloadFile(_controlPanelData.LatestNewsLink, "LatestNews", App.Current.Resources["readDataServerStr"].ToString());

                        var tempFolder = System.IO.Path.GetTempPath();
                        var pathToLiveNewsFile = System.IO.Path.Combine(
                            tempFolder,
                            "latestNews.txt"
                        );
                        CreateCacheFile(
                            pathToLiveNewsFile,
                            Properties.Resources.latestNewsResourceName
                        );

                        byte[] txtBytes = GetTextBytes(pathToLiveNewsFile);
                        WebOps_DownloadCompleted(
                            null,
                            new DownloadedDataArg
                            {
                                DownloadedData = txtBytes,
                                FileName = "LatestNews",
                            }
                        );
                        break;
                    }
                    case "LatestNews":
                    {
                        LatestNews = decodedData;
                        if (!Properties.Settings.Default.ConnectLive)
                        {
                            ProcessMainData();
                            return;
                        }

                        var localFile = App.Current.Resources["LocalUpdateJson"].ToString();
                        if (File.Exists(localFile))
                        {
                            var hash = CommonOps.GetShaHash(localFile, true);
                            if (_c1liveDataHash == hash)
                            {
                                _updateJsonDataDownloaded = false;
                                WebOps_DownloadCompleted(
                                    null,
                                    new DownloadedDataArg
                                    {
                                        DownloadedData = File.ReadAllBytes(localFile),
                                        FileName = "UpdateJson",
                                    }
                                );
                                return;
                            }
                        }

                        //var updateJsonLink = !string.IsNullOrEmpty(Properties.Settings.Default.UpdateJsonLink) ?
                        //    Properties.Settings.Default.UpdateJsonLink : App.Current.Resources["UpdateJsonLink"].ToString();

                        //_webOps.DownloadFile(updateJsonLink, "UpdateJson", App.Current.Resources["readDataPreReleaseStr"].ToString());

                        var tempFolder = System.IO.Path.GetTempPath();
                        var pathToUdpateC1LiveFile = System.IO.Path.Combine(
                            tempFolder,
                            "updatesc1live.txt"
                        );
                        CreateCacheFile(
                            pathToUdpateC1LiveFile,
                            Properties.Resources.updatesC1LiveResourceName
                        );

                        byte[] txtBytes = GetTextBytes(pathToUdpateC1LiveFile);

                        WebOps_DownloadCompleted(
                            null,
                            new DownloadedDataArg
                            {
                                DownloadedData = txtBytes,
                                FileName = "UpdateJson",
                            }
                        );
                        break;
                    }

                    case "UpdateJson":
                    {
                        var updateData = JsonConvert.DeserializeObject<List<C1LiveSub>>(
                            CryptOps.Decrypt(decodedData)
                        );
                        AddHotFixVersionsToLive(updateData);
                        ProcessMainData();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Render,
                    new Action(() =>
                    {
                        switch (dataArg.FileName)
                        {
                            case "ProdJson":
                            {
                                var errorWindow = new ErrorWindow(
                                    string.Format(
                                        App.Current.Resources["ErrDeserTxt"].ToString(),
                                        "Products",
                                        ex.Message
                                    )
                                );
                                errorWindow.Show();
                                this.Close();
                                break;
                            }
                            case "LatestNews":
                            {
                                LatestNews = App
                                    .Current.Resources["latestNewsErrorText"]
                                    .ToString();
                                var localFile = App.Current.Resources["LocalUpdateJson"].ToString();
                                if (File.Exists(localFile))
                                {
                                    var hash = CommonOps.GetShaHash(localFile, true);
                                    if (_c1liveDataHash == hash)
                                    {
                                        _updateJsonDataDownloaded = false;
                                        WebOps_DownloadCompleted(
                                            null,
                                            new DownloadedDataArg
                                            {
                                                DownloadedData = File.ReadAllBytes(localFile),
                                                FileName = "UpdateJson",
                                            }
                                        );
                                        return;
                                    }
                                }
                                _webOps.DownloadFile(
                                    App.Current.Resources["UpdateJsonLink"].ToString(),
                                    "UpdateJson",
                                    App.Current.Resources["readDataPreReleaseStr"].ToString()
                                );
                                break;
                            }

                            case "UpdateJson":
                            {
                                ProcessMainData();
                                break;
                            }
                        }
                    })
                );
            }
            finally { }
        }

        /// <summary>
        /// Adding versions to the main clives
        /// from the prerelease server data
        /// </summary>
        /// <param name="prereleaseSubs"></param>
        void AddHotFixVersionsToLive(List<C1LiveSub> prereleaseSubs)
        {
            try
            {
                foreach (var edition in _controlPanelData.BuildRepository)
                {
                    foreach (var sub in edition.Subs)
                    {
                        var prereleaseSub = prereleaseSubs.FirstOrDefault(s => s.ID == sub.ID);
                        if (prereleaseSub != null)
                        {
                            sub.Versions.AddRange(prereleaseSub.Versions);
                        }
                    }

                    foreach (var sub in edition.Subs)
                    {
                        sub.Versions = sub
                            .Versions.OrderByDescending(s => new Version(s.Version))
                            .ToList();
                    }
                }
            }
            catch { }
        }

        void CheckC1LiveObjInstallationStatus(ObservableCollection<C1LiveSub> c1lives)
        {
            if (_installedLicenses == null)
            {
                var licenses = CommonOps
                    .GetInstalledKeyList()
                    .ToList()
                    .Where(l =>
                        l.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length
                        == 2
                    )
                    .ToList();
                _installedLicenses = new List<string>();
                foreach (var license in licenses)
                {
                    _installedLicenses.Add(license.Split(new char[] { ';' })[0]);
                }
            }
            foreach (var c1Live in c1lives)
            {
                c1Live.InstalledLicenses = _installedLicenses;
                c1Live.UpdateInstallDetails();
                if (c1Live.Subs?.Count() > 0)
                {
                    CheckC1LiveObjInstallationStatus(c1Live.Subs);
                }
            }
        }

        /// <summary>
        /// processes the initial data
        /// </summary>
        void ProcessMainData()
        {
            EditionList = new ObservableCollection<Edition>(
                _controlPanelData.Editions.Where(ed => ed.InstallationType != "Common")
            );

            CommonEdition = _controlPanelData.Editions.First(ed => ed.InstallationType == "Common");

            _fallbackFolders = _controlPanelData.FallBackFolders;
            CommonInstallationItems = _controlPanelData.CommonInstallationItems;

            C1Apps = _controlPanelData.Apps;

            if (C1Apps != null)
            {
                foreach (var app in C1Apps)
                {
                    var location = app.FetchLocation;
                    app.FetchLocation = null;
                    app.FetchLocation = location;
                    app.UpdateStarted += App_UpdateStarted;
                    app.ProgressChanged += App_ProgressChanged;
                    app.ProgressPercentageChanged += App_ProgressPercentageChanged;
                    app.OperationCompleted += App_OperationCompleted;
                    app.DownloadCompleted += App_DownloadCompleted;
                    try
                    {
                        bool iconExists =
                            System.Windows.Application.GetResourceStream(
                                new Uri($"pack://application:,,,{app.Image}")
                            ) != null;
                        if (!iconExists)
                            app.Image = "/AppIcons/C1Icon.ico";
                    }
                    catch (IOException e)
                    {
                        app.Image = "/AppIcons/C1Icon.ico";
                    }
                    // In the old version of c1 control panel icon file will not be found
                    // In that case use C1Icon.ico which already exist in old versions of c1 control panel
                }
            }

            CheckC1LiveObjInstallationStatus(_controlPanelData.BuildRepository);
            _controlPanelData.BuildRepository.FirstOrDefault().IsExpanded = true;
            C1Lives = _controlPanelData.BuildRepository;
            SetLiveStatus(C1Lives);
            foreach (var ed in EditionList)
            {
                ed.PropertyChanged += Ed_PropertyChanged;
            }

            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    GroupedEditions = new ObservableCollection<GroupedEdition>(
                        EditionList
                            .GroupBy(g => g.Group)
                            .Select(grp => new GroupedEdition
                            {
                                Group = grp.Key,
                                Editions = new ObservableCollection<Edition>(grp),
                            })
                            .ToList()
                    );
                })
            );

            var latest = _controlPanelData.LatestNewsLink;

            PopulatFeaturesTree();
            System.Threading.Thread.Sleep(1000);
            GettingData = false;
        }

        #region ***Left hand tree
        /// <summary>
        /// gets the featureTree*.json
        /// and populates the treeview on left
        /// embedded resource
        /// </summary>
        void PopulatFeaturesTree()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
#if EN
            string resourceName = "C1.Tools.ComponentOneControlPanel.files.featureTreeEN.json";
#elif KR
            string resourceName = "C1.Tools.ComponentOneControlPanel.files.featureTreeKR.json";
#endif

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        FeatureItems = JsonConvert.DeserializeObject<
                            ObservableCollection<FeatureItem>
                        >(reader.ReadToEnd());
                        FeatureItems.First().ToExpand = true;
                        SelectedView = FeatureItems.First().SubItems.First().ActionName;
                        FeatureItems.First().SubItems.First().IsSelected = true;
                    }
                }
            }
        }

        private async void FeatureTreeViewSelectionChanging(
            object source,
            SelectionChangingEventArgs e
        )
        {
            //cancel default unselected behavior of treeView
            if (e.RemovedItems.Count > 0)
                if (e.AddedItems[0] == e.RemovedItems[0])
                    e.Cancel = true;

            //Select first child If Parent Itemm
            if (e.AddedItems.Count > 0)
            {
                if (((e.AddedItems[0] as C1TreeViewItem).DataContext as FeatureItem).Level == 0)
                {
                    await Task.Delay(100);
                    try
                    {
                        (e.AddedItems[0] as C1TreeViewItem).FirstNode.IsSelected = true;
                    }
                    catch { }
                }
            }
        }

        private void featuresTree_Loaded(object sender, RoutedEventArgs e) { }
        #endregion
        private void Ed_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IsChecked")
            {
                IsEditionChecked = !IsEditionChecked;
                RePopulateCommonItems();
            }
            if (e.PropertyName == "IsRepairChecked")
            {
                IsEditionChecked = !IsEditionChecked;
                RePopulateCommonItems();
            }
        }

        /// <summary>
        /// adds common installation items
        /// </summary>
        void RePopulateCommonItems()
        {
            CommonInstallationItemList = new ObservableCollection<string>();
            foreach (var item in CommonInstallationItems)
            {
                CommonOps.AddToCollection(CommonInstallationItemList, item);
            }
            foreach (var ed in EditionList)
            {
                if (ed.CommonInstallationItems == null)
                    continue;
                if (
                    ed.IsChecked
                    && ed.InstallationStatus.InstallationState == InstallationStates.NotInstalled
                )
                {
                    foreach (var commonItem in ed.CommonInstallationItems)
                    {
                        CommonOps.AddToCollection(CommonInstallationItemList, commonItem);
                    }
                }
                if (ed.IsRepairChecked)
                {
                    foreach (var commonItem in ed.CommonInstallationItems)
                    {
                        CommonOps.AddToCollection(CommonInstallationItemList, commonItem);
                    }
                }
            }
        }

        /// <summary>
        /// handles presses on left hand button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ActionGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var selectedFeature = (FeatureItem)((Grid)sender).Tag;
            actvtLcnseCntrl.ShowError = actvtLcnseCntrl.ShowSuccess = false;
            if (!string.IsNullOrEmpty(selectedFeature.LaunchExe))
            {
                try
                {
                    Process.Start(selectedFeature.LaunchExe);
                }
                catch { }
                return;
            }
            try
            {
                if (selectedFeature.Level == 0 && selectedFeature.SubItems?.Count > 0)
                {
                    if (!string.IsNullOrEmpty(selectedFeature.SubItems.FirstOrDefault().LaunchExe))
                    {
                        return;
                    }
                    SelectedView = selectedFeature.SubItems.FirstOrDefault().ActionName;
                }
                else
                    SelectedView = selectedFeature.ActionName;

                switch (SelectedView)
                {
                    case "Activities":
                    {
                        DownloadDataProgressString = string.Empty;
                        // GettingData = true;
                        PopulateActivities();
                        break;
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// handles presses on left hand button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ActionTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { }

        async void PopulateActivities()
        {
            await Task.Factory.StartNew(() =>
            {
                var activityFile = System.IO.Path.Combine(
                    new string[]
                    {
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "GrapeCity",
                        "c1act.c1json",
                    }
                );
                var _activities = new ObservableCollection<Activity>();
                if (File.Exists(activityFile))
                {
                    var existingText = CryptOps.Decrypt(
                        File.ReadAllText(activityFile, Encoding.UTF8)
                    );
                    try
                    {
                        AddActivities(
                            _activities,
                            JsonConvert.DeserializeObject<ObservableCollection<Activity>>(
                                JObject.Parse(existingText)["Activities"].ToString()
                            )
                        );
                    }
                    catch
                    {
                        try
                        {
                            AddActivities(
                                _activities,
                                JsonConvert.DeserializeObject<ObservableCollection<Activity>>(
                                    existingText
                                )
                            );
                        }
                        catch { }
                    }
                }
                Activities = new ObservableCollection<YearGroupedActivity>(
                    _activities
                        .Where(y => y?.Year != null)
                        .OrderByDescending(o => o?.Time)
                        .GroupBy(a => a?.Year)
                        .Select(g => new YearGroupedActivity
                        {
                            Year = (int)g.Key,
                            Activitys = new ObservableCollection<Activity>(g),
                        })
                );

                GettingData = false;
            });
        }

        /// <summary>
        /// Adds activities to the list
        /// </summary>
        /// <param name="acivities"></param>
        void AddActivities(
            ObservableCollection<Activity> existing,
            ObservableCollection<Activity> acivities
        )
        {
            List<string> ids = new List<string>();
            foreach (var activity in acivities)
            {
                if (!ids.Contains(activity.ID))
                {
                    existing.Add(activity);
                    ids.Add(activity.ID);
                }
            }
        }

        /// <summary>
        /// back to the trial page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var trialWindow = new TrialWindow(
                _controlPanelDataHash,
                _c1liveDataHash,
                _controlPanelData,
                _controlPanelDataDownloaded
            );
            trialWindow.Show();
            this.Close();
        }

        public static bool IsRunningAsAdministrator()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        private void MakeChangesToEditions()
        {
            _settingsOpenedFromInstallation = false;
            ///caters a condition where the proceed button is cliked when the settings button is closed
            ///shows error message if any instances of visual studio is open
            var isVSClosed = CommonOps.IsVSClosed();
            if (!isVSClosed)
            {
                ErrorMessage = App.Current.Resources["VsOpenErrorText"].ToString();
                ShowError = true;
                return;
            }

            ///shows error if any of C1 directories are open
            var openWinChecker = new OpenWindowsChecker();
            var openWindows = openWinChecker.GetOpenWindows();
            if (openWindows.Count() > 0)
            {
                var str = "";
                foreach (var win in openWindows)
                {
                    str += Environment.NewLine + win;
                }
                ErrorMessage = string.Format(
                    App.Current.Resources["c1WinOpenErrorText"].ToString(),
                    str
                );
                ShowError = true;
                return;
            }

            ///shows error if any msi is running
            if (!CommonOps.IsMsiExecFree(new TimeSpan(0, 1, 0)))
            {
                ErrorMessage = App.Current.Resources["MsiOpenErrorText"].ToString();
                ShowError = true;
                return;
            }

            var currentVersion = FileVersionInfo
                .GetVersionInfo(Assembly.GetExecutingAssembly().Location)
                .FileVersion;
            var eulaAcceptVersion = RegistryOps.GetEulaAcceptFromRegistry();

            var areEditionsToInstall = EditionList.Any(ed =>
                (ed.IsChecked == true || ed.IsRepairChecked == true)
                && (
                    ed.InstallationStatus.InstallationState == InstallationStates.NotInstalled
                    || ed.InstallationStatus.InstallationState
                        == InstallationStates.IsOlderVersionInstalled
                    || ed.InstallationStatus.InstallationState == InstallationStates.IsInstalled
                )
            );

            if (currentVersion != eulaAcceptVersion && areEditionsToInstall)
            {
                _settingsOpenedFromInstallation = true;
                DisplayEula = true;
                return;
            }
            InstallUninstallProgress = true;
            VsOps.PopulateVsDirectories();
            foreach (var edition in EditionList)
            {
                bool isNotInstalled =
                    edition.InstallationStatus.InstallationState == InstallationStates.NotInstalled;
                bool isInstalledOrOlder =
                    edition.InstallationStatus.InstallationState == InstallationStates.IsInstalled
                    || edition.InstallationStatus.InstallationState
                        == InstallationStates.IsOlderVersionInstalled;

                if (
                    (isInstalledOrOlder && (!edition.IsChecked || edition.IsRepairChecked))
                    || (isNotInstalled && edition.IsChecked)
                )
                {
                    _updateVersionCount++;
                    _updateCompletedCount = 0;
                    IsCloseButtonEnabled = false;
                    IsSettingsButtonEnabled = false;
                    edition.IsUpdating = true;
                    actionControl.SetEditionCompletedHandling();
                    Task.Factory.StartNew(() => edition.PerformAction(false));
                }
            }
        }

        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            bool hasElevatedPermission = IsRunningAsAdministrator();
            if (hasElevatedPermission)
            {
                MakeChangesToEditions();
            }
            else
            {
                List<Edition> editionsToChange = new List<Edition> { };
                foreach (var edition in EditionList)
                {
                    bool isNotInstalled =
                        edition.InstallationStatus.InstallationState
                        == InstallationStates.NotInstalled;
                    bool isInstalledOrOlder =
                        edition.InstallationStatus.InstallationState
                            == InstallationStates.IsInstalled
                        || edition.InstallationStatus.InstallationState
                            == InstallationStates.IsOlderVersionInstalled;

                    if (
                        (isInstalledOrOlder && (!edition.IsChecked || edition.IsRepairChecked))
                        || (isNotInstalled && edition.IsChecked)
                    )
                    {
                        _updateVersionCount++;
                        _updateCompletedCount = 0;
                        IsCloseButtonEnabled = false;
                        IsSettingsButtonEnabled = false;
                        edition.IsUpdating = true;
                        actionControl.SetEditionCompletedHandling();
                        editionsToChange.Add(edition);
                    }
                }
                // Write to temporary file
                string json = JsonConvert.SerializeObject(editionsToChange, Formatting.Indented);

                try
                {
                    string tempPath = System.IO.Path.GetTempPath();
                    string filePath = System.IO.Path.Combine(
                        tempPath,
                        Properties.Resources.editionsToChangeFileName
                    );

                    File.WriteAllText(filePath, json);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message);
                    return;
                }

                AlertDialogTitle = "Restart application";
                AlertDialogMessage = $"To install/uninstall the selected edition(s), please run the application with administrator privileges.";
                PositiveButtonText = "";

                alertDialog.NegativeButtonText = "Close";

                alertDialog.PositiveButtonClicked = null;
                alertDialog.PositiveButtonClicked += RestartButton_Clicked;
                // Show update text button
                ShowAlertDialog = true;
            }
        }

        private void RestartButton_Clicked()
        {
            string exePath = Assembly.GetExecutingAssembly().Location;

            string arguments =
                $"-Command \"Start-Sleep -Seconds 3; Start-Process -FilePath '{exePath}' -Verb RunAs\"";
            if (File.Exists(exePath))
            {
                Process.Start(
                    new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = arguments,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        CreateNoWindow = true,
                    }
                );
                System.Windows.Application.Current.Shutdown();
            }
            else
            {
                System.Windows.MessageBox.Show($"Executable not found at: {exePath}.");
            }
        }

        private void actionControl_CloseButtonClicked(object sender, EventArgs e)
        {
            InstallUninstallProgress = false;
            IsEditionChecked = false;
            foreach (var edition in EditionList)
            {
                edition.IsUpdating = false;
                edition.InstallationStatusChanged = false;
            }
        }

        private void actionControl_OperationCompleted(object sender, EventArgs e)
        {
            _updateCompletedCount++;
            if (_updateVersionCount != _updateCompletedCount)
                return;

            if (
                !CheckInstallationStatus("ComponentOne Studio for MVC")
                && !CheckInstallationStatus("ComponentOne Web API")
            )
            {
                RegistryOps.RemoveNugetPath();
            }

            if (EditionList.Where(edd => edd.IsUpdating).All(ed => ed.IsAborted))
            {
                IsCloseButtonEnabled = true;
                IsSettingsButtonEnabled = true;
                return;
            }
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    commonActionControl.SetDataContextHandling(CommonEdition);
                })
            );
            InstallUninstallProgress = false;
            InstallCommonFiles = true;
            CommonEdition.IsChecked = true;
            SetAppStatus();
            SetLiveStatus(C1Lives);
            var installedSkuList = EditionList
                .Where(edition =>
                    edition.InstallationStatus.InstallationState == InstallationStates.IsInstalled
                    || edition.InstallationStatus.InstallationState
                        == InstallationStates.IsOlderVersionInstalled
                )
                .Select(edition => edition.SKU)
                .ToList();
            CommonEdition.OperationCompleted -= CommonEdition_OperationCompleted;
            CommonEdition.OperationCompleted += CommonEdition_OperationCompleted;
            Task.Factory.StartNew(() =>
            {
                if (EditionList.Any(ed => ed.IsSuccessFullyInstalled))
                {
                    CommonEdition.PerformAction(false, installedSkuList);
                    return;
                }
                _updateVersionCount = _updateCompletedCount = 0;
                if (EditionList.Any(ed => ed.InstallationStatusChanged))
                {
                    CommonOps.UpdateVisualStudioExtensionsFile();
                    ShowUpdateVS = true;
                    CommonOps.UpdateVisualStudioConfiguration();
                    ShowUpdateVS = false;
                }
                InstallUninstallProgress = true;
                ShowError = false;
                InstallCommonFiles = false;
                IsCloseButtonEnabled = true;
                IsSettingsButtonEnabled = true;
                SetAppStatus();
                Dispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Render,
                    new Action(() =>
                    {
                        FlashWindow.Flash(this);
                    })
                );
            });
        }

        /// <summary>
        /// checks the installation status of an edition
        /// </summary>
        private bool CheckInstallationStatus(string controlPanelEntry)
        {
            try
            {
                var installedState = EditionList
                    .First(ed => ed.ControlPanelEntry == controlPanelEntry)
                    .InstallationStatus.InstallationState;
                if (installedState == InstallationStates.NotInstalled)
                    return false;
                return true;
            }
            catch { }
            return false;
        }

        private void SetAppStatus()
        {
            if (C1Apps != null)
            {
                foreach (var app in C1Apps)
                {
                    var location = app.FetchLocation;
                    app.FetchLocation = null;
                    app.FetchLocation = location;
                }
            }
        }

        private void CommonEdition_OperationCompleted(object sender, EventArgs e)
        {
            _updateVersionCount = _updateCompletedCount = 0;
            var operationArg = (OperationArg)e;
            if (operationArg.Success)
            {
                CommonOps.PerformCommonInstallationActivities(_fallbackFolders, _toSaveJsonData);
#if EN
                CommonOps.InstallLoggerTask(true);
#endif
                InstallCommonFiles = false;
                ShowUpdateVS = true;
                CommonOps.UpdateVisualStudioConfiguration();
                ShowUpdateVS = false;
                InstallUninstallProgress = true;
                ShowError = false;
            }
            else
            {
                ErrorMessage = string.Format(
                    App.Current.Resources["ErrorInstCommonTxt"].ToString(),
                    RegistryOps.GetDownLoadFolderFromRegistry() + @"\Common.log"
                );
                InstallCommonFiles = false;
                InstallUninstallProgress = true;
                ShowError = true;
            }
            IsCloseButtonEnabled = true;
            IsSettingsButtonEnabled = true;
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Render,
                new Action(() =>
                {
                    FlashWindow.Flash(this);
                })
            );
        }

        /// <summary>
        /// closing the update vs window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdatingVSControl_CloseClicked(object sender, EventArgs e)
        {
            ShowUpdateVS = false;
            IsCloseButtonEnabled = true;
            IsSettingsButtonEnabled = true;
            if (_c1LiveHidden)
            {
                UpdateC1Live = true;
                _c1LiveHidden = false;
            }
            else
            {
                InstallCommonFiles = false;
                InstallUninstallProgress = true;
            }
            SetAppStatus();
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Render,
                new Action(() =>
                {
                    FlashWindow.Flash(this);
                })
            );
        }

        /// <summary>
        /// handles the viewing of logs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InstallActionControl_ViewLogClicked(object sender, EventArgs e)
        {
            InstallUninstallProgress = false;
            var logs = ((LogEventArgs)e).OperationLog;
            OperationLogs = new ObservableCollection<Log>(logs.SubLogs);
            OperationLogs.First().SavedPath = logs.SavedPath;
            ViewLog = true;
        }

        private void LicenseActivateControl_OperationStarted(object sender, EventArgs e)
        {
            PerformExtraAction = true;
        }

        private void LicenseActivateControl_OperationEnded(object sender, EventArgs e)
        {
            PerformExtraAction = false;
        }

        private void FullVersionDisplayControl_CloseButtonClicked(object sender, EventArgs e)
        {
            RegistryOps.RemoveFirstTimeViewed();
            FirstTimeViewed = false;
        }

        /// <summary>
        /// closes the error dialog
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ErrorControl_CloseButtonClicked(object sender, EventArgs e)
        {
            ShowError = false;
        }

        private void LogViewerControl_ButtonClicked(object sender, EventArgs e)
        {
            switch (SelectedView)
            {
                case "Install":
                {
                    InstallUninstallProgress = true;

                    break;
                }
                case "Builds":
                {
                    UpdateC1Live = true;
                    break;
                }
            }
            ViewLog = false;
        }

        #region *** update section
        private void BuildRepository_DisplayUpdate(object sender, EventArgs e)
        {
            var live = (UpdateC1LiveEventArgs)e;
            UpdateAbleC1Live = live.UpdateLive;
            UpdateC1Live = true;
        }

        private void C1LiveUpdateControl_HideUpdate(object sender, EventArgs e)
        {
            UpdateC1Live = false;
        }

        private void C1LiveUpdateControl_DownloadLiveZip(object sender, EventArgs e)
        {
            UpdateC1Live = false;
            C1LiveUpdating = true;

            Task.Factory.StartNew(() =>
            {
                var downloadFileArg = (DownloadFileLiveArg)e;
                c1LiveUpdater.DownloadZip(downloadFileArg);
            });
        }

        private void c1LiveUpdater_CloseDisplay(object sender, EventArgs e)
        {
            C1LiveUpdating = false;
        }

        /// <summary>
        /// handles failure of updates
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void C1LiveUpdateControl_UpdateFailed(object sender, EventArgs e)
        {
            UpdateC1Live = false;
            C1LiveUpdating = false;
            ErrorMessage = ((MessageArg)e).Message;
            ShowError = true;
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Render,
                new Action(() =>
                {
                    FlashWindow.Flash(this);
                })
            );
        }

        private void C1LiveUpdateControl_ViewLogClicked(object sender, EventArgs e)
        {
            var logs = ((LogEventArgs)e).OperationLog;
            OperationLogs = new ObservableCollection<Log>(logs.SubLogs);
            OperationLogs.First().SavedPath = logs.SavedPath;
            ViewLog = true;
            UpdateC1Live = false;
        }

        /// <summary>
        /// disable the close button when the update starts
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void C1LiveUpdateControl_UpdateStarted(object sender, EventArgs e)
        {
            bool hasElevatedPermission = IsRunningAsAdministrator();
            if (hasElevatedPermission)
            {
                IsCloseButtonEnabled = false;
            }
        }

        /// <summary>
        /// handles success of a live object
        /// update
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void C1LiveUpdateControl_UpdateSucceeded(object sender, EventArgs e)
        {
            var arg = (OperationArg)e;
            var activities = new List<Activity>();
            activities.Add(arg.OperationActivity);
            CommonOps.LogActivitiesInMachineFile(activities);
            CommonOps.UpdateVisualStudioExtensionsFile();
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Render,
                new Action(() =>
                {
                    _c1LiveHidden = true;
                    ShowUpdateVS = true;
                    UpdateC1Live = false;
                    Task.Factory.StartNew(() =>
                    {
                        CommonOps.UpdateVisualStudioConfiguration();
                        ShowUpdateVS = false;
                        UpdateC1Live = true;
                        _c1LiveHidden = false;
                        IsCloseButtonEnabled = true;
                        FlashWindow.Flash(this);
                    });
                })
            );
        }

        /// <summary>
        /// fires when the update is aborted
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void C1LiveUpdateControl_UpdateAborted(object sender, EventArgs e)
        {
            _c1LiveHidden = false;
            ShowUpdateVS = false;
            UpdateC1Live = false;
            IsCloseButtonEnabled = true;

            if(e is AdminPermissionEventArgs) {
                var errorArg = (AdminPermissionEventArgs)e;
                if(errorArg.errorCode==1){
                    AlertDialogTitle = "Restart application";
                    AlertDialogMessage = $"This action requires administrator privileges, please run the application with administrator privileges.";
                    PositiveButtonText = "Restart";

                    alertDialog.PositiveButtonClicked = null;
                    alertDialog.PositiveButtonClicked += RestartButton_Clicked;
                    // Show update text button
                    ShowAlertDialog = true;
                }
            }
        }
        #endregion

        #region ***apps
        private void App_UpdateStarted(object sender, EventArgs e)
        {
            IsAppUpdating = true;
            AppUpdateErrored = false;
            AppDownloadCompleted = false;
            AppUpdatePercent = 0;
            var arg = (MessageArg)e;
            AppUpdateHeader = arg.Message;
            _updateAbleApp = (C1App)sender;
        }

        private void App_ProgressChanged(object sender, EventArgs e)
        {
            var arg = (MessageArg)e;
            AppUpdateProgressString = arg.Message;
        }

        private void App_ProgressPercentageChanged(object sender, EventArgs e)
        {
            var arg = (MessageArgWithPercent)e;
            AppUpdatePercent = arg.Percentage;
        }

        private void App_OperationCompleted(object sender, EventArgs e)
        {
            var arg = (OperationArg)e;
            if (!arg.Success)
            {
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Render,
                    new Action(() =>
                    {
                        OperationLogs =
                            new ObservableCollection<C1.Tools.ComponentOneControlPanel.Containers.Log>(
                                arg.OperationLog.SubLogs
                            );
                        AppUpdateErrored = true;
                        var savedPath = System.IO.Path.Combine(
                            new string[]
                            {
                                RegistryOps.GetDownLoadFolderFromRegistry(),
                                Name + ".log",
                            }
                        );
                        File.WriteAllText(
                            savedPath,
                            JsonConvert.SerializeObject(arg.OperationLog, Formatting.Indented),
                            Encoding.UTF8
                        );
                        OperationLogs.FirstOrDefault().SavedPath = savedPath;
                    })
                );
            }
            else
                IsAppUpdating = false;
        }

        private void AppUpdaterControl_ViewLog(object sender, EventArgs e)
        {
            ViewLog = true;
            IsAppUpdating = false;
        }

        private void AppUpdaterControl_HideInstall(object sender, EventArgs e)
        {
            ViewLog = false;
            IsAppUpdating = false;
        }

        private void AppUpdaterControl_AbortApp(object sender, EventArgs e)
        {
            _updateAbleApp.Abort();
            IsAppUpdating = false;
        }

        private void App_DownloadCompleted(object sender, EventArgs e)
        {
            AppDownloadCompleted = true;
        }
        #endregion

        #region ***WindowHandling

        /// <summary>
        /// making the window draggable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                try
                {
                    this.DragMove();
                }
                catch { }
            }
        }

        /// <summary>
        /// handling the top panel button clicks
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WindowHeader_ActionButtonClicked(object sender, EventArgs e)
        {
            var clickedHeaderButtonType = (HeaderButtonClickArg)e;
            switch (clickedHeaderButtonType.ButtonType)
            {
                case HeaderButtonTypes.Close:
                {
                    if (FirstTimeViewed)
                        RegistryOps.RemoveFirstTimeViewed();
                    App.Current.Shutdown();
                    Environment.Exit(0);
                    break;
                }
                case HeaderButtonTypes.Minimize:
                {
                    this.WindowState = WindowState.Minimized;
                    break;
                }
                case HeaderButtonTypes.Maximize:
                {
                    this.WindowState =
                        this.WindowState == WindowState.Normal
                            ? WindowState.Maximized
                            : WindowState.Normal;
                    break;
                }
            }
        }

        /// <summary>
        /// making the scrollviewer scroll on mouse wheel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditionsTile_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            try
            {
                if (e.Delta != 0)
                {
                    var c1ScrollViewer = FindParent<C1ScrollViewer>((C1TileListBox)sender);
                    c1ScrollViewer.ScrollToVerticalOffset(c1ScrollViewer.VerticalOffset - e.Delta);
                    e.Handled = true;
                }
            }
            catch { }
        }

        /// <summary>
        /// finds the parent of an element in the visual tree
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="child"></param>
        /// <returns></returns>
        private static T FindParent<T>(DependencyObject child)
            where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null)
                return null;

            if (parentObject is T parent)
                return parent;
            else
                return FindParent<T>(parentObject);
        }

        private void ContactUsButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["ContactUsLink"].ToString());
        }

        #endregion

        #region ***eula
        private void DisplayEULAControl_EulaClosed(object sender, EventArgs e)
        {
            DisplayEula = false;
        }

        private void DisplayEULAControl_EulaAccepted(object sender, EventArgs e)
        {
            DisplayEula = false;
            var currentVersion = FileVersionInfo
                .GetVersionInfo(Assembly.GetExecutingAssembly().Location)
                .FileVersion;
            if (!RegistryOps.SetAcceptedEulaVersion(currentVersion, out string error))
            {
                ErrorMessage = error;
                ShowError = true;
                return;
            }

            DisplaySettings = true;
        }

        private void SettingsControl_SettingsUpdateCompleted(object sender, EventArgs e)
        {
            var resultArg = (MessageArgWithResult)e;
            if (!resultArg.Result)
            {
                ErrorMessage = resultArg.Message;
                DisplaySettings = false;
                ShowError = true;
                return;
            }
            AcceptSettingsChanged = !AcceptSettingsChanged;
            DisplaySettings = false;
            if (_settingsOpenedFromInstallation)
                ProceedButton_Click(null, null);
        }

        #endregion

        private void SetLiveStatus(ObservableCollection<C1LiveSub> subLivs)
        {
            if (subLivs != null)
            {
                foreach (var c1live in subLivs)
                {
                    var cntrolPanelEntry = c1live.ControlPanelEntry;
                    c1live.ControlPanelEntry = null;
                    c1live.ControlPanelEntry = cntrolPanelEntry;
                    c1live.UpdateInstallDetails();
                    if (c1live.Subs?.Count() > 0)
                    {
                        SetLiveStatus(c1live.Subs);
                    }
                }
            }
        }

        private void SettingsControl_Loaded(object sender, RoutedEventArgs e) { }

        private void WindowsHeaderWithSettings_SettingsButtonClicked(object sender, EventArgs e)
        {
            DisplaySettings = !DisplaySettings;
        }

        private void SettingsControl_SettingsClosed(object sender, EventArgs e)
        {
            DisplaySettings = false;
        }

        private void WindowsHeaderWithSettings_UserButtonClicked(object sender, EventArgs e)
        {
            DisplayUser = !DisplayUser;
        }

        private void LoggedInUserControl_LoggedInUserClosed(object sender, EventArgs e)
        {
            DisplayUser = false;
        }

        private void LoggedInUserControl_LoggedOut(object sender, EventArgs e)
        {
            CustomerName = string.Empty;
            CustomerCompanyName = string.Empty;
            DisplayUser = false;
        }

        /// <summary>
        /// making the scrollviewer scroll on mouse wheel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AppsContainer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            try
            {
                if (e.Delta != 0)
                {
                    appsScrollViewer.ScrollToVerticalOffset(
                        appsScrollViewer.VerticalOffset - e.Delta
                    );
                    e.Handled = true;
                }
            }
            catch { }
        }

        private void BuildRepository_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            try
            {
                if (e.Delta != 0)
                {
                    liveScrollViewer.ScrollToVerticalOffset(
                        liveScrollViewer.VerticalOffset - e.Delta
                    );
                    e.Handled = true;
                }
            }
            catch { }
        }

        private void SetAppVersion()
        {
            var assemblyLocation = Assembly.GetExecutingAssembly().Location;
            VersionTxt = FileVersionInfo.GetVersionInfo(assemblyLocation).FileVersion;
        }

        private async void CheckForNewVerionsOfInstaller()
        {
            await Task.Run(() =>
            {
                bool hasInternet = CheckInternetAvailability();
                if (hasInternet)
                {
                    var assemblyLocation = Assembly.GetExecutingAssembly().Location;
                    string controlPanelDataHash = string.Empty;
                    string c1LiveDataHash = string.Empty;

                    try
                    {
                        var webOps = new WebOps();
                        string latestUrl;
                        string newVersion = string.Empty;
                        string currentAppVersion = VersionTxt;
                        bool isUpdatable = webOps.CheckIfUpdatable(
                            CommonOps.GetShaHash(assemblyLocation),
                            currentAppVersion,
                            out latestUrl,
                            out controlPanelDataHash,
                            out c1LiveDataHash,
                            out newVersion
                        );

                        if (isUpdatable)
                        {
                            AlertDialogMessage =
                                $"Current version {currentAppVersion}. Update to version {newVersion}?";
                            // Show update text button
                            ShowNewVersionAvailableBtn = true;
                        }
                        else
                        {
                            ShowNewVersionAvailableBtn = false;
                        }
                    }
                    catch { }
                }
            });
        }

        private async void CheckForNewVersionOfJsonFiles(string link, string fileName)
        {
            await Task.Run(() =>
            {
                using (var client = new C1WebClient())
                {
                    client.DownloadDataCompleted += (sndr, ev) =>
                        File_DownloadDataCompleted(sndr, ev, fileName);
                    client.DownloadProgressChanged += (sndr, ev) =>
                    {
                        try
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                pbUpdateChecking.Value = ev.ProgressPercentage;
                            });
                        }
                        catch (Exception e) { }
                    };
                    client.DownloadDataAsync(new Uri(link));
                    ShowUpdateCheckingProgressbar = true;
                }
            });
        }

        private void File_DownloadDataCompleted(
            object sender,
            DownloadDataCompletedEventArgs e,
            string jsonName
        )
        {
            if (e.Error == null)
            {
                var decodedData = Encoding.UTF8.GetString(e.Result);
                string tempFolder = System.IO.Path.GetTempPath();
                switch (jsonName)
                {
                    case "ProdJson":
                        _showNewContentAvailableMsg = _curDecodedTxt != decodedData ? true : false;

                        if (_showNewContentAvailableMsg)
                        {
                            _toSaveJsonData = decodedData;
                            _controlPanelData = JsonConvert.DeserializeObject<ControlPanelData>(
                                CryptOps.Decrypt(decodedData)
                            );
                        }

                        var controlPanelData = JsonConvert.DeserializeObject<ControlPanelData>(
                            CryptOps.Decrypt(decodedData)
                        );

                        string pathToControlPanelTxt = System.IO.Path.Combine(
                            tempFolder,
                            "c1ControlPanelEN.txt"
                        );
                        WriteDataToFile(pathToControlPanelTxt, decodedData);
                        CheckForNewVersionOfJsonFiles(
                            controlPanelData.LatestNewsLink,
                            "LatestNews"
                        );
                        break;
                    case "LatestNews":
                        string pathToLatestNewsTxt = System.IO.Path.Combine(
                            tempFolder,
                            "latestNews.txt"
                        );
                        WriteDataToFile(pathToLatestNewsTxt, decodedData);
                        var updateJsonLink = !string.IsNullOrEmpty(
                            Properties.Settings.Default.UpdateJsonLink
                        )
                            ? Properties.Settings.Default.UpdateJsonLink
                            : App.Current.Resources["UpdateJsonLink"].ToString();
                        CheckForNewVersionOfJsonFiles(updateJsonLink, "UpdateJson");
                        break;
                    case "UpdateJson":
                        string pathToUpdatesc1Live = System.IO.Path.Combine(
                            tempFolder,
                            "updatesc1live.txt"
                        );
                        WriteDataToFile(pathToUpdatesc1Live, decodedData);
                        ShowNewContentAvailableMsg = _showNewContentAvailableMsg;
                        ShowUpdateCheckingProgressbar = false;

                        break;
                }
            }
            else if (e.Error != null)
            {
                ShowUpdateCheckingProgressbar = false;
            }
        }

        private void WriteDataToFile(string path, string contents)
        {
            try
            {
                File.WriteAllText(path, contents);
            }
            catch (Exception e) { }
        }

        private string GetResourceString(string key)
        {
            return App.Current.Resources[key]?.ToString();
        }

        private string GetValueOrResource(string settingValue, string resourceKey)
        {
            return !string.IsNullOrEmpty(settingValue)
                ? settingValue
                : GetResourceString(resourceKey);
        }

        private bool CheckInternetAvailability()
        {
            List<string> checkUrls = new List<string>();
            var isStagging = (bool)App.Current.Properties["Stagging"];
            bool hasInternet = false;

            // Main json link that contains Editions, Build Repository, Apps)
            // isStagging
            //    ? App.Current.Resources["StaggingJsonLink"].ToString()
            //    : (!string.IsNullOrEmpty(Properties.Settings.Default.ProductJsonLink)
            //        ? Properties.Settings.Default.ProductJsonLink
            //        : App.Current.Resources["ProdJsonLink"].ToString());

            string fetchurl = isStagging
                ? GetResourceString("StaggingJsonLink")
                : GetValueOrResource(Properties.Settings.Default.ProductJsonLink, "ProdJsonLink");

            checkUrls.Add(fetchurl);

            // Update link to check if new update is available for c1 installer
            // !string.IsNullOrEmpty(Properties.Settings.Default.CheckUpdateLink)
            //    ? Properties.Settings.Default.CheckUpdateLink
            //    : App.Current.Resources["chkUpdtLnk"].ToString();
            fetchurl = GetValueOrResource(
                Properties.Settings.Default.CheckUpdateLink,
                "chkUpdtLnk"
            );

            checkUrls.Add(fetchurl);
#if EN
            // Hotfix link
            // !string.IsNullOrEmpty(Properties.Settings.Default.UpdateJsonLink)
            //    ? Properties.Settings.Default.UpdateJsonLink
            //    : App.Current.Resources["UpdateJsonLink"].ToString();
            fetchurl = GetValueOrResource(
                Properties.Settings.Default.UpdateJsonLink,
                "UpdateJsonLink"
            );

            checkUrls.Add(fetchurl);
#endif
            var webOps = new WebOps();
            int disconnectedFromInternet = 0;

            Parallel.ForEach(
                checkUrls,
                (url, state) =>
                {
                    bool isLinkLive = webOps.CheckIfLinksLive(url);
                    if (isLinkLive)
                    {
                        Interlocked.CompareExchange(ref disconnectedFromInternet, 1, 0);
                        state.Stop();
                    }
                }
            );
            hasInternet = disconnectedFromInternet == 0 ? false : true;

            return hasInternet;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (ShowNewVersionAvailableBtn)
            {
                //AlertDialogTitle = "New version avilable";

                //PositiveButtonText = "Update";

                //alertDialog.PositiveButtonClicked += AlertDialog_PositiveButtonClicked;

                //ShowAlertDialog = true;

                Dispatcher.BeginInvoke(
                DispatcherPriority.ApplicationIdle,
                new Action(() =>
                {
                    var updateCheckerWindow = new UpdateCheckerWindow();
                    updateCheckerWindow.Show();
                    this.Close();
                })
            );
            }
        }

        private void AlertDialog_NegativeButtonClicked(object sender, RoutedEventArgs e)
        {
            IsCloseButtonEnabled = true;
            IsSettingsButtonEnabled = true;
            ShowAlertDialog = false;
        }

        private void AlertDialog_PositiveButtonClicked()
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.ApplicationIdle,
                new Action(() =>
                {
                    var updateCheckerWindow = new UpdateCheckerWindow();
                    updateCheckerWindow.Show();
                    this.Close();
                })
            );
        }
    }
}