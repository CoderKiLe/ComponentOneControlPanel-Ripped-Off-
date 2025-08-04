using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for InternetCheckWindow.xaml
    /// </summary>
    public partial class InternetCheckWindow : Window, INotifyPropertyChanged
    {
        #region ***events
        public event PropertyChangedEventHandler PropertyChanged; 
        #endregion

        #region *** vars
        bool _isChecking = true;
        bool _notonInternet = false;
        ObservableCollection<string> _checkUrls = new ObservableCollection<string>();
        bool _isCloseButtonEnabled = true;
        #endregion

        #region ***Properties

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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCloseButtonEnabled)));
                }
            }
        }

        /// <summary>
        /// needed for databinding
        /// </summary>
        public ObservableCollection<string> CheckUrls
        {
            get { return _checkUrls; }
            set
            {
                if (value != _checkUrls)
                {
                    _checkUrls = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CheckUrls"));
                }
            }
        }
        public bool IsNotOnInterNet
        {
            get { return _notonInternet; }
            set
            {
                if (value != _notonInternet)
                {
                    _notonInternet = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsNotOnInterNet"));
                }
            }
        }
        public bool IsChecking
        {
            get { return _isChecking; }
            set
            {
                if (value != _isChecking)
                {
                    _isChecking = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsChecking"));
                }
            }
        }
        #endregion

        #region ***Ctor
        public InternetCheckWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += InternetCheckWindow_Loaded;
        }
        #endregion

        #region *** methods
        /// <summary>
        /// checks if the app can connect to all the required urls
        /// else throws an error message
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void InternetCheckWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var isStagging = (bool)App.Current.Properties["Stagging"];

            //var fetchurl = !string.IsNullOrEmpty(Properties.Settings.Default.ProductJsonLink) 
            //    ? Properties.Settings.Default.ProductJsonLink 
            //    : App.Current.Resources["ProdJsonLink"].ToString();
            var fetchurl = isStagging
                ? App.Current.Resources["StaggingJsonLink"].ToString()
                : (!string.IsNullOrEmpty(Properties.Settings.Default.ProductJsonLink) 
                    ? Properties.Settings.Default.ProductJsonLink 
                    : App.Current.Resources["ProdJsonLink"].ToString());
            
            CheckUrls.Add(fetchurl);

            fetchurl = !string.IsNullOrEmpty(Properties.Settings.Default.CheckUpdateLink) 
                ? Properties.Settings.Default.CheckUpdateLink 
                : App.Current.Resources["chkUpdtLnk"].ToString();
            CheckUrls.Add(fetchurl);
#if EN
            fetchurl = !string.IsNullOrEmpty(Properties.Settings.Default.UpdateJsonLink) ?
                Properties.Settings.Default.UpdateJsonLink : App.Current.Resources["UpdateJsonLink"].ToString();
            CheckUrls.Add(fetchurl);
#endif
            await Task.Factory.StartNew(() =>
             {
                 var webOps = new WebOps();
                 int disconnectedFromInternet = 0;
                 Parallel.ForEach(CheckUrls, (url, state) =>
                 {
                     if (!webOps.CheckIfLinksLive(url))
                     {
                         Interlocked.CompareExchange(ref disconnectedFromInternet, 1, 0);
                         state.Stop();
                     }

                 });
                 IsNotOnInterNet = disconnectedFromInternet == 0 ? false : true;
                 IsChecking = false;
                 if (!IsNotOnInterNet)
                 {
                     Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, new Action(() =>
                     {
                         var updateCheckerWindow = new UpdateCheckerWindow();
                         updateCheckerWindow.Show();
                         this.Close();

                     }));

                 }
                

             });
        } 
        #endregion

        #region ***WindowHandling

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
                        this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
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
                catch
                {

                }

            }
        }




        #endregion

        #region click events
        private void OfflineInstallerLinkButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["offlineInstallerLink"].ToString());
        }

        private void OpenLinkButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(((Button)sender).Content.ToString());
            }
            catch { }
        } 
        #endregion
    }
}
