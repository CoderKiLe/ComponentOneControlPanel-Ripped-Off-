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
    /// Interaction logic for AppsContainer.xaml
    /// </summary>
    public partial class AppsContainer : UserControl
    {
        public static readonly DependencyProperty ActionableC1Apps =
            DependencyProperty.Register("C1Apps", typeof(ObservableCollection<C1App>), typeof(AppsContainer),
                new PropertyMetadata(new ObservableCollection<C1App>()));

        #region ***Properties
        public ObservableCollection<C1App> C1Apps
        {
            get { return (ObservableCollection<C1App>)GetValue(ActionableC1Apps); }
            set { SetValue(ActionableC1Apps, value); }
        } 
        #endregion
        public AppsContainer()
        {
            InitializeComponent();
        }

    }
}
