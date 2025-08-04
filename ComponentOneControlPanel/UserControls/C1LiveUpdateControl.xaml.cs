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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using C1.Tools.ComponentOneControlPanel.Windows;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for C1LiveUpdateControl.xaml
    /// </summary>
    public partial class C1LiveUpdateControl : UserControl, INotifyPropertyChanged
    {
        #region ***vars
        public event EventHandler HideUpdate;
        public event EventHandler DownloadLiveZip;
        public event EventHandler UpdateFailed;
        public event EventHandler UpdateSucceeded;
        public event EventHandler UpdateAborted;
        public event EventHandler UpdateStarted;
        public event EventHandler ViewLogClicked;
        public event PropertyChangedEventHandler PropertyChanged;

        public static readonly DependencyProperty ActionableC1Livee = DependencyProperty.Register(
            "ActionableC1Live",
            typeof(C1LiveSub),
            typeof(C1LiveUpdateControl),
            new PropertyMetadata(new C1LiveSub())
        );

        string _updateTag;
        bool _showUpdateOptions;
        bool _showProgress;
        bool _showMainOptions = true;
        C1LiveVersion _updateableVersion;
        string _changeLog;
        string _readme;
        string _downloadZip;
        string _localDownloadZip;
        string _progressHeaderText;
        int _actionProgress;
        string _actionText;
        string _toolTipp;
        bool _isAborted = false;
        bool _errorUpdate;
        bool _successUpdate;
        bool _displayAbort = true;
        Log _operationLog = new Log();
        #endregion

        #region ***properties

        /// <summary>
        /// determines whether or not to
        /// display the abort button
        /// </summary>
        public bool DisplayAbort
        {
            get { return _displayAbort; }
            set
            {
                if (_displayAbort != value)
                {
                    _displayAbort = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DisplayAbort))
                    );
                }
            }
        }

        /// <summary>
        /// displays success on update
        /// </summary>
        public bool SuccessUpdate
        {
            get { return _successUpdate; }
            set
            {
                if (value != _successUpdate)
                {
                    _successUpdate = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(SuccessUpdate))
                    );
                }
            }
        }

        /// <summary>
        /// log of the operation
        /// to be passed onto display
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

        /// <summary>
        /// displays error on update
        /// </summary>
        public bool ErrorUpdate
        {
            get { return _errorUpdate; }
            set
            {
                if (value != _errorUpdate)
                {
                    _errorUpdate = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ErrorUpdate))
                    );
                }
            }
        }

        /// <summary>
        /// needed to handle the custom style
        /// of the c1 progressbar
        /// </summary>
        public bool IsAborted
        {
            get { return _isAborted; }
            set
            {
                if (value != _isAborted)
                {
                    _isAborted = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAborted)));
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

        /// <summary>
        /// header of the update
        /// </summary>
        public string ProgressHeaderText
        {
            get { return _progressHeaderText; }
            set
            {
                if (value != _progressHeaderText)
                {
                    _progressHeaderText = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ProgressHeaderText))
                    );
                }
            }
        }

        /// <summary>
        /// show the main options
        /// </summary>
        public bool ShowMainOptions
        {
            get { return _showMainOptions; }
            set
            {
                if (value != _showMainOptions)
                {
                    _showMainOptions = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowMainOptions))
                    );
                }
            }
        }

        /// <summary>
        /// displays the progress
        /// of installation
        /// </summary>
        public bool ShowProgress
        {
            get { return _showProgress; }
            set
            {
                if (value != _showProgress)
                {
                    _showProgress = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowProgress))
                    );
                }
            }
        }

        /// <summary>
        /// change log file
        /// </summary>
        public string ChangeLog
        {
            get { return _changeLog; }
            set
            {
                if (value != _changeLog)
                {
                    _changeLog = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ChangeLog)));
                }
            }
        }

        /// <summary>
        /// readme file
        /// </summary>
        public string Readme
        {
            get { return _readme; }
            set
            {
                if (value != _readme)
                {
                    _readme = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Readme)));
                }
            }
        }

        /// <summary>
        /// download zip
        /// </summary>
        public string DownloadZip
        {
            get { return _downloadZip; }
            set
            {
                if (value != _downloadZip)
                {
                    _downloadZip = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(DownloadZip))
                    );
                }
            }
        }

        /// <summary>
        /// the version to update to
        /// </summary>
        public C1LiveVersion UpdateableVersion
        {
            get { return _updateableVersion; }
            set
            {
                if (_updateableVersion != value)
                {
                    _updateableVersion = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(UpdateableVersion))
                    );
                }
            }
        }

        /// <summary>
        /// controls the display of the menu
        /// that shows View ChangeLog/View Readme etc.
        /// </summary>
        public bool ShowUpdateOptions
        {
            get { return _showUpdateOptions; }
            set
            {
                if (value != _showUpdateOptions)
                {
                    _showUpdateOptions = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(ShowUpdateOptions))
                    );
                }
            }
        }

        /// <summary>
        /// determines whether update to
        /// latest version
        /// or to latest licensed version
        /// </summary>
        public string UpdateTag
        {
            get { return _updateTag; }
            set
            {
                if (value != _updateTag)
                {
                    _updateTag = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UpdateTag)));
                }
            }
        }
        public C1LiveSub ActionableC1Live
        {
            get { return (C1LiveSub)GetValue(ActionableC1Livee); }
            set { SetValue(ActionableC1Livee, value); }
        }
        #endregion

        #region ***ctor
        public C1LiveUpdateControl()
        {
            InitializeComponent();
            liveoptMainPanel.DataContext =
                liveBrdrSubOptions.DataContext =
                InstallPanel.DataContext =
                    this;
        }
        #endregion

        #region ***methods
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ShowProgress)
                return;
            if (ErrorUpdate || SuccessUpdate)
                return;
            ShowUpdateOptions = false;
            ShowMainOptions = true;
            ShowProgress = false;
            HideUpdate?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateTag = ((Button)sender).Tag.ToString();
            switch (UpdateTag)
            {
                case "0":
                {
                    UpdateableVersion = ActionableC1Live.Versions.FirstOrDefault(v =>
                        v.Version == ActionableC1Live.AvailableUpdate
                    );
                    break;
                }
                case "1":
                {
                    UpdateableVersion = ActionableC1Live.Versions.FirstOrDefault(v =>
                        v.Version == ActionableC1Live.AvailableLicenseUpdate
                    );
                    if (UpdateableVersion == null)
                    {
                        UpdateableVersion = ActionableC1Live.Versions.FirstOrDefault(v =>
                            v.Version == ActionableC1Live.AvailableUpdate
                        );
                    }
                    break;
                }
            }
            ChangeLog = UpdateableVersion.ChangeLog == null ? null : UpdateableVersion.ChangeLog;
            Readme = UpdateableVersion.ReadMe == null ? null : UpdateableVersion.ReadMe;
            DownloadZip = UpdateableVersion.DownloadZip;
            ShowUpdateOptions = true;
            ShowMainOptions = false;
            ShowProgress = false;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ShowUpdateOptions = false;
            ShowMainOptions = true;
            ShowProgress = false;
            ErrorUpdate = SuccessUpdate = false;
        }

        private void LaunchButton_Click(object sender, RoutedEventArgs e)
        {
            var tag = ((Button)sender).Tag.ToString();
            switch (tag)
            {
                case "0":
                {
                    Process.Start(ChangeLog);
                    break;
                }

                case "1":
                {
                    Process.Start(Readme);
                    break;
                }

                case "2":
                {
                    bool hasAdminPermission = FullVersionWindow.IsRunningAsAdministrator();
                    if (hasAdminPermission)
                    {
                        ShowUpdateOptions = false;
                        ErrorUpdate = false;
                        DisplayAbort = true;
                        ///shows error message if any instances of visual studio is open
                        var isVSClosed = CommonOps.IsVSClosed();
                        if (!isVSClosed)
                        {
                            versionsCombo.SelectedIndex = -1;
                            UpdateFailed?.Invoke(
                                this,
                                new MessageArg
                                {
                                    Message = App.Current.Resources["VsOpenErrorText"].ToString(),
                                }
                            );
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
                            var errorMessage = string.Format(
                                App.Current.Resources["c1WinOpenErrorText"].ToString(),
                                str
                            );
                            UpdateableVersion = ActionableC1Live.Versions.FirstOrDefault();
                            versionsCombo.SelectedIndex = -1;
                            UpdateFailed?.Invoke(this, new MessageArg { Message = errorMessage });
                            return;
                        }

                        VsOps.PopulateVsDirectories();
                        ShowProgress = true;
                        UpdateStarted?.Invoke(this, EventArgs.Empty);
                        ProgressHeaderText = string.Format(
                            App.Current.Resources["updatingLiveStr"].ToString(),
                            ActionableC1Live.Name,
                            UpdateableVersion.Version
                        );
                        ActionableC1Live.OperationCompleted += ActionableC1Live_OperationCompleted;
                        ActionableC1Live.DownloadCompleted += ActionableC1Live_DownloadCompleted;
                        ActionableC1Live.Update(
                            OnDownloadProgressChanged,
                            OnProgressTextChanged,
                            GetDownloadFolder(),
                            UpdateableVersion.Version
                        );
                    } else{
                        UpdateAborted?.Invoke(this, new AdminPermissionEventArgs("Required admin permission", 001));
                    }

                        break;
                }

                case "3":
                {
                    var dialog = new System.Windows.Forms.FolderBrowserDialog();
                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        _localDownloadZip = dialog.SelectedPath;
                        _localDownloadZip = System.IO.Path.Combine(
                            _localDownloadZip,
                            new Uri(DownloadZip).Segments.Last()
                        );
                        ShowMainOptions = true;
                        ShowUpdateOptions = false;
                        DownloadLiveZip?.Invoke(
                            this,
                            new DownloadFileLiveArg
                            {
                                Url = DownloadZip,
                                LocalFileName = _localDownloadZip,
                            }
                        );
                    }
                    break;
                }
            }
        }

        private void ActionableC1Live_DownloadCompleted(object sender, EventArgs e)
        {
            DisplayAbort = false;
        }

        private void AbortButton_Click(object sender, RoutedEventArgs e)
        {
            ActionableC1Live.Abort();
        }

        private void ActionableC1Live_OperationCompleted(object sender, EventArgs e)
        {
            var arg = (OperationArg)e;
            OperationLog = arg.OperationLog;
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    if (arg.Aborted)
                    {
                        ShowProgress = false;
                        versionsCombo.SelectedIndex = -1;
                        ActionProgress = 0;
                        Border_MouseLeftButtonDown(null, null);
                        UpdateAborted?.Invoke(this, EventArgs.Empty);
                        return;
                    }
                    ShowProgress = false;
                    ShowMainOptions = false;
                    ShowUpdateOptions = false;
                    versionsCombo.SelectedIndex = -1;
                    ErrorUpdate = !arg.Success;
                    SuccessUpdate = arg.Success;
                    ActionProgress = 0;
                    if (arg.Success)
                    {
                        UpdateSucceeded?.Invoke(this, arg);
                    }
                })
            );
        }

        private void C1ComboBox_SelectedItemChanged(
            object sender,
            WPF.PropertyChangedEventArgs<object> e
        )
        {
            UpdateableVersion = e.NewValue as C1LiveVersion;
            if (UpdateableVersion == null)
                return;
            ChangeLog = UpdateableVersion.ChangeLog == null ? null : UpdateableVersion.ChangeLog;
            Readme = UpdateableVersion.ReadMe == null ? null : UpdateableVersion.ReadMe;
            DownloadZip = UpdateableVersion.DownloadZip;
            ShowUpdateOptions = true;
            ShowMainOptions = false;
        }

        string GetDownloadFolder()
        {
            var downloadFolder = RegistryOps.GetDownLoadFolderFromRegistry();
            downloadFolder = System.IO.Path.Combine(downloadFolder, Guid.NewGuid().ToString());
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
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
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
                })
            );
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            ShowProgress = false;
            ShowMainOptions = true;
            ShowUpdateOptions = false;
            ErrorUpdate = false;
            SuccessUpdate = false;
            HideUpdate?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// updates the text associated with the progess
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnProgressTextChanged(MessageArg e)
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    ActionText = e.Message;
                })
            );
        }

        /// <summary>
        /// view log
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ViewLogButton_Click(object sender, RoutedEventArgs e)
        {
            ViewLogClicked?.Invoke(this, new LogEventArgs { OperationLog = OperationLog });
        }

        #endregion
    }
}

class AdminPermissionEventArgs : EventArgs{
    public string Message { get; set; }
    public int errorCode { get; set; }

    public AdminPermissionEventArgs(string message, int errorCode)
    {
        Message = message;
        this.errorCode = errorCode;
    }
}
