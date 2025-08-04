using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for WindowsHeaderWithSettings.xaml
    /// </summary>
    public partial class WindowsHeaderWithSettings : UserControl
    {
        internal event EventHandler ActionButtonClicked;
        internal event EventHandler SettingsButtonClicked;
        internal event EventHandler UserButtonClicked;

        public static readonly DependencyProperty ClosedButtonEnabled =
            DependencyProperty.Register("ClosedButtonEnabled", typeof(bool), typeof(WindowsHeaderWithSettings),
                new PropertyMetadata(false));

        public static readonly DependencyProperty SettingsButtonEnabled =
           DependencyProperty.Register("IsSettingsButtonEnabled", typeof(bool), typeof(WindowsHeaderWithSettings),
               new PropertyMetadata(false));

        public static readonly DependencyProperty GettingDatad =
           DependencyProperty.Register("GettingData", typeof(bool), typeof(WindowsHeaderWithSettings),
               new PropertyMetadata(false));

        public static readonly DependencyProperty AcceptSettingsChangedd =
           DependencyProperty.Register("AcceptSettingsChanged", typeof(bool), typeof(WindowsHeaderWithSettings),
               new PropertyMetadata(false));

        public static readonly DependencyProperty CustomerNamed =
           DependencyProperty.Register("CustomerName", typeof(string), typeof(WindowsHeaderWithSettings),
               new PropertyMetadata(String.Empty));

        /// <summary>
        /// name of the logged in customer 
        /// </summary>
        public string CustomerName
        {
            get { return GetValue(CustomerNamed).ToString(); }
            set { SetValue(CustomerNamed, value); }
        }


        /// <summary>
        /// temporary property to update 
        /// the visibility of the settings button
        /// after user has accepted the settings.
        /// </summary>
        public bool AcceptSettingsChanged
        {
            get { return (bool)GetValue(AcceptSettingsChangedd); }
            set { SetValue(AcceptSettingsChangedd, value); }
        }

        /// <summary>
        /// sets when the close button is enabled
        /// </summary>
        public bool GettingData
        {
            get { return (bool)GetValue(GettingDatad); }
            set { SetValue(GettingDatad, value); }
        }
        /// <summary>
        /// sets when the close button is enabled
        /// </summary>
        public bool IsCloseButtonEnabled
        {
            get { return (bool)GetValue(ClosedButtonEnabled); }
            set { SetValue(ClosedButtonEnabled, value); }
        }

        /// <summary>
        /// sets when the settings button is enabled
        /// </summary>
        public bool IsSettingsButtonEnabled
        {
            get { return (bool)GetValue(SettingsButtonEnabled); }
            set { SetValue(SettingsButtonEnabled, value); }
        }
        public WindowsHeaderWithSettings()
        {
            InitializeComponent();
        }

        private void WindowStateChangeButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType = HeaderButtonTypes.Maximize });
        }

        private void WindowMinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType = HeaderButtonTypes.Minimize });
        }

        private void WindowCloseButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType = HeaderButtonTypes.Close });
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsButtonClicked?.Invoke(this,EventArgs.Empty);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(App.Current.Resources["HelpLink"].ToString());
            }
            catch
            {

            }
        }

        private void UserButton_Click(object sender, RoutedEventArgs e)
        {
            UserButtonClicked?.Invoke(this,EventArgs.Empty);

        }
    }
}
