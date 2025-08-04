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
    /// Interaction logic for WindowFooter.xaml
    /// </summary>
    public partial class WindowFooter : UserControl
    {
        public WindowFooter()
        {
            InitializeComponent();
        }
        private void ContactUsButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["ContactUsLink"].ToString());
        }
    }
}
