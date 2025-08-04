using System;
using System.Collections.Generic;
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
    /// container for an app/tool
    /// </summary>
    public class C1App : INotifyPropertyChanged
    {
        #region ***vars
        InstallLocation _fetchLocation;
        bool _isInstalled;
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler UpdateStarted;
        public event EventHandler ProgressChanged;
        public event EventHandler ProgressPercentageChanged;
        public event EventHandler OperationCompleted;
        public event EventHandler DownloadCompleted;
        int _currentState = 0;
        int _totalCount = 0;
        int _actionProgress;
        Log _subLog = new Log();
        Log _operationLog = new Log();
        bool _errorDownloadFiles;
        bool _abort;
        string _stateProgressText;
        string _updateText;
        Activity OperationActivity;
        InstallationDirectory _currentDirectory;
        public string Name { get; set; }
        public string HelpLink { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string SHA { get; set; }
        public string Icon { get; set; }
        public string ExeVersion { get; set; }
        public string Exe { get; set; }

        #endregion

        #region ***properties
        public bool IsInstalled
        {
            get { return _isInstalled; }
            set
            {
                if (value != _isInstalled)
                {
                    _isInstalled = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(IsInstalled))
                    );
                }
            }
        }
        public InstallLocation FetchLocation
        {
            get { return _fetchLocation; }
            set
            {
                if (value != _fetchLocation)
                {
                    _fetchLocation = value;
                    try
                    {
                        var exe = Path.Combine(
                            new string[]
                            {
                                DirectoryOps.DecodeBaseDirectory(_fetchLocation.Base),
                                _fetchLocation.Path,
                                _fetchLocation.Exe,
                            }
                        );
                        if (!File.Exists(exe))
                        {
                            IsInstalled = false;
                        }
                        else
                        {
                            IsInstalled = SHA == CommonOps.GetShaHash(exe);
                            if (IsInstalled)
                                Exe = exe;
                        }
                    }
                    catch { }

                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(FetchLocation))
                    );
                }
            }
        }
        public List<InstallationDirectory> Directories { get; set; }
        #endregion


        public void DownloadAndInstall()
        {
            UpdateStarted?.Invoke(
                this,
                new MessageArg
                {
                    Message = string.Format(
                        "{0} {1}",
                        App.Current.Resources["installingTxt"].ToString(),
                        Name
                    ),
                }
            );

            _totalCount = Directories.Sum(directory => directory.Extracts?.Count ?? 0);
            _currentState = 1;
            _errorDownloadFiles = _abort = false;
            _operationLog = new Log();

            var downloadFolder = CommonOps.GetDownloadFolder();

            try
            {
                #region ***download files

                _subLog = new Log { LogText = "Downloading files", StartTime = DateTime.Now };
                _stateProgressText = App.Current.Resources["dwnLoadFlsStr"].ToString();
                foreach (var directory in Directories)
                {
                    if (directory == null)
                        continue;
                    if (_abort || _errorDownloadFiles)
                    {
                        return;
                    }
                    ProgressChanged?.Invoke(
                        this,
                        new MessageArg
                        {
                            Message = string.Format(_stateProgressText, _currentState, _totalCount),
                        }
                    );
                    _currentDirectory = directory;

                    directory.DownloadCompleted -= Directory_DownloadCompleted;
                    directory.StateProgressed -= Directory_StateProgressed;
                    directory.LogGenerated -= (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);

                    directory.DownloadCompleted += Directory_DownloadCompleted;
                    directory.StateProgressed += Directory_StateProgressed;
                    directory.LogGenerated += (sender, e) =>
                        Version_SubLogGenerated(sender, e, _subLog);
                    directory.DownloadFiles(OnDownloadProgressChanged, downloadFolder, null);
                }
                AddSubLog(_subLog);
                DownloadCompleted?.Invoke(this, EventArgs.Empty);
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
                        ProgressChanged?.Invoke(this, new MessageArg { Message = _updateText });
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
                ProgressChanged?.Invoke(this, new MessageArg { Message = _updateText });
                _stateProgressText = App.Current.Resources["UnzpFlText"].ToString();
                _subLog = new Log { LogText = "Extracting files", StartTime = DateTime.Now };

                if (Directories?.Count > 0)
                {
                    foreach (var directory in Directories)
                    {
                        directory.ExtractionCompleted += Progress_HandlerUpdated;
                        if (
                            !directory.ExtractFiles(OnDownloadProgressChanged, downloadFolder, null)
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

                var fetchLoc = FetchLocation;
                FetchLocation = new InstallLocation();
                FetchLocation = fetchLoc;

                _subLog = new Log { LogText = "Launching exe", StartTime = DateTime.Now };
                try
                {
                    Process.Start(Exe);
                }
                catch (Exception ex)
                {
                    _subLog.Result = false;
                    var newLog = new Log
                    {
                        Result = false,
                        LogText = "Could not launch " + fetchLoc.Exe,
                    };
                    _subLog.SubLogs.Add(newLog);
                    _operationLog.SubLogs.Add(_subLog);
                    throw new Exception();
                }

                OperationActivity = new Activity
                {
                    ID = Guid.NewGuid().ToString(),
                    Time = DateTime.UtcNow.Ticks,
                    Type = 1,
                    Version = ExeVersion,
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
            catch
            {
                OperationCompleted?.Invoke(
                    this,
                    new OperationArg
                    {
                        Success = false,
                        OperationLog = _operationLog,
                        OperationActivity = OperationActivity,
                    }
                );
            }
        }

        internal void Abort()
        {
            _abort = true;
            _currentDirectory.Abort();
        }

        private void Progress_HandlerUpdated(object sender, EventArgs e)
        {
            ProgressPercentageChanged?.Invoke(
                this,
                new MessageArgWithPercent
                {
                    Percentage = Convert.ToInt32(
                        (Convert.ToDouble(_currentState) / Convert.ToDouble(_totalCount)) * 100
                    ),
                }
            );
        }

        private void Directory_StateProgressed(object sender, EventArgs e)
        {
            _currentState++;
            if (_currentState > _totalCount)
                return;
            ProgressChanged?.Invoke(
                this,
                new MessageArg
                {
                    Message = string.Format(_stateProgressText, _currentState, _totalCount),
                }
            );
        }

        private void Version_SubLogGenerated(object sender, EventArgs e, Log logElement)
        {
            try
            {
                var opLog = ((LogEventArgs)e).OperationLog;
                if (logElement != null)
                {
                    if (
                        logElement.SubLogs.Any(lg =>
                            lg.LogText == opLog.LogText
                            && lg.StartTime == opLog.StartTime
                            && lg.EndTime == opLog.EndTime
                        )
                    )
                        return;
                    logElement.SubLogs.Add(opLog);
                }
            }
            catch { }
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

        /// <summary>
        /// updates the progressbar with the
        /// downloaded progress
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnDownloadProgressChanged(DownloadFileArg e)
        {
            if (e.DownloadPercentage > 100)
            {
                return;
            }
            if (e.DownloadPercentage == _actionProgress)
                return;
            _actionProgress = e.DownloadPercentage;
            ProgressPercentageChanged?.Invoke(
                this,
                new MessageArgWithPercent { Percentage = _actionProgress }
            );
        }

        /// <summary>
        /// updates the text associated with the progess
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnProgressTextChanged(MessageArg e)
        {
            ProgressChanged?.Invoke(this, e);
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
    }

    public class InstallLocation
    {
        public string Base { get; set; }
        public string Path { get; set; }
        public string Exe { get; set; }
    }
}
