using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class InstallationDirectory
    {
        public event EventHandler DownloadCompleted;
        public event EventHandler StateProgressed;
        public event EventHandler LogGenerated;
        public event EventHandler ExtractionCompleted;
        public string Base { get; set; }
        public string Path { get; set; }
        public List<Extract> Extracts { get; set; }
        public List<string> InstallSKUs { get; set; }
        public List<string> InstallCondition { get; set; }
        Extract _currentExtract;
        DownloadedDataArg _downloadDataArg;
        bool _abort = false;
        Log _operationLog;

        /// <summary>
        /// deletes a directory
        /// if it does not have any files
        /// </summary>
        internal void RemoveEmptyDirectories()
        {
            try
            {
                var installationDirectory = DirectoryOps.DecodeBaseDirectory(Base);
                if (string.IsNullOrEmpty(installationDirectory))
                    return;
                installationDirectory = SystemIO.Path.Combine(installationDirectory, Path);
                if (!SystemIO.Path.IsPathRooted(installationDirectory))
                    return;
                if (
                    Directory
                        .GetFiles(installationDirectory, "*.*", SearchOption.AllDirectories)
                        ?.Count() == 0
                )
                {
                    _operationLog = new Log
                    {
                        LogText = $"Removing directory {installationDirectory}",
                        StartTime = DateTime.Now,
                    };
                    DirectoryOps.DeleteDirectory(installationDirectory);
                    EndLog(true);
                }
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// creates the directory
        /// to which files are to be extracted
        /// </summary>
        /// <returns></returns>
        internal bool CreateDirectory()
        {
            var installationDirectory = DirectoryOps.DecodeBaseDirectory(Base);
            if (string.IsNullOrEmpty(installationDirectory))
                return true;
            installationDirectory = SystemIO.Path.Combine(installationDirectory, Path);
            if (!SystemIO.Path.IsPathRooted(installationDirectory))
                return true;
            _operationLog = new Log
            {
                LogText = $"Creating directory {installationDirectory}",
                StartTime = DateTime.Now,
            };
            try
            {
                if (!Directory.Exists(installationDirectory))
                    Directory.CreateDirectory(installationDirectory);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
            EndLog(true, string.Empty);
            return true;
        }

        /// <summary>
        /// downloads the required files
        /// </summary>
        internal void DownloadFiles(
            Action<DownloadFileArg> progresseventHandler,
            string downloadFolder,
            List<string> installOptions
        )
        {
            if (Extracts == null)
                return;
            _abort = false;
            _downloadDataArg = new DownloadedDataArg();
            _downloadDataArg.DownloadAborted = false;
            _downloadDataArg.DownloadError = false;
            if (InstallCondition?.Count() > 0)
            {
                foreach (var item in InstallCondition)
                {
                    if (!CheckInstallCondition(item))
                    {
                        StateProgressed?.Invoke(this, EventArgs.Empty);
                        return;
                    }
                }
            }
            foreach (var extract in Extracts)
            {
                if (extract == null)
                    continue;
                _currentExtract = extract;
                if (_abort)
                {
                    break;
                }
                if (extract.Tags?.Count > 0 && installOptions != null)
                {
                    bool areAllOptionsNotSelected = extract.Tags.Any(item =>
                        !installOptions.Contains(item)
                    );
                    if (areAllOptionsNotSelected)
                    {
                        StateProgressed?.Invoke(this, EventArgs.Empty);
                        continue;
                    }
                }
                extract.DownloadCompleted += Extract_DownloadCompleted;
                extract.LogGenerated += (sender, e) => LogGenerated(this, e);
                extract.DownloadFile(progresseventHandler, downloadFolder);
                if (_downloadDataArg.DownloadAborted || _downloadDataArg.DownloadError)
                {
                    DownloadCompleted?.Invoke(this, _downloadDataArg);
                    return;
                }
            }
        }

        /// <summary>
        /// Unzipping the .7z files using 7z.exe
        /// </summary>
        /// <param name="progresseventHandler"></param>
        /// <param name="downloadFolder"></param>
        internal bool ExtractFiles(
            Action<DownloadFileArg> progresseventHandler,
            string downloadFolder,
            List<string> installOptions
        )
        {
            if (Extracts == null)
            {
                Extract_ExtractionCompleted(null, null);
                return true;
            }
            var installationDirectory = DirectoryOps.DecodeBaseDirectory(Base);
            if (string.IsNullOrEmpty(installationDirectory))
            {
                Extract_ExtractionCompleted(null, null);
                return true;
            }
            installationDirectory = SystemIO.Path.Combine(installationDirectory, Path);
            if (!SystemIO.Path.IsPathRooted(installationDirectory))
            {
                Extract_ExtractionCompleted(null, null);
                return true;
            }
            if (InstallCondition?.Count() > 0)
            {
                foreach (var item in InstallCondition)
                {
                    if (!CheckInstallCondition(item))
                    {
                        Extract_ExtractionCompleted(null, null);
                        return true;
                    }
                }
            }
            foreach (var extract in Extracts)
            {
                if (extract == null)
                    continue;
                if (extract.Tags?.Count > 0 && installOptions != null)
                {
                    bool areAllOptionsNotSelected = extract.Tags.Any(item =>
                        !installOptions.Contains(item)
                    );
                    if (areAllOptionsNotSelected)
                    {
                        Extract_ExtractionCompleted(null, null);
                        continue;
                    }
                }
                extract.LogGenerated += (sender, e) => LogGenerated(this, e);
                extract.ExtractionCompleted += Extract_ExtractionCompleted;
                if (!extract.ExtractFile(downloadFolder, installationDirectory))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// capturing when the 7z file has been extracted
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Extract_ExtractionCompleted(object sender, EventArgs e)
        {
            StateProgressed?.Invoke(this, EventArgs.Empty);
            ExtractionCompleted?.Invoke(this, EventArgs.Empty);
        }

        private void Extract_DownloadCompleted(object sender, EventArgs e)
        {
            StateProgressed?.Invoke(this, EventArgs.Empty);
            _downloadDataArg = (DownloadedDataArg)e;
        }

        internal void Abort()
        {
            _abort = true;
            _currentExtract?.StopDownload();
        }

        void EndLog(bool result, string error = "")
        {
            try
            {
                _operationLog.EndTime = DateTime.Now;
                _operationLog.Result = result;
                _operationLog.Error = error;
                var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
                _operationLog.TotalTime =
                    $"{timeTaken.Minutes}m:{timeTaken.Seconds}s:{timeTaken.Milliseconds}ms";
                LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
            }
            catch { }
        }

        /// <summary>
        /// checks whether the file needs to be downloaded
        /// and unzipped
        /// based on InstallCondition property of the directory
        /// </summary>
        bool CheckInstallCondition(string condition)
        {
            bool positiveResult = false;
            switch (condition)
            {
                case "AreSamplesInstalled":
                {
                    try
                    {
                        var samplesDirectory = SystemIO.Path.Combine(
                            RegistryOps.GetMyDocumentsFromRegistry(),
                            "ComponentOne Samples"
                        );
                        positiveResult =
                            Directory
                                .GetFiles(samplesDirectory, "*.*proj", SearchOption.AllDirectories)
                                ?.Count() > 0;
                        return positiveResult;
                    }
                    catch { }
                    break;
                }
                case "IsLoggable":
                {
                    try
                    {
                        positiveResult = RegistryOps.GetLoggingFromRegistry(false);
                        return positiveResult;
                    }
                    catch { }
                    break;
                }
            }
            return positiveResult;
        }
    }
}
