using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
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

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for UninstallWindow.xaml
    /// </summary>
    public partial class UninstallWindow : Window, INotifyPropertyChanged
    {
        #region ***vars
        string _controlPanelDataHash;
        string _c1LiveDataHash;
        ObservableCollection<Edition> _editionList = new ObservableCollection<Edition>();
        bool _installUninstallProgress = false;
        string _errorMessage;
        bool _showError = false;
        bool _viewLog = false;
        bool _installCommon = false;
        bool _isAborted = false;
        bool _isSuccess = false;
        bool _showUpdateVS = false;
        int _commonActionProgress;
        string _commonActionText;
        bool _isCloseButtonEnabled = true;
        ObservableCollection<Log> _operationLogs = new ObservableCollection<Log>();
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region ***properties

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
                if (value != _showUpdateVS)
                {
                    _showUpdateVS = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowUpdateVS)));
                }
            }
        }
        /// <summary>
        /// this property is needed
        /// for the customized C1Progressbar
        /// </summary>
        public bool IsSuccess
        {
            get { return _isSuccess; }
            set
            {
                if (value != _isSuccess)
                {
                    _isSuccess = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSuccess)));
                }
            }
        }
        /// <summary>
        /// this property is needed
        /// for the customized C1Progressbar
        /// </summary>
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
        /// <summary>
        /// displays the progress of common uninstallation
        /// </summary>
        public string CommonActionText
        {
            get { return _commonActionText; }
            set
            {
                if (value != _commonActionText)
                {
                    _commonActionText = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CommonActionText)));
                }
            }
        }

        /// <summary>
        /// displays the progress of common uninstallation
        /// </summary>
        public int ActionProgress
        {
            get { return _commonActionProgress; }
            set
            {
                if (value != _commonActionProgress)
                {
                    _commonActionProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActionProgress)));
                }
            }
        }
        /// <summary>
        /// The operation logs
        /// </summary>
        public ObservableCollection<Log> OperationLogs
        {
            get { return _operationLogs; }
            set
            {
                if (value != _operationLogs)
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

        /// <summary>
        /// displays the error message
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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EditionList)));
                }
            }
        }

        /// <summary>
        /// sets when the progress starts
        /// </summary>
        public bool InstallUninstallProgress
        {
            get { return _installUninstallProgress; }
            set
            {
                if (value != _installUninstallProgress)
                {
                    _installUninstallProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InstallUninstallProgress)));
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
        public UninstallWindow(string controlPanelDataHash,
            string c1LiveDataHash)
        {
            InitializeComponent();
            this.DataContext = this;
            ThemeApplicator.OfficeTheme.Apply(this);
        }

        

        #region ***WindowHandling
        /// <summary>
        /// maximize/minimize etc buttons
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
                        if(IsSuccess)
                        {
                            try
                            {
                                Process.Start(App.Current.Resources["UninstallSurveyLink"].ToString());
                            }
                            catch { }
                        }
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
        /// allows dragging of window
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
        /// handles the modify button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>


        #endregion

        
        ///handles modify button
        private void ModifyButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = new Window();
            if ((bool)App.Current.Properties["IsTrial"])
            {
                window = new TrialWindow(_controlPanelDataHash, _c1LiveDataHash);
            }
            else
            {
                window = new FullVersionWindow(_controlPanelDataHash,_c1LiveDataHash);
            }
            window.Show();
            this.Close();
        }

        /// <summary>
        /// handles uninstall button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UninstallButton_Click(object sender, RoutedEventArgs e)
        {
            ControlPanelData c1ControlPanelData = new ControlPanelData();
            IsCloseButtonEnabled = false;
            ///tries to get data from saved file
            ///if not then gets from embedded resource
            try
            {
                var localFile = App.Current.Resources["LocalProdJson"].ToString();
                if (!File.Exists(localFile)) throw new Exception();
                if (File.Exists(localFile))
                {
                    c1ControlPanelData = JsonConvert.DeserializeObject<ControlPanelData>(CryptOps.Decrypt(Encoding.UTF8.GetString(File.ReadAllBytes(localFile))));
                    
                }
            }
            catch
            {
                c1ControlPanelData= JsonConvert.DeserializeObject<ControlPanelData>(GetDataFromResource());
            }

            ///populates the edition list
            try
            {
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
                    ErrorMessage = string.Format(App.
                        Current.Resources["c1WinOpenErrorText"].ToString(), str);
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

                VsOps.PopulateVsDirectories();
                EditionList= new ObservableCollection<Edition>(c1ControlPanelData.Editions
    .Where(ed => ed.InstallationType != "Common" &&
                 (ed.InstallationStatus.InstallationState == InstallationStates.IsInstalled ||
                  ed.InstallationStatus.InstallationState == InstallationStates.IsOlderVersionInstalled))
    .ToList());
                
                InstallUninstallProgress = true;
                if(EditionList?.Count>0)
                {
                    foreach (var edition in EditionList)
                    {
                        edition.IsChecked = false;
                        edition.IsUpdating = true;
                        edition.OperationCompleted += Edition_OperationCompleted;
                        Task.Factory.StartNew(() => edition.PerformAction(false));
                    }
                }
               else
                {
                    Task.Factory.StartNew(() =>
                    {
                        InstallCommonFiles = true;
                        if (!CommonOps.PerformCommonUninstallationActivities(OnProgressChanged, out string errMsg))
                        {
                            
                            InstallCommonFiles = false;
                            ErrorMessage = errMsg;
                            ShowError = true;
                            return;
                        }
                        CommonOps.InstallLoggerTask(false);
                        InstallCommonFiles = false;
                        InstallUninstallProgress = false;
                        ShowUpdateVS = true;
                        CommonOps.UpdateVisualStudioConfiguration();
                        ShowUpdateVS = false;
                        IsSuccess = true;
                        IsCloseButtonEnabled = true;
                        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() =>
                        {
                            FlashWindow.Flash(this);

                        }));
                    });
                   
                }
               
            }
            catch
            {

            }
        }

        /// <summary>
        /// fires when an edition has completed uninstallation
        /// will perform the common uninstall actions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Edition_OperationCompleted(object sender, EventArgs e)
        {
            if (EditionList.Any(ed => ed.InstallationStatus.InstallationState == InstallationStates.IsInstalled
            || ed.InstallationStatus.InstallationState == InstallationStates.IsOlderVersionInstalled))
            {
                IsCloseButtonEnabled = true;
                return;
            }
            InstallCommonFiles = true;
            if (!CommonOps.PerformCommonUninstallationActivities(OnProgressChanged, out string errMsg))
            {
                CommonOps.InstallLoggerTask(false);
                InstallCommonFiles = false;
                ErrorMessage = errMsg;
                ShowError = true;
                IsCloseButtonEnabled = true;
                return;
            }
            InstallCommonFiles = false;
            InstallUninstallProgress = false;
            ShowUpdateVS = true;
            CommonOps.UpdateVisualStudioConfiguration();
            ShowUpdateVS = false;
            IsSuccess = true;
            IsCloseButtonEnabled = true;
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() =>
            {
                FlashWindow.Flash(this);

            }));
        }

        /// <summary>
        /// handles the viewing of logs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InstallActionControl_ViewLogClicked(object sender, EventArgs e)
        {
            InstallUninstallProgress = false;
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
            foreach (var edition in EditionList)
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
    

        }

        /// <summary>
        /// gets the C1ControlPanel.json from
        /// embedded resource
        /// </summary>
        string GetDataFromResource()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string resourceName = "C1.Tools.ComponentOneControlPanel.files.c1ControlPanelEN.json";
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        return reader.ReadToEnd();
                        
                    }
                }
               
            }
            return string.Empty;
        }

        /// <summary>
        /// hides the error message
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ErrorControl_CloseButtonClicked(object sender, EventArgs e)
        {
            ShowError = false;
            InstallUninstallProgress = false;
            IsCloseButtonEnabled = true;
        }

        private void ViewLogButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tag = ((Button)sender).Tag;
                OperationLogs =new ObservableCollection<Log> (((Log)tag).SubLogs);
                OperationLogs.FirstOrDefault().SavedPath = ((Log)tag).SavedPath;
                InstallUninstallProgress = false;
                ViewLog = true;
            }
            catch { }
        }

        private void LogViewerControl_CloseButtonClicked(object sender, EventArgs e)
        {
            InstallUninstallProgress = true;
            ViewLog = false;
        }

        protected virtual void OnProgressChanged(MessageArgWithPercent e)
        {
            CommonActionText = e.Message;
            if (e.Percentage > 100)
            {
                ActionProgress = 100;
                return;
            }
            if (e.Percentage == ActionProgress) return;
            ActionProgress = e.Percentage;
        }

        private void UpdatingVSControl_CloseClicked(object sender, EventArgs e)
        {
            ShowUpdateVS = false;
            IsSuccess = true;
            IsCloseButtonEnabled = true;
        }
    }
}
