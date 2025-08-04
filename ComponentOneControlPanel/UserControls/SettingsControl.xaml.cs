using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using SysWindowsForms= System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for SettingsControl.xaml
    /// </summary>
    public partial class SettingsControl : UserControl,INotifyPropertyChanged
    {
        string _samplesFolder;
        string _assmblyFolder;
        string _downloadFolder;

        string _errorsamplesFolder;
        string _errorassmblyFolder;
        string _errordownloadFolder;

        bool _sendUsageData;
        bool _sendMachineInfo;
        bool _isSamplesFolderSetinRegistry;
        bool _isAssembliesFolderSetinRegistry;
        string _error;
        public event PropertyChangedEventHandler PropertyChanged;
        internal event EventHandler SettingsUpdateCompleted;
        internal event EventHandler SettingsClosed;

        
        /// <summary>
        /// gets /sets if the installation directory has been already set
        /// if yes will disable changing unless uninstalled completely
        /// inspired by Visual studio setup
        /// </summary>
        public bool IsAssembliesFolderSetinRegistry
        {
            get { return _isAssembliesFolderSetinRegistry; }
            set
            {
                if(value!=_isAssembliesFolderSetinRegistry)
                {
                    _isAssembliesFolderSetinRegistry = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsAssembliesFolderSetinRegistry)));
                }
            }
        }
        /// <summary>
        /// gets if the samples directory has been set in registry
        /// if yes will disable changing unless uninstalled completely
        /// inspired by Visual Studio setup
        /// </summary>
        public bool IsSamplesFolderSetinRegistry
        {
            get { return _isSamplesFolderSetinRegistry; }
            set
            {
                if(value!=_isSamplesFolderSetinRegistry)
                {
                    _isSamplesFolderSetinRegistry= value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsSamplesFolderSetinRegistry)));
                }
            }
        }
        /// <summary>
        /// Error in location of the folder
        /// to  install samples
        /// </summary>
        public string ErrorAssemblyFolder
        {
            get { return _errorassmblyFolder; }
            set
            {
                if (value != _errorassmblyFolder)
                {
                    _errorassmblyFolder = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorAssemblyFolder)));
                }
            }
        }


        /// <summary>
        /// Error in location of the folder
        /// to  install samples
        /// </summary>
        public string ErrorSamplesFolder
        {
            get { return _errorsamplesFolder; }
            set
            {
                if (value != _errorsamplesFolder)
                {
                    _errorsamplesFolder = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorSamplesFolder)));
                }
            }
        }


        /// <summary>
        /// Error in location of the folder
        /// to download the files
        /// </summary>
        public string ErrorDownloadFolder
        {
            get { return _errordownloadFolder; }
            set
            {
                if (value != _errordownloadFolder)
                {
                    _errordownloadFolder = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorDownloadFolder)));
                }
            }
        }

        /// <summary>
        /// sets whether or not to send 
        /// machine info
        /// </summary>
        public bool SendMachineInfo
        {
            get { return _sendMachineInfo; }
            set
            {
                if(value!=_sendMachineInfo)
                {
                    _sendMachineInfo = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(SendMachineInfo)));
                }
            }
        }
        /// <summary>
        /// sets whether or not to
        /// send usagedata
        /// </summary>
        public bool SendUsageData
        {
            get { return _sendUsageData; }
            set
            {
                if (value != _sendUsageData)
                {
                    _sendUsageData = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SendUsageData)));
                }
            }
        }

        /// <summary>
        /// location of the folder
        /// to download the files
        /// </summary>
        public string DownloadFolder
        {
            get { return _downloadFolder; }
            set
            {
                if (value != _downloadFolder)
                {
                    _downloadFolder = value;
                    ErrorDownloadFolder = string.Empty;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DownloadFolder)));
                }
            }
        }

        /// <summary>
        /// location of the folder
        /// to deposit the samples
        /// </summary>
        public string AssemblyFolder
        {
            get { return _assmblyFolder; }
            set
            {
                if (value != _assmblyFolder)
                {
                    _assmblyFolder = value;
                    ErrorAssemblyFolder = string.Empty;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AssemblyFolder)));
                }
            }
        }

        /// <summary>
        /// location of the folder
        /// to deposit the samples
        /// </summary>
        public string SamplesFolder
        {
            get { return _samplesFolder; }
            set
            {
                if (value != _samplesFolder)
                {
                    _samplesFolder = value;
                    ErrorSamplesFolder = string.Empty;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SamplesFolder)));
                }
            }
        }
        public SettingsControl()
        {
            InitializeComponent();
#if !EN
            joinExperiencePanel.Visibility = sendVsDataPanel.Visibility = Visibility.Collapsed;
#endif
            SamplesFolder = RegistryOps.GetSamplesFolderFromRegistry(out bool inRegistry);
            IsSamplesFolderSetinRegistry = inRegistry;

            AssemblyFolder = RegistryOps.GetInstallationDirectoryFromRegistry(out inRegistry);
            IsAssembliesFolderSetinRegistry = inRegistry;

            DownloadFolder = RegistryOps.GetDownLoadFolderFromRegistry();

            SendUsageData = RegistryOps.GetLoggingFromRegistry(true);

            SendMachineInfo = RegistryOps.GetSendMcInfoFromRegistry(true);
            settingsPanel.DataContext = this;
        }

        private void WhatsThisButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["LoggerDetailsLink"].ToString());
        }

        private void AcceptSettingsButton_Click(object sender, RoutedEventArgs e)
        {
           if(!RegistryOps.SetSamplesFolderinRegistry(SamplesFolder, out _error))
            {
                ErrorSamplesFolder = _error;
            }

            if (!RegistryOps.SetInstallationDirectoryInRegistry(AssemblyFolder, out _error))
            {
                ErrorAssemblyFolder = _error;
            }

            if (!RegistryOps.SetDownLoadFolderInRegistry(DownloadFolder, out _error))
            {
                ErrorDownloadFolder= _error;
            }
#if EN
            if(!RegistryOps.SetLoggingInRegistry(SendUsageData,out _error))
            {
                SettingsUpdateCompleted?.Invoke(this, new MessageArgWithResult { Message = _error, Result = false });
                return;
            }

            if(!RegistryOps.SetSendMcInRegistry(SendMachineInfo,out _error))
            {
                SettingsUpdateCompleted?.Invoke(this, new MessageArgWithResult { Message = _error, Result = false });
                return;
            }
#endif
            if(string.IsNullOrEmpty(ErrorDownloadFolder) && string.IsNullOrEmpty(ErrorSamplesFolder)
                && string.IsNullOrEmpty(ErrorAssemblyFolder))
            SettingsUpdateCompleted?.Invoke(this, new MessageArgWithResult { Result = true });
        }

        private void ChangeDirectoryButton_Click(object sender, RoutedEventArgs e)
        {
            var tag = ((Button)sender).Tag;
            using (SysWindowsForms.FolderBrowserDialog dialog=new SysWindowsForms.FolderBrowserDialog())
            {
               if(dialog.ShowDialog()== SysWindowsForms.DialogResult.OK)
                {
                    switch(tag)
                    {
                        case "1":
                            {
                                AssemblyFolder = dialog.SelectedPath;
                                break;
                            }
                        case "2":
                            {
                                SamplesFolder = dialog.SelectedPath;
                                break;
                            }
                        case "3":
                            {
                                DownloadFolder=dialog.SelectedPath;
                                break;
                            }
                    }
                }
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SettingsClosed?.Invoke(this,EventArgs.Empty);
        }

        private void CheckBoxTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var tag = ((TextBlock)sender).Tag;
            switch(tag)
            {
                case "1":
                    {
                        SendUsageData = !SendUsageData;
                        break;
                    }
                case "2":
                    {
                        SendMachineInfo = !SendMachineInfo;
                        break;
                    }
            }
        }
    }
}
