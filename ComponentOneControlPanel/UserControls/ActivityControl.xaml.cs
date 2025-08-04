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
    /// Interaction logic for ActivityControl.xaml
    /// </summary>
    public partial class ActivityControl : UserControl
    {
        public static readonly DependencyProperty DisplayActivityy =
            DependencyProperty.Register("DisplayActivity", typeof(Activity), typeof(ActivityControl),
                new PropertyMetadata(new Activity()));
        public Activity DisplayActivity
        {
            get { return (Activity)GetValue(DisplayActivityy); }
            set { SetValue(DisplayActivityy, value); }
        }
        public ActivityControl()
        {
            InitializeComponent();
        }
    }
}
