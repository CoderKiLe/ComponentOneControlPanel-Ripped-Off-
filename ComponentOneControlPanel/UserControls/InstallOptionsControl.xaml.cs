using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for InstallOptionsControl.xaml
    /// </summary>
    public partial class InstallOptionsControl : UserControl
    {
        public static readonly DependencyProperty CommonInstalls =
            DependencyProperty.Register("CommonInstallItems", typeof(ObservableCollection<string>), typeof(InstallOptionsControl),
                new PropertyMetadata(new ObservableCollection<string>()));

        public static readonly DependencyProperty ActionableEditions =
            DependencyProperty.Register("Editions", typeof(ObservableCollection<Edition>), typeof(InstallOptionsControl),
                new PropertyMetadata(new ObservableCollection<Edition>()));
        public ObservableCollection<string> CommonInstallItems
        {
            get { return (ObservableCollection<string>)GetValue(CommonInstalls); }
            set { SetValue(CommonInstalls, value); }
        }

        public ObservableCollection<Edition> Editions
        {
            get { return (ObservableCollection<Edition>)GetValue(ActionableEditions); }
            set { SetValue(ActionableEditions, value); }
        }
        public InstallOptionsControl()
        {
            InitializeComponent();
        }

        private void C1TreeView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                c1ScrollViewer.ScrollToVerticalOffset(c1ScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }
    }
}
