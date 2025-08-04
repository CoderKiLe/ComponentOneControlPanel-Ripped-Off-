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
    /// Interaction logic for DisplayEULAControl.xaml
    /// </summary>
    public partial class DisplayEULAControl : UserControl
    {
        public event EventHandler EulaClosed;
        public event EventHandler EulaAccepted;
        public DisplayEULAControl()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            EulaClosed?.Invoke(this,EventArgs.Empty);
        }

        private void AcceptLicenseButton_Click(object sender, RoutedEventArgs e)
        {
            EulaAccepted?.Invoke(this,EventArgs.Empty);
        }
    }
}
