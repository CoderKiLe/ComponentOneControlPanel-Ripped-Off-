using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using SystemIO = System.IO;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// representation of the toolbox item
    /// file path
    /// </summary>
    public class ToolBoxItemPath
    {
        public event EventHandler LogGenerated;
        public string Base { get; set; }
        public string Path { get; set; }
        Log _operationLog;

        /// <summary>
        /// writes the toolbox entries
        /// to a file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        internal bool InstallToolBoxItems(string file, string content)
        {
            try
            {
                var bse = DirectoryOps.DecodeBaseDirectory(Base);
                if (!Directory.Exists(bse) || string.IsNullOrEmpty(bse))
                    return true;
                var path = SystemIO.Path.Combine(bse, Path);
                if (!Directory.Exists(path))
                    return true;
                path = SystemIO.Path.Combine(path, file);
                _operationLog = new Log { LogText = $"Creating toolbox file {path}" };
                File.WriteAllText(path, content, Encoding.UTF8);
                EndLog(true);
                return true;
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result, string error = "")
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = error;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
        }
    }
}
