using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Controls;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for UpdateCheckerWindow.xaml
    /// </summary>
    public partial class UpdateCheckerWindow : Window, INotifyPropertyChanged
    {
        #region ***eventsdecalaration
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region *** vars
        bool _checkingProgress = true;
        int _intProgress = 0;
        string _downloadProgressText;
        bool _isCloseButtonEnabled = true;
        bool _isAborted = false;
        #endregion

        #region *** properties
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
        /// property displaying the download progress % as string
        /// </summary>
        public string DownloadProgressText
        {
            get { return _downloadProgressText; }
            set
            {
                if (value != _downloadProgressText)
                {
                    _downloadProgressText = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs("DownloadProgressText")
                    );
                }
            }
        }

        /// <summary>
        /// property to display the spinner while checking whether to update
        /// the exe to the latest one avilable on the server or not
        /// </summary>
        public bool CheckingProgress
        {
            get { return _checkingProgress; }
            set
            {
                if (value != _checkingProgress)
                {
                    _checkingProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CheckingProgress"));
                }
            }
        }

        /// <summary>
        /// property to display the downloadprogress % in the progressbar
        /// </summary>
        public int DownloadProgress
        {
            get { return _intProgress; }
            set
            {
                if (value != _intProgress)
                {
                    _intProgress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DownloadProgress"));
                }
            }
        }
        #endregion

        #region *** ctor
        public UpdateCheckerWindow()
        {
            InitializeComponent();
            System.Drawing.Image img;
            img = Properties.Resources.spinner;
            progControl.AnimatedBitmap = (System.Drawing.Bitmap)img;
            this.DataContext = this;
            ThemeApplicator.OfficeTheme.Apply(this);
            this.Loaded += UpdateCheckerWindow_Loaded;
        }
        #endregion

        #region *** events
        /// <summary>
        /// checks if there is a later version of the tool than the running one
        /// if it is present then download it
        /// and replace the running instance with it.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void UpdateCheckerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await Task.Factory.StartNew(() =>
            {
                var assemblyLocation = Assembly.GetExecutingAssembly().Location;
                string controlPanelDataHash = string.Empty;
                string c1LiveDataHash = string.Empty;
                string newVersion = string.Empty;
                try
                {
                    var webOps = new WebOps();
                    string latestUrl;
                    if (
                        webOps.CheckIfUpdatable(
                            CommonOps.GetShaHash(assemblyLocation),
                            FileVersionInfo.GetVersionInfo(assemblyLocation).FileVersion,
                            out latestUrl,
                            out controlPanelDataHash,
                            out c1LiveDataHash,
                            out newVersion
                        )
                    )
                    {
                        CheckingProgress = false;
                        DownloadProgress = 1;
                        var downloadFolder = GetDownloadFolder();
                        ExtractResources(downloadFolder);
                        StartDownload(
                            latestUrl,
                            downloadFolder,
                            assemblyLocation,
                            controlPanelDataHash,
                            c1LiveDataHash
                        );
                    }
                    else
                    {
                        OpenMainWindow(controlPanelDataHash, c1LiveDataHash);
                    }
                }
                catch
                {
                    OpenMainWindow(controlPanelDataHash, c1LiveDataHash);
                }
                CheckingProgress = false;
            });
        }

        private void Client_DownloadProgressChanged(
            object sender,
            System.Net.DownloadProgressChangedEventArgs e
        )
        {
            DownloadProgress = e.ProgressPercentage;
            DownloadProgressText =
                $"{App.Current.Resources["dnLtPnTxt"].ToString()} {DownloadProgress} %";
        }

        private void Client_DownloadFileCompleted(
            object sender,
            AsyncCompletedEventArgs e,
            string downloadFolder,
            string assembly,
            string controlPanelDataHash,
            string c1LiveDataHash
        )
        {
            if (e.Error == null)
            {
                StartUpdaterProcess(downloadFolder, assembly);
                ShutdownApplication();
            }
            else
            {
                IsAborted = true;
                OpenMainWindow(controlPanelDataHash, c1LiveDataHash);
            }
        }
        #endregion

        #region ***methods
        /// <summary>
        /// extracting required resources to folder
        /// </summary>
        /// <param name="downloadFolder"></param>
        void ExtractResources(string downloadFolder)
        {
            var svnZipper = SystemIO.Path.Combine(downloadFolder, "GC7z.exe");
            File.WriteAllBytes(svnZipper, Properties.Resources._7za);

            var updater = SystemIO.Path.Combine(downloadFolder, "ComponentOneToolsUpdater.exe");
            File.WriteAllBytes(updater, Properties.Resources.MesciusToolsUpdater);
        }

        /// <summary>
        /// gets folder to download/extract files
        /// </summary>
        /// <returns></returns>
        string GetDownloadFolder()
        {
            var downloadFolder = RegistryOps.GetDownLoadFolderFromRegistry();
            downloadFolder = SystemIO.Path.Combine(downloadFolder, Guid.NewGuid().ToString());
            Directory.CreateDirectory(downloadFolder);
            return downloadFolder;
        }

        /// <summary>
        /// download the latest version to folder
        /// </summary>
        /// <param name="latestUrl"></param>
        /// <param name="downloadFolder"></param>
        /// <param name="assemblyLocation"></param>
        void StartDownload(
            string latestUrl,
            string downloadFolder,
            string assemblyLocation,
            string controlPanelDataHash,
            string c1LiveDataHash
        )
        {
            var downloadPath = SystemIO.Path.Combine(
                downloadFolder,
                new Uri(latestUrl).Segments.Last()
            );

            using (var client = new C1WebClient())
            {
                client.DownloadFileCompleted += (sndr, ev) =>
                    Client_DownloadFileCompleted(
                        sndr,
                        ev,
                        downloadFolder,
                        assemblyLocation,
                        controlPanelDataHash,
                        c1LiveDataHash
                    );
                client.DownloadProgressChanged += Client_DownloadProgressChanged;
                client.DownloadFileAsync(new Uri(latestUrl), downloadPath);
            }
        }

        /// <summary>
        /// close the application so that
        /// the latest one can be run
        /// </summary>
        private void ShutdownApplication()
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    Application.Current.Shutdown();
                    Environment.Exit(0);
                })
            );
        }

        /// <summary>
        /// open the main window for operations
        /// </summary>
        private void OpenMainWindow(string controlPanelDataHash, string c1LiveDataHash)
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    if (App.Current.Properties["Uninstall"] != null)
                    {
                        var uninstallWindow = new UninstallWindow(
                            controlPanelDataHash,
                            c1LiveDataHash
                        );
                        uninstallWindow.Show();
                        this.Close();
                        return;
                    }
                    Window displayWindow = new Window();

                    if ((bool)App.Current.Properties["IsTrial"])
                    {
                        displayWindow = new TrialWindow(controlPanelDataHash, c1LiveDataHash);
                    }
                    else
                    {
#if EN
                        //if(RegistryOps.IsLoginRequired(out string customerId,out string companyName))
                        //{
                        //    displayWindow = new LoginWindow(controlPanelDataHash, c1LiveDataHash);
                        //}
                        //else
                        //{
                        //    displayWindow = new FullVersionWindow(controlPanelDataHash, c1LiveDataHash);
                        //}
                        displayWindow = new FullVersionWindow(controlPanelDataHash, c1LiveDataHash);

#else
                        displayWindow = new FullVersionWindow(controlPanelDataHash, c1LiveDataHash);
#endif
                    }

                    displayWindow.Show();
                    this.Close();
                })
            );
        }

        /// <summary>
        /// updates the latest version of the C1ControlPanel
        /// in the preexisting directory
        /// </summary>
        /// <param name="downloadFolder"></param>
        /// <param name="assembly"></param>
        private void StartUpdaterProcess(string downloadFolder, string assembly)
        {
            var process = new Process();
            var uninstall = App.Current.Properties["Uninstall"] != null ? "-u" : "";
            var stInfoArgs = string.Format(
                "-f\"{0}\" -x\"{1}\" -e\"{2}\"",
                downloadFolder,
                SystemIO.Path.GetDirectoryName(assembly),
                SystemIO.Path.GetFileName(assembly)
            );

            var startInfo = new ProcessStartInfo
            {
                FileName = SystemIO.Path.Combine(downloadFolder, "ComponentOneToolsUpdater.exe"),
                Arguments = stInfoArgs,
                Verb = "runas",
            };

            process.StartInfo = startInfo;
            bool started = process.Start();

            if(started){
            
            }else {
            
            }

        }
        #endregion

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

        #endregion
    }
}
