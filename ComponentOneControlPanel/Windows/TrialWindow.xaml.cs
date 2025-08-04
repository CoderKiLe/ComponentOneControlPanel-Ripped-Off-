using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Containers.Editions;
using C1.Tools.ComponentOneControlPanel.Operations;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using SystemIO = System.IO;
namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for TrialWindow.xaml
    /// </summary>
    public partial class TrialWindow : Window,INotifyPropertyChanged
    {
        #region *** event decalaration
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region ***vars
        string _controlPanelDataHash;
        string _c1liveDataHash;
        bool _gettingData = true;
        bool _installUninstallProgress = false;
        bool _viewLog = false;
        bool _isEditionChecked = false;
        bool _showError = false;
        bool _installCommon = false;
        ObservableCollection<Log> _operationLogs;
        ObservableCollection<Edition> _editionList = new ObservableCollection<Edition>();
        Edition _commonedition = new Edition();
        string _errorMessage;
        int _actionProgress;
        List<FallBackFolder> _fallbackFolders = new List<FallBackFolder>();
        bool _showUpdateVS = false;
        string _toSaveJsonData ;
        bool _controlPanelDataDownloaded = true;
        bool _isCloseButtonEnabled = true;
        ControlPanelData _c1ControlPanelData;
        string _downloadDataProgressString;
        int _updateVersionCount;
        int _updateCompletedCount;
        #endregion

        #region ***properties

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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DownloadDataProgressString)));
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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCloseButtonEnabled)));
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
                if(value!=_showUpdateVS)
                {
                    _showUpdateVS= value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowUpdateVS)));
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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CommonEdition)));
                }
            }
        }
        /// <summary>
        /// error message
        /// </summary>
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                if (value != _errorMessage)
                {
                    _errorMessage = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorMessage)));
                }
            }
        }
        public ObservableCollection<Log> OperationLogs
        {
            get { return _operationLogs; }
            set
            {
                if(value != _operationLogs)
                {
                    _operationLogs = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OperationLogs)));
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
        public bool InstallUninstallProgress
        {
            get { return _installUninstallProgress; }
            set
            {
                if (value != _installUninstallProgress)
                {
                    _installUninstallProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("InstallUninstallProgress"));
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

        public bool ShowError
        {
            get{ return _showError;}
            set
            {
                if(value!=_showError)
                {
                    _showError=value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(ShowError)));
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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InstallCommonFiles)));
                }
            }
        }

        
        #endregion

        #region ***ctors
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="c1ControlPanelDataHash"></param>
        /// <param name="c1liveDataHash"></param>
        public TrialWindow(string c1ControlPanelDataHash,
            string c1liveDataHash,
            ControlPanelData controlPanelData = null,bool controlPaneldataDownloaded=true)
        {
            InitializeComponent();
            _controlPanelDataHash = c1ControlPanelDataHash;
            _c1liveDataHash = c1liveDataHash;
            _c1ControlPanelData = controlPanelData;
            _controlPanelDataDownloaded = controlPaneldataDownloaded;
            this.DataContext = this;
            ThemeApplicator.OfficeTheme.Apply(this);
            this.Loaded += TrialWindow_Loaded;
        }
        #endregion

        #region ***methods
        /// <summary>
        /// loading the products list 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void TrialWindow_Loaded(object sender, RoutedEventArgs e)
        {
            
            await Task.Factory.StartNew(() =>
            {
                
                var webOps = new WebOps();
                webOps.DownloadCompleted += WebOps_DownloadCompleted;
                webOps.DownloadProgressChanged += WebOps_DownloadProgressChanged;
                try
                {
                    if (_c1ControlPanelData != null)
                    {
                        try
                        {
                            WebOps_DownloadCompleted(null, new DownloadedDataArg
                            {
                                DownloadedData = Encoding.UTF8.GetBytes(CryptOps.Encrypt(JsonConvert.SerializeObject(_c1ControlPanelData))),
                                FileName = "ProdJson"
                            }); ;
                        }
                        catch
                        {
                            _c1ControlPanelData = null;
                            TrialWindow_Loaded(null, null);
                        }
                        return;
                    }
                    var localFile = App.Current.Resources["LocalProdJson"].ToString();
                    if (File.Exists(localFile))
                    {
                        var hash = CommonOps.GetShaHash(localFile, true);
                        if (_controlPanelDataHash != hash)
                        {
                           
                            webOps.GetMainData();
                        }
                        else
                        {
                            _controlPanelDataDownloaded = false;
                            WebOps_DownloadCompleted(null, new DownloadedDataArg
                            {
                                DownloadedData = File.ReadAllBytes(localFile),
                                FileName = "ProdJson"
                            });
                        }
                    }
                    else
                    {
                        webOps.GetMainData();
                    }

                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    {
                        var errorWindow = new ErrorWindow(string.Format(App.Current.Resources["ErrDeserTxt"].ToString(), "Products", ex.Message));
                        errorWindow.Show();
                        this.Close();
                    }));
                }
                finally
                {
                   
                }

            });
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
            try
            {
                if (e is DownloadedDataArg dataArg && dataArg.FileName == "ProdJson")
                {
                    if(_c1ControlPanelData==null)
                    {
                        _c1ControlPanelData = JsonConvert.DeserializeObject<ControlPanelData>(CryptOps.Decrypt(Encoding.UTF8.GetString(dataArg.DownloadedData)));
                    }
                    
                    //App.Current.Properties["ServiceConnectionType"] = _c1ControlPanelData.ServiceConnectionType;
                    //App.Current.Properties["Service1Url"] = _c1ControlPanelData.Service1Url;
                    if(_controlPanelDataDownloaded)
                    {
                        _toSaveJsonData = Encoding.UTF8.GetString(dataArg.DownloadedData);
                    }
                    EditionList = new ObservableCollection<Edition>(_c1ControlPanelData.Editions
                        .Where(ed => ed?.ShowInTrial == true && ed.InstallationType!= "Common"));
                    CommonEdition =_c1ControlPanelData.Editions.First(ed => ed.InstallationType == "Common") ;
                    _fallbackFolders = _c1ControlPanelData.FallBackFolders;
                    foreach (var ed in EditionList)
                    {
                        if(ed.InstallationStatus.InstallationState==InstallationStates.IsOlderVersionInstalled)
                        {
                            ed.IsChecked = false;
                            ed.InstallationStatus.InstallationState = InstallationStates.NotInstalled;
                        }
                        ed.PropertyChanged += Ed_PropertyChanged;
                    }
                }

            }
            catch (Exception ex)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                {
                    var errorWindow = new ErrorWindow(string.Format(App.Current.Resources["ErrDeserTxt"].ToString(), "Products", ex.Message));
                    errorWindow.Show();
                    this.Close();
                }));
            }
            finally
            {
                System.Threading.Thread.Sleep(1000);
                GettingData = false;
            }

        }

        private void Ed_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IsChecked")
            {
                IsEditionChecked = !IsEditionChecked;
            }
            if (e.PropertyName == "IsRepairChecked")
            {
                IsEditionChecked = !IsEditionChecked;
            }
        }

        /// <summary>
        /// handles proceed button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            
           ///shows error message if any instances of visual studio is open
           var isVSClosed= CommonOps.IsVSClosed();
           if(!isVSClosed)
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
                ErrorMessage = string.Format(App.
                    Current.Resources["c1WinOpenErrorText"].ToString(), str);
                ShowError = true;
                return;
            }

            ///shows error if any msi is running
            if (!CommonOps.IsMsiExecFree(new TimeSpan(0, 1, 0)))
            {
                ErrorMessage= App.Current.Resources["MsiOpenErrorText"].ToString();
                ShowError = true;
                return;
            }
            InstallUninstallProgress = true;
            VsOps.PopulateVsDirectories();
            foreach (var edition in EditionList)
            {
                bool isInstalledOrOlder = edition.InstallationStatus.InstallationState == InstallationStates.IsInstalled ||
                             edition.InstallationStatus.InstallationState == InstallationStates.IsOlderVersionInstalled;
                bool isNotInstalled = edition.InstallationStatus.InstallationState == InstallationStates.NotInstalled;

                if ((isInstalledOrOlder && (!edition.IsChecked || edition.IsRepairChecked)) ||
        (isNotInstalled && edition.IsChecked))
                {
                    _updateVersionCount++;
                    _updateCompletedCount = 0;
                    IsCloseButtonEnabled = false;
                    edition.IsUpdating = true;
                    SetDocumentsFolderInRegistry();
                    actionControl.SetEditionCompletedHandling();
                    Task.Factory.StartNew(() => edition.PerformAction(true));

                }

            }
        }

        /// <summary>
        /// fixing https://grapecity.atlassian.net/browse/C1-7317
        /// </summary>
        void SetDocumentsFolderInRegistry()
        {
            try
            {
                var samplesFolder = SystemIO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), 
                    "ComponentOne Samples");
                if (!Directory.Exists(samplesFolder)) Directory.CreateDirectory(samplesFolder);
                samplesFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var rtStr = RegistryOps.CheckIf64() ? @"SOFTWARE\Wow6432Node\ComponentOne"
