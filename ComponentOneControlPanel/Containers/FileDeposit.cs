using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class FileDeposit
    {
        #region ***events
        public event EventHandler StateProgressed;
        public event EventHandler DownloadCompleted;
        public event EventHandler LogGenerated;
        #endregion

        #region ***vars
        DownloadedDataArg _downloadDataArg;
        public string Base { get; set; }
        public string Path { get; set; }
        public List<DepositedFile> Files { get; set; }
        bool _abort = false;
        Log _operationLog;
        #endregion

        #region ***methods
        /// <summary>
        /// downloads files
        /// </summary>
        /// <param name="progresseventHandler"></param>
        /// <param name="downloadFolder"></param>
        public void DownloadFiles(
            Action<DownloadFileArg> progresseventHandler,
            string downloadFolder,
            List<string> installOptions
        )
        {
            if (Files == null || Files?.Count == 0)
                return;
            foreach (var file in Files)
            {
                if (file == null)
                    return;
                if (_abort)
                {
                    break;
                }
                file.DownloadCompleted += File_DownloadCompleted;
                if (file.Tags?.Count > 0 && installOptions != null)
                {
                    bool areAllOptionsNotSelected = file.Tags.Any(item =>
                        !installOptions.Contains(item)
                    );
                    if (areAllOptionsNotSelected)
                    {
                        StateProgressed?.Invoke(this, EventArgs.Empty);
                        continue;
                    }
                }
                file.DownloadFile(progresseventHandler, downloadFolder);
                file.LogGenerated += (sender, e) => LogGenerated(this, e);
                if (_downloadDataArg.DownloadAborted || _downloadDataArg.DownloadError)
                {
                    DownloadCompleted?.Invoke(this, _downloadDataArg);
                    return;
                }
            }
        }

        /// <summary>
        /// tracks when the download is completed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void File_DownloadCompleted(object sender, EventArgs e)
        {
            StateProgressed?.Invoke(this, EventArgs.Empty);
            _downloadDataArg = (DownloadedDataArg)e;
        }

        /// <summary>
        /// copies the downloaded file to the
        /// relevant directory
        /// </summary>
        public void DepositFile(string downloadFolder)
        {
            if (Files == null || Files?.Count == 0)
                return;
            foreach (var file in Files)
            {
                if (file == null)
                    return;
                var bse = DirectoryOps.DecodeBaseDirectory(Base);
                if (string.IsNullOrEmpty(bse))
                    return;
                if (!Directory.Exists(bse))
                    return;
                var path = SystemIO.Path.Combine(bse, Path);
                var depositableFile = SystemIO.Path.Combine(downloadFolder, file.ExtractVal);
                var depositFile = SystemIO.Path.Combine(path, RemoveLastExtension(file.ExtractVal));
                _operationLog = new Log
                {
                    LogText = $"Writing file {depositableFile}",
                    StartTime = DateTime.Now,
                };
                try
                {
                    File.Copy(depositableFile, depositFile, true);
                    EndLog(true);
                }
                catch (Exception ex)
                {
                    EndLog(false, ex.Message);
                }

                StateProgressed?.Invoke(this, EventArgs.Empty);
            }
        }

        void EndLog(bool result, string errorMsg = "")
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(this, new LogEventArgs { OperationLog = _operationLog });
        }

        /// <summary>
        /// removes the last extension of the file
        /// for eg:-C1BulbChanger.AddIn.2013
        /// will become C1BulbChanger.AddIn
        /// this is made because the name of
        /// the addin files of lightswitch for
        /// vs 2012 and vs 2013 are the same
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        static string RemoveLastExtension(string filename)
        {
            string directory = SystemIO.Path.GetDirectoryName(filename);
            string filenameWithoutExtension = SystemIO.Path.GetFileNameWithoutExtension(filename);
            return SystemIO.Path.Combine(directory, filenameWithoutExtension);
        }
        #endregion
    }
}
