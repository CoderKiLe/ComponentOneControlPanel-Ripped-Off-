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
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    public enum CustomMessageBoxButton
    {
        OK,
        OKCancel,
        YesNo,
        YesNoCancel
    }

    public enum CustomMessageBoxImage
    {
        None,
        Information,
        Warning,
        Error,
        Question
    }

    public enum CustomMessageBoxResult
    {
        None,
        OK,
        Cancel,
        Yes,
        No
    }

    public partial class CustomMessageBox : Window
    {
        #region Private properties for data binding
        private string _message;
        private string _title;
        private Visibility _okButtonVisibility = Visibility.Collapsed;
        private Visibility _yesButtonVisibility = Visibility.Collapsed;
        private Visibility _noButtonVisibility = Visibility.Collapsed;
        private Visibility _cancelButtonVisibility = Visibility.Collapsed;
        private DataTemplate _iconTemplate;
        private CustomMessageBoxResult _dialogResult = CustomMessageBoxResult.None;
        #endregion

        #region Public properties
        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        public new string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public Visibility OkButtonVisibility
        {
            get { return _okButtonVisibility; }
            set { _okButtonVisibility = value; }
        }

        public Visibility YesButtonVisibility
        {
            get { return _yesButtonVisibility; }
            set { _yesButtonVisibility = value; }
        }

        public Visibility NoButtonVisibility
        {
            get { return _noButtonVisibility; }
            set { _noButtonVisibility = value; }
        }

        public Visibility CancelButtonVisibility
        {
            get { return _cancelButtonVisibility; }
            set { _cancelButtonVisibility = value; }
        }

        public DataTemplate IconTemplate
        {
            get { return _iconTemplate; }
            set { _iconTemplate = value; }
        }

        public CustomMessageBoxResult MessageBoxResult
        {
            get { return _dialogResult; }
            private set { _dialogResult = value; }
        }
        #endregion

        // Default constructor (private - use static methods)
        private CustomMessageBox()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        #region Click event handlers
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = CustomMessageBoxResult.OK;
            DialogResult = true;
            Close();
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = CustomMessageBoxResult.Yes;
            DialogResult = true;
            Close();
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = CustomMessageBoxResult.No;
            DialogResult = false;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = CustomMessageBoxResult.Cancel;
            DialogResult = null;
            Close();
        }
        #endregion

        // Static helper methods to show the message box
        public static CustomMessageBoxResult Show(string message)
        {
            return Show(message, "Message", CustomMessageBoxButton.OK, CustomMessageBoxImage.None);
        }

        public static CustomMessageBoxResult Show(string message, string title)
        {
            return Show(message, title, CustomMessageBoxButton.OK, CustomMessageBoxImage.None);
        }

        public static CustomMessageBoxResult Show(string message, string title, CustomMessageBoxButton buttons)
        {
            return Show(message, title, buttons, CustomMessageBoxImage.None);
        }

        public static CustomMessageBoxResult Show(string message, string title,
                                                CustomMessageBoxButton buttons,
                                                CustomMessageBoxImage image, Window owner = null)
        {
            CustomMessageBox msgBox = new CustomMessageBox();
            msgBox.Message = message;
            msgBox.Title = title;

            if (owner != null)
                msgBox.Owner = owner;

            // Configure buttons
            switch (buttons)
            {
                case CustomMessageBoxButton.OK:
                    msgBox.OkButtonVisibility = Visibility.Visible;
                    break;
                case CustomMessageBoxButton.OKCancel:
                    msgBox.OkButtonVisibility = Visibility.Visible;
                    msgBox.CancelButtonVisibility = Visibility.Visible;
                    break;
                case CustomMessageBoxButton.YesNo:
                    msgBox.YesButtonVisibility = Visibility.Visible;
                    msgBox.NoButtonVisibility = Visibility.Visible;
                    break;
                case CustomMessageBoxButton.YesNoCancel:
                    msgBox.YesButtonVisibility = Visibility.Visible;
                    msgBox.NoButtonVisibility = Visibility.Visible;
                    msgBox.CancelButtonVisibility = Visibility.Visible;
                    break;
            }

            // Configure icon
            switch (image)
            {
                case CustomMessageBoxImage.Information:
                    msgBox.IconTemplate = msgBox.FindResource("InfoIcon") as DataTemplate;
                    break;
                case CustomMessageBoxImage.Warning:
                    msgBox.IconTemplate = msgBox.FindResource("WarningIcon") as DataTemplate;
                    break;
                case CustomMessageBoxImage.Error:
                    msgBox.IconTemplate = msgBox.FindResource("ErrorIcon") as DataTemplate;
                    break;
                case CustomMessageBoxImage.Question:
                    msgBox.IconTemplate = msgBox.FindResource("QuestionIcon") as DataTemplate;
                    break;
                default:
                    // No icon
                    break;
            }

            msgBox.ShowDialog();
            return msgBox.MessageBoxResult;
        }
    }
}
