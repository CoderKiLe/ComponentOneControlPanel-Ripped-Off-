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
    /// Interaction logic for WindowHeader.xaml
    /// </summary>
    public partial class WindowHeader : UserControl
    {
        internal event EventHandler ActionButtonClicked;

        public static readonly DependencyProperty ClosedButtonEnabled =
            DependencyProperty.Register("ClosedButtonEnabled", typeof(bool), typeof(WindowHeader),
                new PropertyMetadata(false));

        /// <summary>
        /// sets when the close button is enabled
        /// </summary>
        public bool IsCloseButtonEnabled
        {
            get { return (bool)GetValue(ClosedButtonEnabled); }
            set { SetValue(ClosedButtonEnabled, value); }
        }
        public WindowHeader()
        {
            InitializeComponent();
        }
        private void WindowStateChangeButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType = HeaderButtonTypes.Maximize });
        }

        private void WindowMinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType=HeaderButtonTypes.Minimize });
        }

        private void WindowCloseButton_Click(object sender, RoutedEventArgs e)
        {
            ActionButtonClicked?.Invoke(this, new HeaderButtonClickArg { ButtonType = HeaderButtonTypes.Close });
        }
    }
}
