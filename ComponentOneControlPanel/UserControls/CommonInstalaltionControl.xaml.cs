using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Threading;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for CommonInstalaltionControl.xaml
    /// </summary>
    public partial class CommonInstalaltionControl : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public static readonly DependencyProperty ActionProgresss =
            DependencyProperty.Register("ActionProgress", typeof(int), typeof(CommonInstalaltionControl),
                new PropertyMetadata(0,OnValueChanged));

        public static readonly DependencyProperty ToolTippp =
            DependencyProperty.Register("ToolTipp", typeof(string), typeof(CommonInstalaltionControl),
                new PropertyMetadata(string.Empty));

        string _headerText;
      
        public int ActionProgress
        {
            get { return (int)GetValue(ActionProgresss); }
            set { SetValue(ActionProgresss, value); }
        }

        public string ToolTipp
        {
            get { return GetValue(ToolTippp).ToString(); }
            set { SetValue(ToolTippp, value); }
        }

        /// <summary>
        /// displays what should be displayed on top
        /// </summary>
        public string HeaderText
        {
            
            get { return _headerText; }
            set
            {
                if (value !=_headerText)
                {
                    _headerText = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderText)));
                }
            }
        }
        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.NewValue);
        }
        public CommonInstalaltionControl()
        {
            InitializeComponent();
            
        }

        public void SetDataContextHandling(Edition commonEdition)
        {
            commonInstallPanel.DataContext = commonEdition;
            commonEdition.OperationCompleted += CommonEdition_OperationCompleted;
        }

        private void CommonEdition_OperationCompleted(object sender, EventArgs e)
        {
            
        }
    }
}
