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
    /// Interaction logic for AlertDialog.xaml
    /// </summary>
    public partial class AlertDialog : UserControl
    {
        #region Custom Properties
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            "Title", 
            typeof(string), 
            typeof(AlertDialog), 
            new PropertyMetadata(string.Empty)
        );

        public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
            "Message",
            typeof(string),
            typeof(AlertDialog),
            new PropertyMetadata(string.Empty)
        );

        public static readonly DependencyProperty Button1TextProperty = DependencyProperty.Register(
            "PositiveButtonText",
            typeof(string),
            typeof(AlertDialog),
            new PropertyMetadata(string.Empty)
        );
        
        public static readonly DependencyProperty Button2TextProperty = DependencyProperty.Register(
            "NegativeButtonText",
            typeof(string),
            typeof(AlertDialog),
            new PropertyMetadata(string.Empty)
        );
        #endregion

        #region Events
        public Action PositiveButtonClicked;
        public event RoutedEventHandler NegativeButtonClicked;
        #endregion

        public string Title{
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public string Message
        {
            get { return (string)GetValue(MessageProperty); }
            set { SetValue(MessageProperty, value); }
        }
        
        public string PositiveButtonText
        {
            get { return (string)GetValue(Button1TextProperty); }
            set { SetValue(Button1TextProperty, value); }
        }

        public string NegativeButtonText
        {
            get { return (string)GetValue(Button2TextProperty); }
            set { SetValue(Button2TextProperty, value); }
        }

        public AlertDialog()
        {
            InitializeComponent();
        }

        private void PositiveButton_Click(object sender, RoutedEventArgs e){
            PositiveButtonClicked?.Invoke();
        }

        private void NegativeButton_Click(Object sender, RoutedEventArgs e){
            NegativeButtonClicked?.Invoke(this, e);
        }
    }
}
