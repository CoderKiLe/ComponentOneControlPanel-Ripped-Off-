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
    /// Interaction logic for SuccessControlWithShadow.xaml
    /// </summary>
    public partial class SuccessControlWithShadow : UserControl
    {
        public event EventHandler CloseButtonClicked;

        public SuccessControlWithShadow()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseButtonClicked?.Invoke(this, EventArgs.Empty);
        }
       
    }
}
