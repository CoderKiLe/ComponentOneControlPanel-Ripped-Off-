using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Markup;
using C1.Tools.ComponentOneControlPanel.Controls;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class Extract
    {
        private Action<DownloadFileArg> _downloadProgressChangedHandler;
        public event EventHandler DownloadCompleted;
        public event EventHandler ExtractionCompleted;
        public event EventHandler LogGenerated;
        Downloader _downLoader = new Downloader();
        private string _downloadFolder;
        bool _downloadAborted;
        public string Url { get; set; }
        public string ExtractVal { get; set; }
        public List<string> Tags { get; set; }
        public List<ProductCondition> ProductConditions { get; set; }
        Log _operationLog;

        /// <summary>
        /// Extracting the 7z file
        /// </summary>
        internal bool ExtractFile(string downloadFolder, string extractPath)
        {
            try
            {
                if (ProductConditions != null)
                {
                    foreach (var productCondition in ProductConditions)
                    {
                        productCondition.InstallationState = RegistryOps.GetInstalledVersion(
                            productCondition.Product,
                            productCondition.Version
                        );
                    }
                    if (
                        !ProductConditions.Any(p =>
                            p.InstallationState.InstallationState == InstallationStates.IsInstalled
                        )
                    )
                    {
                        DownloadCompleted?.Invoke(
                            this,
                            new DownloadedDataArg { DownloadError = false }
                        );
                        return true;
                    }
                }
                _operationLog = new Log
                {
                    LogText = $"Unzipping file to {extractPath}",
                    StartTime = DateTime.Now,
                };
                var unZipper = Path.Combine(downloadFolder, "7za.exe");
                if (!File.Exists(unZipper))
                    File.WriteAllBytes(unZipper, Properties.Resources._7za);
                var extractableFile = Path.Combine(downloadFolder, ExtractVal);
                if (!File.Exists(extractableFile))
                    throw new Exception("Could not find file " + extractableFile);
                string args = $"x \"{extractableFile}\" -o\"{extractPath}\" -aoa";
                var processInfo = new ProcessStartInfo(unZipper, args)
                {
                    CreateNoWindow = !Properties.Settings.Default.DisplayUnZip,
                    WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden,
                };
                using (Process process = Process.Start(processInfo))
                {
                    process.WaitForExit();
                }
                var success =
                    Directory.GetFiles(extractPath, "*.*", SearchOption.AllDirectories).Count() > 0;
                if (!success)
                {
                    throw new Exception();
                }
                if (Path.GetExtension(extractableFile).ToLower() == ".vsix")
                {
                    FileOps.FormatVsixFilesAndDirectories(extractPath);
                    FileOps.SetInstallByMsiTrue(extractPath);
                }
                EndLog(true);
                ExtractionCompleted?.Invoke(this, new OperationArg { Success = true });
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                ExtractionCompleted?.Invoke(this, new OperationArg { Success = false });
                return false;
            }
            return true;
        }

        /// <summary>
        /// handles the download
        /// </summary>
        /// <param name="progresseventHandler"></param>
        /// <param name="downloadFolder"></param>
        internal void DownloadFile(
            Action<DownloadFileArg> progresseventHandler,
            string downloadFolder
        )
        {
            if (ProductConditions != null)
            {
                foreach (var productCondition in ProductConditions)
                {
                    productCondition.InstallationState = RegistryOps.GetInstalledVersion(
                        productCondition.Product,
                        productCondition.Version
                    );
                }
                if (
                    !ProductConditions.Any(p =>
                        p.InstallationState.InstallationState == InstallationStates.IsInstalled
                    )
                )
                {
                    DownloadCompleted?.Invoke(
                        this,
                        new DownloadedDataArg { DownloadError = false }
                    );
                    return;
                }
            }

            if (string.IsNullOrEmpty(Url))
            {
                DownloadCompleted?.Invoke(this, new DownloadedDataArg { DownloadError = false });
                return;
            }
            _downloadProgressChangedHandler = progresseventHandler;
            _downloadFolder = downloadFolder;
            _downloadAborted = false;
            StartDownload();
        }

        //download progress
        void ProgressHandler(long bytesRead, long totalBytes, object userData)
        {
            _downloadProgressChangedHandler.Invoke(
                new DownloadFileArg
                {
                    DownloadPercentage = Convert.ToInt32(
                        (Convert.ToDouble(bytesRead) / Convert.ToDouble(totalBytes)) * 100
                    ),
                    FileName = Url,
                }
            );
        }

        /// <summary>
        /// downloads the file
        /// using downloader class
        /// </summary>
        void StartDownload()
        {
            try
            {
                _operationLog = new Log
                {
                    LogText = $"Downloading {Url}",
                    StartTime = DateTime.Now,
                };

                var downloadPath = SystemIO.Path.Combine(_downloadFolder, ExtractVal);
                if (File.Exists(downloadPath))
                {
                    DownloadCompleted?.Invoke(
                        this,
                        new DownloadedDataArg { DownloadError = false }
                    );
                    EndLog(true);
                    return;
                }
                if (
                    !string.IsNullOrEmpty(Properties.Settings.Default.OriginalDownloadLink)
                    && !string.IsNullOrEmpty(Properties.Settings.Default.ReplaceDownloadLink)
                )
                {
                    Url = Url.Replace(
                        Properties.Settings.Default.OriginalDownloadLink,
                        Properties.Settings.Default.ReplaceDownloadLink
                    );
                }
                _downLoader.Download(Url, ProgressHandler, null, out byte[] downloadedData);
                if (_downloadAborted)
                    return;
                if (downloadedData == null || downloadedData.Length == 0)
                {
                    throw new Exception();
                }
                File.WriteAllBytes(downloadPath, downloadedData);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                DownloadCompleted?.Invoke(this, new DownloadedDataArg { DownloadError = true });
                return;
            }
            EndLog(true);
            DownloadCompleted?.Invoke(this, new DownloadedDataArg { DownloadError = false });
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result, string errorMsg = "")
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = errorMsg;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(this, new LogEventArgs { OperationLog = _operationLog });
        }

        /// <summary>
        /// handling abort
        /// </summary>
        internal void StopDownload()
        {
            _downloadAborted = true;
            _downLoader.Stop();
            DownloadCompleted?.Invoke(
                this,
                new DownloadedDataArg { DownloadError = false, DownloadAborted = true }
            );
        }
    }
}