: @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr,true);
                if(reg==null)
                {
                    rtStr = RegistryOps.CheckIf64() ? @"SOFTWARE\Wow6432Node"
   : @"SOFTWARE";
                    reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                    reg.CreateSubKey("ComponentOne");
                    rtStr = RegistryOps.CheckIf64() ? @"SOFTWARE\Wow6432Node\ComponentOne"
: @"SOFTWARE\ComponentOne";
                    reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                }
                reg.SetValue("DOCUMENTS", samplesFolder);

            }
            catch { }
        }
        /// <summary>
        /// opens the full version window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenFullVersionButton_Click(object sender, RoutedEventArgs e)
        {
            foreach(var edition in _c1ControlPanelData.Editions)
            {
                edition.RePopulateInstalledVersion();
            }
            var fullVersionWindow = new FullVersionWindow(_controlPanelDataHash, _c1liveDataHash,_c1ControlPanelData,
                _controlPanelDataDownloaded,true);
            fullVersionWindow.Show();
            this.Close();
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

        /// <summary>
        /// closes the popup for the 
        /// installation progress
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void actionControl_CloseButtonClicked(object sender, EventArgs e)
        {
            InstallUninstallProgress = false;
            IsEditionChecked = false;
            foreach(var edition in EditionList)
            {
                edition.IsUpdating = false;
            }
            
        }

        /// <summary>
        /// tracking when the editions 
        /// have been installed/uninstalled
        /// to progress with the common actions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void actionControl_OperationCompleted(object sender, EventArgs e)
        {
            _updateCompletedCount++;
            if (_updateVersionCount != _updateCompletedCount) return;

            if (EditionList.All(ed => ed.IsAborted))
            {
                IsCloseButtonEnabled = true;
                return;
            }
            Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
            {
                commonActionControl.SetDataContextHandling(CommonEdition);
            }));
            InstallUninstallProgress = false;
            InstallCommonFiles = true;
            CommonEdition.IsChecked = true;
            var installedSkuList = EditionList
     .Where(edition => edition.InstallationStatus.InstallationState == InstallationStates.IsInstalled
                    || edition.InstallationStatus.InstallationState == InstallationStates.IsOlderVersionInstalled)
     .Select(edition => edition.SKU)
     .ToList();
             CommonEdition.OperationCompleted += CommonEdition_OperationCompleted;

            Task.Factory.StartNew(() =>
            {
                if(EditionList.Any(ed=>ed.IsSuccessFullyInstalled))
                {
                    CommonEdition.PerformAction(true,installedSkuList);
                    return;
                }
                InstallUninstallProgress = true;
                ShowError = false;
                InstallCommonFiles = false;
                IsCloseButtonEnabled = true;
                Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() =>
                {
                    FlashWindow.Flash(this);

                }));
            });
            
        }

        private void CommonEdition_OperationCompleted(object sender, EventArgs e)
        {
            _updateVersionCount = _updateCompletedCount = 0;
            var operationArg = (OperationArg)e;
            if(operationArg.Success)
            {
                RegistryOps.AddFirstTimeViewed();
                CommonOps.PerformCommonInstallationActivities(_fallbackFolders,_toSaveJsonData);
                InstallCommonFiles = false;
                ShowUpdateVS = true;
                CommonOps.UpdateVisualStudioConfiguration();
                ShowUpdateVS = false;
                InstallUninstallProgress = true;
                ShowError = false;
            }
            else
            {
                ErrorMessage = string.Format(App.Current.Resources["ErrorInstCommonTxt"].ToString(),
                RegistryOps.GetDownLoadFolderFromRegistry() + @"\Common.log");
                InstallCommonFiles = false;
                InstallUninstallProgress = true;
                ShowError = true;

            }
            IsCloseButtonEnabled = true;
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() =>
            {
                FlashWindow.Flash(this);

            }));
           

        }

        private void UpdatingVSControl_CloseClicked(object sender, EventArgs e)
        {
            InstallCommonFiles = false;
            InstallUninstallProgress = true;
            ShowUpdateVS = false;
            IsCloseButtonEnabled = true;
        }

        private void CustomButton_ButtonClicked(object sender, EventArgs e)
        {
            var arg = (ButtonClickedEventArgs)e;
            switch(arg.ButtonType)
            {
                case "ViewLog":
                    {
                        if(arg.ButtonIndex== 1)
                        {
                            InstallUninstallProgress = true;
                            ViewLog = false;
                        }
                        if (arg.ButtonIndex == 2)
                        {
                            try
                            {

                            }
                            catch { }
                            //InstallUninstallProgress = true;
                            //ViewLog = false;
                        }
                        break;
                    }
            }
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
                catch
                {

                }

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
                        this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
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
            if (e.Delta != 0)
            {
                c1ScrollViewer.ScrollToVerticalOffset(c1ScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }












        #endregion

       
    }
}
