using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for AppUpdaterControl.xaml
    /// </summary>
    public partial class AppUpdaterControl : UserControl,INotifyPropertyChanged
    {
        public event EventHandler HideInstall;
        public event EventHandler ViewLog;
        public event EventHandler AbortApp;
        public event PropertyChangedEventHandler PropertyChanged;

        public static readonly DependencyProperty AppUpdateHeaderr =
           DependencyProperty.Register("AppUpdateHeader", typeof(string), typeof(AppUpdaterControl),
               new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty ProgresssString =
           DependencyProperty.Register("AppUpdateProgressString", typeof(string), typeof(AppUpdaterControl),
               new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty UpdatePercentage =
          DependencyProperty.Register("AppUpdatePercent", typeof(int), typeof(AppUpdaterControl),
              new PropertyMetadata(0));

        public static readonly DependencyProperty AppAbortedd =
          DependencyProperty.Register("AppAborted", typeof(bool), typeof(AppUpdaterControl),
              new PropertyMetadata(false));

        public static readonly DependencyProperty AppUpdateErroredd =
          DependencyProperty.Register("AppUpdateErrored", typeof(bool), typeof(AppUpdaterControl),
              new PropertyMetadata(false));

        public static readonly DependencyProperty AppDownloadCompletedd =
         DependencyProperty.Register("AppDownloadCompleted", typeof(bool), typeof(AppUpdaterControl),
             new PropertyMetadata(false));

        bool _isAborted;

        public bool AppDownloadCompleted
        {
            get { return (bool)GetValue(AppDownloadCompletedd); }
            set { SetValue(AppDownloadCompletedd, value); }
        }
        public int AppUpdatePercent
        {
            get { return (int)GetValue(UpdatePercentage); }
            set { SetValue(UpdatePercentage, value); }
        }
        public string AppUpdateHeader
        {
            get { return GetValue(AppUpdateHeaderr).ToString(); }
            set { SetValue(AppUpdateHeaderr, value); }
        }

        public string AppUpdateProgressString
        {
            get { return GetValue(ProgresssString).ToString(); }
            set { SetValue(ProgresssString, value); }
        }

        /// <summary>
        /// needed to handle the custom style
        /// of the c1 progressbar
        /// </summary>
        public bool AppAborted
        {
            get { return (bool)GetValue(AppAbortedd); }
            set { SetValue(AppAbortedd, value); }
        }

        /// <summary>
        /// sets when an app update has errored
        /// </summary>
        public bool AppUpdateErrored
        {
            get { return (bool)GetValue(AppUpdateErroredd); }
            set { SetValue(AppUpdateErroredd, value); }
        }
        public AppUpdaterControl()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void ViewLogButton_Click(object sender, RoutedEventArgs e)
        {
            ViewLog?.Invoke(this,EventArgs.Empty);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            HideInstall?.Invoke(this,EventArgs.Empty);
        }
        private void AbortButton_Click(object sender, RoutedEventArgs e)
        {
            AbortApp?.Invoke(this,EventArgs.Empty);
        }
    }
}
