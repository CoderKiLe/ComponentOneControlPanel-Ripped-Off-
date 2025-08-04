using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Operations;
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
    /// Interaction logic for InstallActionControl.xaml
    /// </summary>
    public partial class InstallActionControl : UserControl,INotifyPropertyChanged
    {
        public static readonly DependencyProperty ActionableEditions =
            DependencyProperty.Register("Editions", typeof(ObservableCollection<Edition>), typeof(InstallActionControl), 
                new PropertyMetadata(new ObservableCollection<Edition>()));
        public event EventHandler ViewLogClicked;
        public event EventHandler CloseButtonClicked;
        public event EventHandler OperationCompleted;
        public event PropertyChangedEventHandler PropertyChanged;
        int _updateEditionCount = 0;
        bool _isUpdateCompleted ;
        bool _allAborted;
        List<Activity> _operationAcivities = new List<Activity>();
        int _abortedEditionCount;
        int _totalChangedEditionCount;

        /// <summary>
        /// flags when all editions are aborted
        /// used to display the header text
        /// </summary>
        public bool AllAborted
        {
            get { return _allAborted; }
            set
            {
                if(value!=_allAborted)
                {
                    _allAborted = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(AllAborted)));
                }
            }
        }
       

        public bool IsUpdateCompleted
        {
            get { return _isUpdateCompleted; }
            set
            {
                if(_isUpdateCompleted != value)
                {
                    _isUpdateCompleted = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsUpdateCompleted)));
                }
            }
        }
       public ObservableCollection<Edition> Editions
        {
            get { return (ObservableCollection<Edition>)GetValue(ActionableEditions); }
            set { SetValue(ActionableEditions, value); }
        }
        public InstallActionControl()
        {
            InitializeComponent();
           
        }

        public void SetEditionCompletedHandling()
        {
            _abortedEditionCount = 0;
            closeButon.DataContext = headrTxtBlk.DataContext= this;
            _operationAcivities = new List<Activity>();
            IsUpdateCompleted = false;
            AllAborted = false;
            _updateEditionCount = 0;
            if (Editions?.Count>0)
            {
                foreach(var edition in Editions)
                {
                    if (!edition.IsUpdating) continue;
                    _updateEditionCount++;
                    edition.OperationCompleted -= Edition_OperationCompleted;
                    edition.OperationCompleted += Edition_OperationCompleted;
                }
            }
            _totalChangedEditionCount = _updateEditionCount;
        }

        private void Edition_OperationCompleted(object sender, EventArgs e)
        {
            OperationCompleted?.Invoke(this, EventArgs.Empty);

            _operationAcivities.Add(((OperationArg)e).OperationActivity);
            if (((Edition)sender).IsAborted) _abortedEditionCount++;
            _updateEditionCount--;
            IsUpdateCompleted = _updateEditionCount == 0;
            if (IsUpdateCompleted)
            {
#if !JP
                CommonOps.LogActivitiesInMachineFile(_operationAcivities);
#if EN
                CommonOps.SendInstallationInfoToServer(_operationAcivities);
#endif

#endif
                OperationCompleted?.Invoke(this, EventArgs.Empty);
            }
            if (_abortedEditionCount == _totalChangedEditionCount)
            {
                AllAborted = true;
            }

        }

        private void Edition_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName== "IsUpdateComplete")
            {
              
            }
        }

        /// <summary>
        /// view log
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ViewLogButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tag = ((Button)sender).Tag;
                ViewLogClicked?.Invoke(this, new LogEventArgs { OperationLog = (Log)tag });
            }
            catch { }
            
        }

        private void closeButon_Click(object sender, RoutedEventArgs e)
        {
            if (Editions?.Count > 0)
            {
                foreach (var edition in Editions)
                {
                    edition.IsUpdating = false;
                    edition.IsAborted = false;
                }
            }
            CloseButtonClicked?.Invoke(this,EventArgs.Empty);
        }
    }
}
