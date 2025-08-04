using C1.Tools.ComponentOneControlPanel.Containers;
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
    /// Interaction logic for BuildRepository.xaml
    /// </summary>
    public partial class BuildRepository : UserControl,INotifyPropertyChanged
    {
        public static readonly DependencyProperty ActionableC1Lives =
           DependencyProperty.Register("C1Lives", typeof(ObservableCollection<C1LiveSub>), typeof(BuildRepository),
               new PropertyMetadata(new ObservableCollection<C1LiveSub>()));

        bool _ispreReleaseChecked;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler DisplayUpdate;
        #region ***Properties
        public ObservableCollection<C1LiveSub> C1Lives
        {
            get { return (ObservableCollection<C1LiveSub>)GetValue(ActionableC1Lives); }
            set { SetValue(ActionableC1Lives, value); }
        }

        /// <summary>
        /// sets whether prerelease should be included or not
        /// </summary>
        public bool IsPreReleaseChecked
        {
            get { return _ispreReleaseChecked; }
            set
            {
                if (value != _ispreReleaseChecked)
                {
                    _ispreReleaseChecked = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPreReleaseChecked)));
                }
            }
        }
        #endregion
        public BuildRepository()
        {
            InitializeComponent();
            prereleseCheckBox.DataContext = this;
           
        }

        /// <summary>
        /// update whether C1Live objects should include
        /// prerelease versions
        /// </summary>
        /// <param name="c1lives"></param>
        void AddPreReleaseToLive(ObservableCollection<C1LiveSub> c1lives)
        {
            foreach (var c1Live in c1lives)
            {
                c1Live.IncludePreRelease = IsPreReleaseChecked;
                if (c1Live.Subs?.Count() > 0)
                {
                    AddPreReleaseToLive(c1Live.Subs);
                }
            }
        }

        /// <summary>
        /// whether or not to add the prerelease versions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBox_CheckChanged(object sender, RoutedEventArgs e)
        {
            AddPreReleaseToLive(C1Lives);
        }

        /// <summary>
        /// display the various options 
        /// for the update
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var updateObject = (C1LiveSub)(((Button)sender).Tag);
            DisplayUpdate?.Invoke(this,new UpdateC1LiveEventArgs { UpdateLive=updateObject});
        }
    }
}
