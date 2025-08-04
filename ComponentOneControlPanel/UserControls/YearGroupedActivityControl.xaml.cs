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
    /// Interaction logic for YearGroupedActivityControl.xaml
    /// </summary>
    public partial class YearGroupedActivityControl : UserControl
    {
        public static readonly DependencyProperty DisplayActivityy =
           DependencyProperty.Register("DisplayActivity", typeof(YearGroupedActivity), typeof(YearGroupedActivityControl),
               new PropertyMetadata(new YearGroupedActivity()));
        public YearGroupedActivity DisplayActivity
        {
            get { return (YearGroupedActivity)GetValue(DisplayActivityy); }
            set { SetValue(DisplayActivityy, value); }
        }
        public YearGroupedActivityControl()
        {
            InitializeComponent();
        }
    }
}
