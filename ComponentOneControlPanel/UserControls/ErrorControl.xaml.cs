using C1.Tools.ComponentOneControlPanel.Containers;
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

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for ErrorControl.xaml
    /// </summary>
    public partial class ErrorControl : UserControl,INotifyPropertyChanged
    {
        public static readonly DependencyProperty ErrorMessageString =
           DependencyProperty.Register("ErrorMessage", typeof(string), typeof(ErrorControl),
               new PropertyMetadata(string.Empty));

        public event EventHandler CloseButtonClicked;
        public event PropertyChangedEventHandler PropertyChanged;

        public string ErrorMessage
        {
            get { return GetValue(ErrorMessageString).ToString(); }
            set { SetValue(ErrorMessageString, value); }
        }
       
        public ErrorControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// closing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseButtonClicked?.Invoke(this,EventArgs.Empty);
        }
    }
}
