using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Containers.Customer;
using C1.Tools.ComponentOneControlPanel.Operations;
using C1.WPF;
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
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;

namespace C1.Tools.ComponentOneControlPanel.Windows
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window,INotifyPropertyChanged
    {
        #region ***vars
        bool _isCloseButtonEnabled = true;
        string _controlPanelDataHash;
        string _c1LiveDataHash;
        string _emailAddress;
        string _passWord;
        string _confirmPassWord;
        string _firstName;
        string _lastName;
        string _companyName;

        bool _isInvalidEmail;
        bool _isInvalidPassword;
        bool _isLoginClicked;
        bool _isProcessing;
        bool _unMatchedPassWord;
        int _feature;
        string _errorEmail = App.Current.Resources["invalidEmlTxt"].ToString();
        string _errorPassword= App.Current.Resources["passWrdErrTxt"].ToString();
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region ***properties

        /// <summary>
        /// company name
        /// </summary>
        public string CompanyName
        {
            get { return _companyName; }
            set
            {
                if(value!=_companyName)
                {
                    _companyName = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(CompanyName)));
                }
            }
        }
        
        /// <summary>
        /// sets whether the password
        /// and the confirm password are the same
        /// </summary>
        public bool IsUnMatchedPassWord
        {
            get { return _unMatchedPassWord; }
            set
            {
                if(value!=_unMatchedPassWord)
                {
                    _unMatchedPassWord = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsUnMatchedPassWord)));
                }
            }
        }
       


        /// <summary>
        /// LastName
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set
            {
                if(value!=_lastName)
                {
                    _lastName = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(LastName)));
                }
            }
        }
       
        /// <summary>
        /// FirstName
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if(value!=_firstName)
                {
                    _firstName = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(FirstName)));
                }
            }
        }
        /// <summary>
        /// whether login or registration
        /// login in represented by 0
        /// registration is represented by 1
        /// </summary>
        public int Feature
        {
            get { return _feature; }
            set
            {
                if(value!=_feature)
                {
                    _feature = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Feature)));
                }
            }
        }
        /// <summary>
        /// Error message concerning email
        /// </summary>
        public string ErrorEmail
        {
            get { return _errorEmail; }
            set
            {
                if(value!=_errorEmail)
                {
                    _errorEmail = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(ErrorEmail)));
                }
            }
        }

        /// <summary>
        /// Error message concerning password
        /// </summary>
        public string ErrorPassWord
        {
            get { return _errorPassword; }
            set
            {
                if (value != _errorPassword)
                {
                    _errorPassword = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorPassWord)));
                }
            }
        }

        /// <summary>
        /// displays the spinner
        /// when trying to login
        /// or create user
        /// </summary>
        public bool IsProcessing
        {
            get { return _isProcessing; }
            set
            {
                if(value!=_isProcessing)
                {
                    _isProcessing = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsProcessing)));
                }
            }
        }

        /// <summary>
        /// sets when the password is invalid
        /// </summary>
        public bool IsInvalidPassword
        {
            get { return _isInvalidPassword; }
            set
            {
                if(value!=_isInvalidPassword)
                {
                    _isInvalidPassword = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsInvalidPassword)));
                }
            }
        }
        /// <summary>
        /// sets when an email is invalid
        /// </summary>
        public bool IsInvalidEmail
        {
            get { return _isInvalidEmail; }
            set
            {
                if(value!=_isInvalidEmail)
                {
                    _isInvalidEmail = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsInvalidEmail)));
                }
            }
        }

        /// <summary>
        /// sets when the login button is clicked
        /// used for display of error message
        /// if any
        /// </summary>
        public bool IsLoginClicked
        {
            get { return _isLoginClicked; }
            set
            {
                if(value!=_isLoginClicked)
                {
                    _isLoginClicked= value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(IsLoginClicked)));
                }
            }
        }
        /// <summary>
        /// Password to login
        /// </summary>
        public string PassWord
        {
            get { return _passWord; }
            set
            {
                if(value!=_passWord)
                {
                    ErrorPassWord= App.Current.Resources["passWrdErrTxt"].ToString();
                    IsLoginClicked = false;
                    IsInvalidPassword = false;
                    _passWord = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PassWord)));
                }
            }
        }

        /// <summary>
        /// Confirm password to register
        /// </summary>
        public string ConfirmPassWord
        {
            get { return _confirmPassWord; }
            set
            {
                if (value != _confirmPassWord)
                {
                    IsUnMatchedPassWord = false;
                    _confirmPassWord = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ConfirmPassWord)));
                }
            }
        }
        /// <summary>
        /// Email address to login
        /// </summary>
        public string EmailAddress
        {
            get { return _emailAddress; }
            set
            {
                if(value!=_emailAddress)
                {
                    ErrorEmail= App.Current.Resources["invalidEmlTxt"].ToString();
                    IsLoginClicked = false;
                    IsInvalidEmail = false;
                    _emailAddress = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EmailAddress)));
                }
            }
        }
        /// <summary>
        /// sets when the close button is
        /// to be enabled/disabled
        /// </summary>
        public bool IsCloseButtonEnabled
        {
            get { return _isCloseButtonEnabled; }
            set
            {
                if (value != _isCloseButtonEnabled)
                {
                    _isCloseButtonEnabled = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCloseButtonEnabled)));
                }
            }
        } 
        #endregion


        #region ***ctor
        public LoginWindow(string controlPanelDataHash, string c1LiveDataHash,
            ControlPanelData controlPanelData = null, bool controlPanelDataDownloaded = true,
            bool fromTrial = false)
        {
            InitializeComponent();
            _controlPanelDataHash = controlPanelDataHash;
            _c1LiveDataHash = c1LiveDataHash;
            this.DataContext = this;
            ThemeApplicator.OfficeTheme.Apply(this);
        }
        #endregion



        #region ***WindowHandling

        /// <summary>
        /// making the window draggable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        /// <summary>
        /// handling the top panel button clicks
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WindowHeader_ActionButtonClicked(object sender, EventArgs e)
        {
            var clickedHeaderButtonType = (HeaderButtonClickArg)e;
            switch (clickedHeaderButtonType.ButtonType)
            {
                case HeaderButtonTypes.Close:
                    {
                        App.Current.Shutdown();
                        Environment.Exit(0);
                        break;
                    }
                case HeaderButtonTypes.Minimize:
                    {
                        this.WindowState = WindowState.Minimized;
                        break;
                    }
                case HeaderButtonTypes.Maximize:
                    {
                        this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
                        break;
                    }
            }
        }
        #endregion

        private void FeatureRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            IsInvalidEmail = IsInvalidPassword = IsUnMatchedPassWord = false;
            EmailAddress = PassWord = ConfirmPassWord = FirstName = LastName = CompanyName = "";
            try
            {
                lgnPswrdBx.Password = regPswrdBx.Password = cnfmPaswrdBx.Password = "";
                regscrollViewer.ScrollToTop();
            }
            catch { }
            
            Feature = int.Parse(((RadioButton)sender).Tag.ToString());
        }

        private void WindowFooter_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void ProceedAnonymousButton_Click(object sender, RoutedEventArgs e)
        {
            var displayWindow = new FullVersionWindow(_controlPanelDataHash, _c1LiveDataHash);
            displayWindow.Show();
            this.Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            var tag = ((PasswordBox)sender).Tag;
            if (tag == null) PassWord = ((PasswordBox)sender).Password;
            else ConfirmPassWord = ((PasswordBox)sender).Password;


        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            IsLoginClicked = true;
            if (PassWord.Length < 6) IsInvalidPassword = true;
            IsInvalidEmail = !CommonOps.IsEmailValid(EmailAddress);
            if (IsInvalidEmail || IsInvalidPassword) return;
            Task.Factory.StartNew(() =>
            {
                IsProcessing = true;
               if(! ServiceOneInteractionOps.GetCustomerID(PassWord,EmailAddress,out string code,out int custID,
                    out string custFName,out string custLName,out string custCName,
                    out string svcMsg))
                {
                    if (code == "1")
                    {
                        IsInvalidEmail = true;
                        ErrorEmail = svcMsg;
                    }

                    if (code == "2")
                    {
                        IsInvalidPassword = true;
                        ErrorPassWord = svcMsg;
                    }
                    IsProcessing = false;
                }
               else
                {
                    var machineID = RegistryOps.GetWebInstallerKey();
                    var uIdCntrs = new List<XmlContainer>();
                    uIdCntrs.Add(new XmlContainer { Name = "MachineID", Val = machineID });
                    uIdCntrs.Add(new XmlContainer { Name = "CustomerID", Val = custID.ToString() });
                    if (!string.IsNullOrEmpty(custFName))
                    {
                        uIdCntrs.Add(new XmlContainer { Name = "CustomerFName", Val = custFName });
                    }
                    if (!string.IsNullOrEmpty(custLName))
                    {
                        uIdCntrs.Add(new XmlContainer { Name = "CustomerLName", Val = custLName });
                    }
                    if (!string.IsNullOrEmpty(custCName))
                    {
                        uIdCntrs.Add(new XmlContainer { Name = "CustomerCName", Val = custCName });
                    }
                    uIdCntrs.Add(new XmlContainer { Name = "LastUpdateDate", Val = DateTime.Now.ToString() });
                    var cryptStr = CommonOps.CreateUIDDoc(uIdCntrs);
                    RegistryOps.CreateUID(cryptStr);
                    Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    {
                        ProceedAnonymousButton_Click(null,null);
                    }));
                }
            });
        }

        private void OpenTicketButton_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(App.Current.Resources["S1Link"].ToString());
        }

        private void CreateUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (PassWord.Length < 6) IsInvalidPassword = true;
            IsInvalidEmail = !CommonOps.IsEmailValid(EmailAddress);
            IsUnMatchedPassWord = PassWord != ConfirmPassWord;
            if (IsInvalidEmail || IsInvalidPassword || IsUnMatchedPassWord) return;
            Task.Factory.StartNew(() =>
            {
                IsProcessing = true;
                if (!ServiceOneInteractionOps.RegisterUser(EmailAddress,EmailAddress,
                    FirstName,LastName,
                    string.Empty,PassWord,
                    CompanyName,out string code,
                    out int custID,
                    out string srvcMsg))
                {
                    if (code == "2" || code=="5")
                    {
                        IsInvalidEmail = true;
                        ErrorEmail = srvcMsg;
                    }
                    Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    {
                        regscrollViewer.ScrollToTop();
                    }));
                    
                    IsProcessing = false;
                }
                else
                {
                    var machineID = RegistryOps.GetWebInstallerKey();
                    var uIdCntrs = new List<XmlContainer>();
                    uIdCntrs.Add(new XmlContainer { Name = "MachineID", Val = machineID });
                    uIdCntrs.Add(new XmlContainer { Name = "CustomerID", Val = custID.ToString() });
                    uIdCntrs.Add(new XmlContainer { Name = "CustomerFName", Val = FirstName });
                    uIdCntrs.Add(new XmlContainer { Name = "CustomerLName", Val = LastName });
                    uIdCntrs.Add(new XmlContainer { Name = "CustomerCName", Val = CompanyName });
                    uIdCntrs.Add(new XmlContainer { Name = "LastUpdateDate", Val = DateTime.Now.ToString() });
                    var cryptStr = CommonOps.CreateUIDDoc(uIdCntrs);
                    RegistryOps.CreateUID(cryptStr);
                    Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    {
                        ProceedAnonymousButton_Click(null, null);
                    }));
                }
            });
        }

        /// <summary>
        /// https://grapecity.atlassian.net/browse/C1-7068
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MailToButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start($"mailto:{((Button)sender).Content}");
            }
            catch
            {

            }
        }
    }
}
