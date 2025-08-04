using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using C1.Tools.ComponentOneControlPanel.Operations;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    public class FeatureItem : INotifyPropertyChanged
    {
        /// <summary>
        /// vars
        /// </summary>
        string _actionName;

        /// <summary>
        /// properties
        /// </summary>
        public string Name { get; set; }

        public string ActionName
        {
            get { return _actionName; }
            set
            {
                if (_actionName != value)
                {
                    _actionName = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActionName)));
                    if (string.IsNullOrEmpty(_actionName))
                        return;
                    switch (_actionName)
                    {
                        case "SamplesExplorer":
                        {
                            try
                            {
                                var samplesExplorer = DirectoryOps.DecodeBaseDirectory("comnfls");
                                samplesExplorer = System.IO.Path.Combine(
                                    new string[]
                                    {
                                        samplesExplorer,
                                        "ComponentOne Shared",
                                        "SampleExplorer",
                                        "SamplesExplorer.exe",
                                    }
                                );
                                if (File.Exists(samplesExplorer))
                                {
                                    IsNotVisible = false;
                                    LaunchExe = samplesExplorer;
                                    return;
                                }
                            }
                            catch { }

                            IsNotVisible = true;
                            break;
                        }
                        case "DemoExplorer":
                        {
                            try
                            {
                                var demoExplorer = DirectoryOps.DecodeBaseDirectory("comnfls");
                                demoExplorer = System.IO.Path.Combine(
                                    new string[]
                                    {
                                        demoExplorer,
                                        "ComponentOne Shared",
                                        "DemoExplorer",
                                        "DemoExplorer.exe",
                                    }
                                );
                                if (File.Exists(demoExplorer))
                                {
                                    IsNotVisible = false;
                                    LaunchExe = demoExplorer;
                                    return;
                                }
                            }
                            catch { }

                            IsNotVisible = true;
                            break;
                        }
                        case "DeActivateLicense":
                        {
                            try
                            {
                                var gclm = DirectoryOps.DecodeBaseDirectory("pgmdata");
                                gclm = System.IO.Path.Combine(
                                    new string[] { gclm, "GrapeCity", "gclm", "gclm.exe" }
                                );
                                if (!File.Exists(gclm))
                                {
                                    gclm = Path.Combine(Environment.CurrentDirectory, "gclm.exe");
                                    File.WriteAllBytes(gclm, Properties.Resources.gclm);
                                }
                                if (File.Exists(gclm))
                                {
                                    IsNotVisible = false;
                                    LaunchExe = gclm;
                                    return;
                                }
                            }
                            catch { }

                            IsNotVisible = true;
                            break;
                        }
                        case "TicketSupport":
                        {
                            break;
                        }
                        case "PhoneSupport":
                        {
                            break;
                        }
                        case "Forums":
                        {
                            break;
                        }
                    }
                }
            }
        }
        public int Level { get; set; }
        public List<FeatureItem> SubItems { get; set; }
        public bool IsNotVisible { get; set; }
        public bool ToExpand { get; set; }
        public bool IsSelected { get; set; }
        public string LaunchExe { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
