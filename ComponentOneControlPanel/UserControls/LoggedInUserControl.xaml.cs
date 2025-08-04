using C1.Tools.ComponentOneControlPanel.Operations;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for LoggedInUserControl.xaml
    /// </summary>
    public partial class LoggedInUserControl : UserControl
    {
        internal event EventHandler LoggedInUserClosed;
        internal event EventHandler LoggedOut;

        public static readonly DependencyProperty CustomerNamed =
           DependencyProperty.Register("CustomerName", typeof(string), typeof(LoggedInUserControl),
               new PropertyMetadata(String.Empty));

        public static readonly DependencyProperty CustomerCompanyNamed =
           DependencyProperty.Register("CustomerCompanyName", typeof(string), typeof(LoggedInUserControl),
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
        /// name of the logged in customer company name
        /// </summary>
        public string CustomerCompanyName
        {
            get { return GetValue(CustomerCompanyNamed).ToString(); }
            set { SetValue(CustomerCompanyNamed, value); }
        }
        public LoggedInUserControl()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            LoggedInUserClosed?.Invoke(this,EventArgs.Empty);
        }

        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            RegistryOps.RemoveUID();
            LoggedOut?.Invoke(this,EventArgs.Empty);
        }
    }
}
