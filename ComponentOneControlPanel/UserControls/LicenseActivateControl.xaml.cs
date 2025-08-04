using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
using C1.Tools.ComponentOneControlPanel.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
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
using System.Xml.Linq;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    /// <summary>
    /// Interaction logic for LicenseActivateControl.xaml
    /// </summary>
    public partial class LicenseActivateControl : UserControl, INotifyPropertyChanged
    {
        string _licenseKey;
        ObservableCollection<SerialKeyType> _serialKeyTypes;
        string _customerName;
        string _companyName;
        bool _showError = false;
        bool _showSuccess = false;
        string _errorMessage;
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler OperationStarted;
        public event EventHandler OperationEnded;
        public ObservableCollection<SerialKeyType> SerialKeyTypes
        {
            get { return _serialKeyTypes; }
            set
            {
                if(value != _serialKeyTypes)
                {
                    _serialKeyTypes = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SerialKeyTypes)));
                }
            }
        }
        public string LicenseKey
        {
            get { return _licenseKey; }
            set
            {
                if(value!=_licenseKey)
                {
                    _licenseKey = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(LicenseKey)));
                }
            }
        }

        /// <summary>
        /// customer name
        /// is needed for licensing old keys
        /// </summary>
        public string CustomerName
        {
            get { return _customerName; }
            set
            {
                if(value!=_customerName)
                {
                    _customerName= value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CustomerName)));
                }
            }
        }

        /// <summary>
        /// company name
        /// is needed for licensing old keys
        /// </summary>
        public string CompanyName
        {
            get { return _companyName; }
            set
            {
                if (value != _companyName)
                {
                    _companyName = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CompanyName)));
                }
            }
        }

        /// <summary>
        /// hides/shows error message
        /// </summary>
        public bool ShowError
        {
            get { return _showError; }
            set
            {
                if (value != _showError)
                {
                    _showError = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowError)));
                }
            }
        }

        /// <summary>
        /// hides/shows success message
        /// </summary>
        public bool ShowSuccess
        {
            get { return _showSuccess; }
            set
            {
                if (value != _showSuccess)
                {
                    _showSuccess = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowSuccess)));
                }
            }
        }

        //displays the error message
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                if (value != _errorMessage)
                {
                    _errorMessage = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorMessage)));
                }
            }
        }
        public LicenseActivateControl()
        {
            InitializeComponent();
            SerialKeyTypes = new ObservableCollection<SerialKeyType>();
#if !JP
            SerialKeyTypes.Add(new SerialKeyType
            {
                ProductGuid = "331cf6cd-b73c-429f-ba79-fa2f85eebd68",
                ProductName = "ComponentOne Studio Enterprise"
            });
#else
            SerialKeyTypes.Add(new SerialKeyType
            {
                ProductGuid = "154b86e3-6b5b-4b2e-acdc-91d24d249879",
                ProductName = "ComponentOne Enterprise JP"
            });
#endif
            var licenseGuids = App.Current.Resources["licenseGuids"].ToString();
            var splits = licenseGuids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var split in splits)
            {
                var licenseTypes = split.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries)[1]
                    .Split(new char[] { '+' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var licenseType in licenseTypes)
                {
                    var dataSplits = licenseType.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                    if (SerialKeyTypes.Any(l => l.ProductGuid == dataSplits[0])) continue;
                    SerialKeyTypes.Add(new SerialKeyType
                    {
                        ProductGuid = dataSplits[0],
                        ProductName = dataSplits[1]
                    });
                }
            }

            
            this.DataContext = this;
        }

        private  void ActivateButton_Click(object sender, RoutedEventArgs e)
        {
            OperationStarted?.Invoke(this, EventArgs.Empty);
            var licenseKey = LicenseKey;
            var name = CustomerName;
            var companyName = CompanyName;
            var product = ((SerialKeyType)serialBox.SelectedItem);
            Task.Factory.StartNew(() =>
            {
                bool oldKey = oldKeyPanel.Visibility == Visibility.Visible;
                if (oldKey)
                {
                    ActivateOldLicense(licenseKey,name,companyName);

                }
                else
                {
                    ActivateNewKey(licenseKey,product);
                }
            });

        }

        /// <summary>
        /// activates the new license
        /// </summary>
        /// <param name="key"></param>
        /// <param name="productGuid"></param>
        void ActivateNewKey(string key, SerialKeyType product)
        {
            /* Licenses for each product is saved in their respective folder (ProductGuid)
               | Type                                     | Folder                                   |
               |------------------------------------------|------------------------------------------|
               | ComponentOne Studio Enterprise           | 331cf6cd-b73c-429f-ba79-fa2f85eebd68     |
               | ComponentOne WinForms Edition            | da3d5d14-691f-4908-aa3c-fd3239734232     |
               | ComponentOne WPF Edition                 | c02c28b7-1c24-4109-8eb3-f99c3905f3f1     |
               | ComponentOne ASP.NET MVC Edition         | 839e1737-f256-46ea-b391-50da451c13a4     |
               | ComponentOne UWP Edition                 | 9afa522c-ea0b-47fe-ae14-7d9225612767     |
               | ComponentOne WinUI and MAUI Edition      | 3d3dac88-91bd-48be-be2d-c1e72c71a8ae     |
            */

            var gcLmExe = "";
            var licensesDirectory = System.IO.Path.Combine(new string[]
            {
                 DirectoryOps.DecodeBaseDirectory("pgmdata"),
                 "GrapeCity",
            });
            ///tries to get gclm.exe from installed path
            ///if not extracts and runs from resource
            try
            {
                gcLmExe = System.IO.Path.Combine(new string[]
                {
                        licensesDirectory,
                        "gclm",
                        "gclm.exe"
                });
                if (!File.Exists(gcLmExe)) throw new Exception();
            }
            catch
            {
                gcLmExe = System.IO.Path.Combine(Environment.CurrentDirectory, "gclm.exe");
                if (!File.Exists(gcLmExe)) File.WriteAllBytes(gcLmExe, Properties.Resources.gclm);
            }

            string licenseFilePath = System.IO.Path.Combine(licensesDirectory, product.ProductGuid, ".license");
            var oldModifiedDate = new FileInfo(licenseFilePath).LastWriteTime.Ticks;

            try
            {
                var licxArgs = string.Format("{0} -a {1}", product.ProductGuid, key);
                var licxPrc = new Process();
                var startInfo = new ProcessStartInfo
                {
                    FileName = gcLmExe,
                    CreateNoWindow = true,
                    UseShellExecute = true,
                    Arguments = licxArgs,
                    Verb = "runas"
                };
                licxPrc.StartInfo = startInfo;
                licxPrc.Start();
                licxPrc.WaitForExit();
                System.Threading.Thread.Sleep(2000);

                var newModifiedDate = new FileInfo(licenseFilePath).LastWriteTime.Ticks;

                if (newModifiedDate == oldModifiedDate)
                    throw new Exception(App.Current.Resources["errActvLcnsTxt"].ToString());
                LogActivity(product.ProductName);
                ShowSuccess = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                ShowError = true;
            }

            OperationEnded?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// activate the old c1 license
        /// </summary>
        void ActivateOldLicense(string key,string name,
            string companyName)
        {
            var c1LicenseActivationExe = "";

            ///tries to get c1LicenseActivation.exe from installed path
            ///if not extracts and runs from resource
            try
            {
                c1LicenseActivationExe = System.IO.Path.Combine(new string[]
                {
                        DirectoryOps.DecodeBaseDirectory("comnfls"),
                        "ComponentOne Shared",
                        "C1LicenseActivation.exe"
                });
                if (!File.Exists(c1LicenseActivationExe)) throw new Exception();
            }
            catch
            {
                c1LicenseActivationExe = System.IO.Path.Combine(Environment.CurrentDirectory, "C1LicenseActivation.exe");
                if (!File.Exists(c1LicenseActivationExe)) File.WriteAllBytes(c1LicenseActivationExe, Properties.Resources.C1LicenseActivation);
            }

            var oldInstalledLicenses = CommonOps.GetInstalledKeyList().Length;
            try
            {
                var licxArgs = string.Format("/as:{0} /u:{1} /c:{2}", key,
            name,
            companyName);
                var licxPrc = new Process();
                var startInfo = new ProcessStartInfo
                {
                    FileName = c1LicenseActivationExe,
                    CreateNoWindow = true,
                    UseShellExecute = true,
                    Arguments = licxArgs,
                    Verb = "runas"
                };
                licxPrc.StartInfo = startInfo;
                licxPrc.Start();
                licxPrc.WaitForExit();
                System.Threading.Thread.Sleep(2000);
                var newInstalledLicenses = CommonOps.GetInstalledKeyList().Length;
                if (newInstalledLicenses == oldInstalledLicenses)
                    throw new Exception(App.Current.Resources["errActvLcnsTxt"].ToString());
                LogActivity($"{key.Substring(0, 2)}********");
                ShowSuccess = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                ShowError = true;
            }
            OperationEnded?.Invoke(this,EventArgs.Empty);
        }

        void LogActivity(string edition)
        {
            var activities = new List<Activity>();
            activities.Add(new Activity 
            { 
              ID=Guid.NewGuid().ToString(),
              Type=5,
              Edition=edition,
              Time=DateTime.Now.Ticks

            });
            CommonOps.LogActivitiesInMachineFile(activities);
        }

        private void ErrorControl_CloseButtonClicked(object sender, EventArgs e)
        {
            ShowError = false;
        }

        private void SuccessControl_CloseButtonClicked(object sender, EventArgs e)
        {
            ShowSuccess = false;
        }
    }
}
