using C1.Tools.ComponentOneControlPanel.Containers;
using C1.WPF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for LogViewerControl.xaml
    /// </summary>
    public partial class LogViewerControl : UserControl
    {
        public static readonly DependencyProperty OperationLogProperty =
            DependencyProperty.Register(
                nameof(OperationLogs),
                typeof(ObservableCollection<Log>),
                typeof(LogViewerControl),
                new PropertyMetadata(new ObservableCollection<Log>()));
        public event EventHandler ButtonClicked;

        public ObservableCollection<Log> OperationLogs
        {
            get { return (ObservableCollection<Log>)GetValue(OperationLogProperty); }
            set { SetValue(OperationLogProperty, value); }
        }
        public LogViewerControl()
        {
            InitializeComponent();
        }
       
        /// <summary>
        /// closes the log popup
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ButtonClicked?.Invoke(this, new ButtonClickedEventArgs {
             ButtonIndex=1,
             ButtonType="ViewLog"
            });
        }

        /// <summary>
        /// opens up the log file
        /// from saved location
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ViewFullLogButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(OperationLogs.First().SavedPath);
            }
            catch { }
        }

        /// <summary>
        /// making the scrollviewer scroll on mouse wheel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Log_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                c1ScrollViewer.ScrollToVerticalOffset(c1ScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }
    }
}
