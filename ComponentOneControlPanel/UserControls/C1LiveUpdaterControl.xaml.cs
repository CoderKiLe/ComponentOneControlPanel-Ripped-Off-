using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Policy;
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

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for C1LiveUpdaterControl.xaml
    /// </summary>
    public partial class C1LiveUpdaterControl : UserControl,INotifyPropertyChanged
    {
        #region ***vars

        string _headerText;
        int _actionProgress;
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler CloseDisplay;
        Downloader _downLoader = new Downloader();
        bool _isAborted = false;
        bool _isSuccess = false;
        bool _isError = false;
        bool _displayAbort = true;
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
                if(_displayAbort != value)
                {
                    _displayAbort = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(DisplayAbort)));
                }
            }
        }
        public bool IsError
        {
            get { return _isError; }
            set
            {
                if (value != _isError)
                {
                    _isError = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsError)));
                }
            }
        }

        public bool IsSuccess
        {
            get { return _isSuccess; }
            set
            {
                if(value!=_isSuccess)
                {
                    _isSuccess = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsSuccess)));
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
                if(value!=_isAborted)
                {
                    _isAborted = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsAborted)));
                }
            }
        }
        public int ActionProgress
        {
           get { return _actionProgress; }
           set
            {
                if(value!=_actionProgress)
                {
                    _actionProgress= value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(ActionProgress)));
                }
            }
        }
        /// <summary>
        /// the text to be displayed on top
        /// </summary>
        public string HeaderText
        {
            get { return _headerText; }
            set
            {
                if (value != _headerText)
                {
                    _headerText = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderText)));
                }
            }
        } 
        #endregion
        public C1LiveUpdaterControl()
        {
            InitializeComponent();
            mainGrid.DataContext = this;
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
          
        }
        public void DownloadZip(DownloadFileLiveArg fileArg)
        {
            HeaderText = string.Format(App.Current.Resources["downloadingFileToStr"].ToString(),
                System.IO.Path.GetFileName(fileArg.LocalFileName));
            StartDownload(fileArg);
        }

        /// <summary>
        /// downloads the file
        /// using downloader class
        /// </summary>
        void StartDownload(DownloadFileLiveArg fileArg)
        {
            try
            {
                IsError = IsSuccess = false;
                ActionProgress = 0;
                DisplayAbort = true;
                _downLoader = new Downloader();
                _downLoader.DownloadCancelled = false;
                _downLoader.Download(fileArg.Url, ProgressHandler, null, out byte[] downloadedData);
                if (downloadedData == null || downloadedData.Length == 0)
                {
                    throw new Exception();
                }
                DisplayAbort = false;
                File.WriteAllBytes(fileArg.LocalFileName,downloadedData);
                IsError = false;
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                IsError = true;
                IsSuccess = false;
            }
            

        }
        void ProgressHandler(long bytesRead, long totalBytes, object userData)
        {
            ActionProgress = Convert.ToInt32((Convert.ToDouble(bytesRead) / Convert.ToDouble(totalBytes)) * 100);


        }

        private void SuccessControl_CloseButtonClicked(object sender, EventArgs e)
        {
            IsError = false;
            IsSuccess = false;
            CloseDisplay?.Invoke(this,EventArgs.Empty);
        }

        private void AbortButton_Click(object sender, RoutedEventArgs e)
        {
            _downLoader.DownloadCancelled = true;
            _downLoader.Stop();
            SuccessControl_CloseButtonClicked(null,null);
        }
    }
}
