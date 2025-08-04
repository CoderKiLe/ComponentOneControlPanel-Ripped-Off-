using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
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
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for MutexErrorWindow.xaml
    /// </summary>
    public partial class ErrorWindow : Window,INotifyPropertyChanged
    {
        #region ***vars
        public string _errorMessage;
        bool _isCloseButtonEnabled = true;
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region *** Properties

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
        /// Display error message
        /// </summary>
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                if (value != _errorMessage)
                {
                    _errorMessage = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ErrorMessage"));
                }
            }
        } 
        #endregion

        #region *** ctor
        public ErrorWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            ErrorMessage = App.Current.Resources["MutexErrorText"].ToString();
        }

        public ErrorWindow(string errorMessage)
        {
            InitializeComponent();
            this.DataContext = this;
            ErrorMessage = errorMessage;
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
                        WindowCloseButton_Click(null,null);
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

        private void WindowCloseButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
            Environment.Exit(0);
        }

        // handling dragging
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

       
    }
}
