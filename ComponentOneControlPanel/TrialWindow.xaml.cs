using C1.Tools.ComponentOneControlPanel.Operations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
      
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            ThemeApplicator.OfficeTheme.Apply(this);
            //for (int i = 0; i < 50; i++)
            //{
            //    var btn = new Button();
            //    btn.Height = 20;
            //    btn.Content = "Something" +i.ToString();
            //    viewer.Children.Add(btn);
            //}
            
        }

        #region ***WindowHandling
        private void WindowStateChangeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
        }

        private void WindowMinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void WindowCloseButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
            Environment.Exit(0);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                try
                {
                    this.DragMove();
                }
                catch
                {

                }

            }
        }

        #endregion

        #region ***Click Events
        private void ContactUsButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["ContactUsLink"].ToString());
        }
        #endregion

    }
}
