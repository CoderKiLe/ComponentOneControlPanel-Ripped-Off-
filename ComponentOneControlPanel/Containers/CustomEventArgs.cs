using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// location to download the C1live file
    /// </summary>
    public class DownloadFileLiveArg : EventArgs
    {
        internal string Url { get; set; }
        internal int DownloadPercentage { get; set; }
        internal string LocalFileName { get; set; }
    }

    /// <summary>
    /// container for the update object
    /// that needs to be updated
    /// </summary>
    internal class UpdateC1LiveEventArgs : EventArgs
    {
        internal C1LiveSub UpdateLive { get; set; }
    }

    /// <summary>
    /// used in different custom events
    /// raised by button clicks
    /// </summary>
    internal class ButtonClickedEventArgs : EventArgs
    {
        internal string ButtonType { get; set; }
        internal int ButtonIndex { get; set; }
    }

    internal class LogEventArgs : EventArgs
    {
        internal Log OperationLog { get; set; }
    }

    /// <summary>
    /// used to pass around messages
    /// </summary>
    public class MessageArg : EventArgs
    {
        public string Message { get; set; }
    }

    /// <summary>
    /// used to pass around messages
    /// </summary>
    public class MessageArgWithPercent : EventArgs
    {
        public string Message { get; set; }
        public int Percentage { get; set; }
    }

    internal class HeaderButtonClickArg : EventArgs
    {
        internal HeaderButtonTypes ButtonType { get; set; }
    }

    /// <summary>
    /// container for downloaded bytes to be moved around the program
    /// </summary>
    public class DownloadedDataArg : EventArgs
    {
        public byte[] DownloadedData { get; set; }
        internal bool DownloadError { get; set; }
        internal string DownloadErrorMessage { get; set; }
        internal bool IsJson { get; set; }
        internal string FileName { get; set; }
        internal bool DownloadAborted { get; set; }
    }

    /// <summary>
    /// for the progress bar
    /// </summary>
    public class ProgressArg : EventArgs
    {
        internal int Progress { get; set; }
        internal string Message { get; set; }
    }

    /// <summary>
    /// container for download files
    /// </summary>
    public class DownloadFileArg : EventArgs
    {
        internal string FileName { get; set; }
        internal int DownloadPercentage { get; set; }
    }

    /// <summary>
    /// Arg to send messages whether the operation
    /// was success or failure
    /// </summary>
    public class OperationArg : EventArgs
    {
        internal bool Success { get; set; }
        internal bool Aborted { get; set; }
        internal Log OperationLog { get; set; }
        internal Activity OperationActivity { get; set; }
    }

    public class MessageArgWithResult : EventArgs
    {
        public string Message { get; set; }
        public bool Result { get; set; }
    }
}
