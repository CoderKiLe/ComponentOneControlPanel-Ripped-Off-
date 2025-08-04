using C1.Tools.ComponentOneControlPanel.Containers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    public class CustomListBoxForLiveVersions : ListBox, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private bool isOpen;

        public bool IsOpen
        {
            get { return isOpen; }
            set { isOpen = value; OnPropertyRaised("IsOpen"); }
        }
        public CustomListBoxForLiveVersions()
        {
            this.Loaded += (s, e) =>
            {

                this.Focus();
                var t = this.DataContext;

            };
            this.SelectionChanged += (s, e) =>
            {


                IsOpen = false;
            };
        }
        private void OnPropertyRaised(string propertyname)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
            }
        }
    }
    public class CustomListBoxForActivation : ListBox, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private bool isOpen;

        public bool IsOpen
        {
            get { return isOpen; }
            set { isOpen = value; OnPropertyRaised("IsOpen"); }
        }

        public CustomListBoxForActivation()
        {
            this.Loaded += (s, e) =>
            {

                this.Focus();

            };
            this.SelectionChanged += (s, e) =>
            {


                IsOpen = false;
            };
        }
        private void OnPropertyRaised(string propertyname)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
            }
        }

    }
    public class CustomListBox : ListBox, INotifyPropertyChanged
    {
        private bool isOpen;

        public bool IsOpen
        {
            get { return isOpen; }
            set { isOpen = value; OnPropertyRaised("IsOpen"); }
        }

        public CustomListBox()
        {
            Edition edition=new Edition();
            this.Loaded += (s, e) =>
            {
                
                this.Focus();
                if (SelectedItem != null) return;
                edition = ((Edition)this.DataContext);
                if (edition.InstallationStatus.InstallationState == InstallationStates.IsInstalled
                || edition.InstallationStatus.InstallationState == InstallationStates.IsOlderVersionInstalled)
                {
                 
                    SelectedItem = edition.Versions.FirstOrDefault(
                        v => v.DisplayVersion == edition.InstalledVersion);
                }
                else SelectedItem = edition.Versions.FirstOrDefault();
                if(SelectedItem!=null)
                    edition.InstallableVersion = ((EditionVersion)SelectedItem).DisplayVersion;

            };

            this.SelectionChanged += (s, e) =>
            {
                
                try
                {
                    edition.InstallableVersion = ((EditionVersion)SelectedItem).DisplayVersion;
                }
                catch { }
                
                IsOpen = false;
            };
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyRaised(string propertyname)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
            }
        }
    }
}
