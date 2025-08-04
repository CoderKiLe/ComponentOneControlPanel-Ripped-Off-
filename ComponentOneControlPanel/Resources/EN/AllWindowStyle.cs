using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace C1.Tools.ComponentOneControlPanel.Resources
{
    partial class AllWindowStyle
    {
        private void LaunchAppButtonClicked(object sender, EventArgs e)
        {
            try
            {
                var app = ((Button)sender).Tag as C1App;
                if (app.IsInstalled)
                {
                    Process.Start(app.Exe);
                }
                else
                {
                    Task.Factory.StartNew(() =>
                    {
                        app.DownloadAndInstall();
                    });

                }
                    

            }
            catch { }
        }
        private void NavigateButtonClicked(object sender, EventArgs e)
        {
            try
            {
                Process.Start(((Button)sender).Tag.ToString());
            }
            catch { }
        }
        private void C1ComboBox_SelectedItemChanged(object sender, C1.WPF.PropertyChangedEventArgs<object> e)
        {

        }
    }
}
