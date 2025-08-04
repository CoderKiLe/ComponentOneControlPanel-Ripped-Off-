using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class DepositedFile
    {
        public event EventHandler DownloadCompleted;
        public event EventHandler LogGenerated;
        #region ***vars
        private Action<DownloadFileArg> _downloadProgressChangedHandler;
        Downloader _downLoader = new Downloader();
        bool _downloadAborted = false;
        private string _downloadFolder;
        public string Url { get; set; }
        public string ExtractVal { get; set; }
        public List<string> Tags { get; set; }
        Log _operationLog;
        #endregion

        #region ***methods
        /// <summary>
        /// downloads the file
        /// </summary>
        /// <param name="progresseventHandler"></param>
        /// <param name="downloadFolder"></param>
        internal void DownloadFile(
            Action<DownloadFileArg> progresseventHandler,
            string downloadFolder
        )
        {
            if (string.IsNullOrEmpty(Url))
                return;
            _downloadProgressChangedHandler = progresseventHandler;
            _downloadFolder = downloadFolder;
            StartDownload();
        }

        /// <summary>
        /// starts download of the file
        /// </summary>
        void StartDownload()
        {
            try
            {
                var downloadPath = SystemIO.Path.Combine(_downloadFolder, ExtractVal);
                _operationLog = new Log
                {
                    LogText = $"Downloading {Url}",
                    StartTime = DateTime.Now,
                };
                if (File.Exists(downloadPath))
                {
                    DownloadCompleted?.Invoke(
                        this,
                        new DownloadedDataArg { DownloadError = false }
                    );
                    EndLog(true);
                    return;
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
            catch
            {
                DownloadCompleted?.Invoke(this, new DownloadedDataArg { DownloadError = true });
                EndLog(false);
            }

            DownloadCompleted?.Invoke(this, new DownloadedDataArg { DownloadError = false });
            EndLog(true);
        }

        /// <summary>
        /// displays the percentage downloaded
        /// </summary>
        /// <param name="bytesRead"></param>
        /// <param name="totalBytes"></param>
        /// <param name="userData"></param>
        void ProgressHandler(long bytesRead, long totalBytes, object userData)
        {
            _downloadProgressChangedHandler.Invoke(
                new DownloadFileArg
                {
                    DownloadPercentage = Convert.ToInt32(
                        (Convert.ToDouble(bytesRead) / Convert.ToDouble(totalBytes)) * 100
                    ),
                }
            );
        }

        /// <summary>
        /// handles when an abort command is given
        /// by users by clicking the abort button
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

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result)
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(this, new LogEventArgs { OperationLog = _operationLog });
        }
        #endregion
    }
}
