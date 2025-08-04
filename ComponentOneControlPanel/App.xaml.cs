using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using C1.Tools.ComponentOneControlPanel.Windows;
using Newtonsoft.Json.Linq;

namespace C1.Tools.ComponentOneControlPanel
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        #region *** Vars
        const string MutexName = "{388AF7A8-7691-479E-A9E3-E4207BCA8298}";
        static Mutex _mutex = null;
        #endregion

        #region *** ctor
        /// <summary>
        /// enabling https communication
        /// code coming from earlier version built in .net 4.0
        /// </summary>
        public App()
        {
            CheckRequiredAssemblies();
            ServicePointManager.ServerCertificateValidationCallback = delegate
            {
                return true;
            };
            ServicePointManager.SecurityProtocol =
                (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
        }
        #endregion

        #region *** events
        /// <summary>
        /// opening different windows if there is another instance of the app is running
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            _mutex = new Mutex(true, MutexName, out bool created);
            App.Current.Properties["Stagging"] = false;
            if (!created)
            {
                App.Current.StartupUri = new Uri(@"Windows\ErrorWindow.xaml", UriKind.Relative);
            }
            else
            {
                foreach (var arg in e.Args)
                {
                    if (arg.StartsWith("-u"))
                        App.Current.Properties["Uninstall"] = true;
                    if (arg.StartsWith("-t"))
                        App.Current.Properties["Testing"] = true;
                    if (arg.ToLower().StartsWith("-s") || arg.ToLower().StartsWith("-stagging"))
                        App.Current.Properties["Stagging"] = true;
                }

                bool uninstall = (bool)App.Current.Properties.Contains("Uninstall")
                    ? (bool)App.Current.Properties["Uninstall"]
                    : false;
                if (uninstall)
                {
                    bool hasElevatedPermission = FullVersionWindow.IsRunningAsAdministrator();
                    if (hasElevatedPermission)
                    {
                        var uninstallWindow = new UninstallWindow(null, null);
                        uninstallWindow.Show();
                    }
                    else
                    {
                        RestartToUninstall();
                    }
                }
                else
                {
#if !CN
                    //RegistryOps.CheckIfTrial();
                    var testWindow = new TestWindow();
                    testWindow.Show();
                }
            }
        }
        #endregion

        #region *** methods

        void RestartToUninstall()
        {
            string exePath = Assembly.GetExecutingAssembly().Location;

            string arguments =
                $"-Command \" Start-Process -FilePath '{exePath}' -ArgumentList '-u' -Verb RunAs\"";
            if (File.Exists(exePath))
            {
                Process.Start(
                    new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = arguments,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        CreateNoWindow = true,
                    }
                );
                System.Windows.Application.Current.Shutdown();
            }
        }

        /// <summary>
        /// Extracting required assemblies from resources if not present
        /// </summary>
        void CheckRequiredAssemblies()
        {
            var executingDirectory = Path.GetDirectoryName(
                Assembly.GetExecutingAssembly().Location
            );
            var neededAssembly = Path.Combine(executingDirectory, "Newtonsoft.Json.dll");
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    "Newtonsoft.Json.dll",
                    ComponentOneControlPanel.Properties.Resources.Newtonsoft_Json
                );

            neededAssembly = Path.Combine(executingDirectory, "C1.WPF.4.6.2.dll");
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    "C1.WPF.4.6.2.dll",
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_4_6_2
                );

            neededAssembly = Path.Combine(executingDirectory, "C1.WPF.Theming.4.6.2.dll");
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    "C1.WPF.Theming.4.6.2.dll",
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Theming_4_6_2
                );

            neededAssembly = Path.Combine(
                executingDirectory,
                "C1.WPF.Theming.Office2016.4.6.2.dll"
            );
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    "C1.WPF.Theming.Office2016.4.6.2.dll",
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Theming_Office2016_4_6_2
                );

            neededAssembly = Path.Combine(executingDirectory, "C1.WPF.Tile.4.6.2.dll");
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Tile_4_6_2
                );

            neededAssembly = Path.Combine(executingDirectory, "C1.C1Zip.2.dll");
            if (!File.Exists(neededAssembly))
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_C1Zip_2
                );
        }
        #endregion
    }
}
