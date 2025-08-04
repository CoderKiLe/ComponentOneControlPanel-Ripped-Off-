using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Containers;
using C1.Tools.ComponentOneControlPanel.Containers.Customer;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    internal class CommonOps
    {
        /// <summary>
        /// installing the scehduled task to transmit usage data
        /// </summary>
        /// <param name="installExe"></param>
        /// <param name="install"></param>
        internal static void InstallLoggerTask(bool install = false)
        {
            var installExe = Path.Combine(
                RegistryOps.GetDownLoadFolderFromRegistry(),
                "ComponentOneDataCollectionTaskCreator.exe"
            );
            if (!File.Exists(installExe))
                File.WriteAllBytes(
                    installExe,
                    Properties.Resources.ComponentOneDataCollectionTaskCreator
                );
            var args = "-u";
            var processInfo = new ProcessStartInfo(installExe, args)
            {
                CreateNoWindow = !Properties.Settings.Default.DisplayUnZip,
                WindowStyle = Properties.Settings.Default.DisplayUnZip
                    ? ProcessWindowStyle.Normal
                    : ProcessWindowStyle.Hidden,
            };
            using (Process process = Process.Start(processInfo))
            {
                process.WaitForExit();
            }
            if (install && RegistryOps.GetLoggingFromRegistry(false))
            {
                processInfo = new ProcessStartInfo(installExe)
                {
                    CreateNoWindow = !Properties.Settings.Default.DisplayUnZip,
                    WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden,
                };

                using (Process process = Process.Start(processInfo))
                {
                    process.WaitForExit();
                }
            }
        }

        /// <summary>
        /// creates a xdocument that
        /// contains the details of the loged in customer
        /// it will be saved in the registry
        /// in an encrypted form
        /// </summary>
        /// <param name="xContainers"></param>
        /// <returns></returns>
        internal static string CreateUIDDoc(List<XmlContainer> xContainers)
        {
            var TargetService = RegistryOps.GetTargetService();
            var retDoc = new XDocument();
            var rtElem = new XElement("UID");
            rtElem.Add(new XAttribute("TargetService", TargetService));
            foreach (var xCntr in xContainers)
            {
                if (string.IsNullOrEmpty(xCntr.Val))
                    continue;
                var cElem = new XElement(
                    "Key",
                    new XAttribute("Name", xCntr.Name),
                    new XAttribute("Value", xCntr.Val)
                );
                rtElem.Add(cElem);
            }
            retDoc.Add(rtElem);
            return CryptOps.Encrypt(retDoc.ToString());
        }

        /// <summary>
        /// check if email entered is a valid one
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        internal static bool IsEmailValid(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                    return false;
                var madd = new MailAddress(email);
                var splits = email.ToString().Split(new char[] { '@' });
                if (!splits[1].Contains("."))
                    return false;
                if (splits[1].EndsWith("."))
                    return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// gets the folder
        /// to be downloaded to
        /// </summary>
        /// <returns></returns>
        internal static string GetDownloadFolder()
        {
            var downloadFolder = RegistryOps.GetDownLoadFolderFromRegistry();
            downloadFolder = Path.Combine(downloadFolder, Guid.NewGuid().ToString());
            Directory.CreateDirectory(downloadFolder);
            return downloadFolder;
        }

        /// <summary>
        /// gets the list of old C1Licenses
        /// </summary>
        /// <returns></returns>
        internal static string[] GetInstalledKeyList()
        {
            try
            {
                var licenseBts = Properties.Resources.C1LicenseActivation;
                var asm = Assembly.Load(licenseBts, null);
                var type = asm?.GetType("C1LicenseActivation.QueryKeys");
                if (type != null)
                {
                    var bf = BindingFlags.Static | BindingFlags.Public;
                    var mi = type.GetMethod("GetInstalledKeys", bf);
                    if (mi != null)
                    {
                        return mi.Invoke(null, new object[] { true }) as string[];
                    }
                }
            }
            catch { }
            return null;
        }

        /// <summary>
        /// populates the checkBox for install options
        /// </summary>
        internal static InstallOption PopulateInstallOptions(
            InstallOption installOption,
            string frameWorkString,
            EditionInstallationStatus installationStatus,
            string defaultCheckFrameWorks
        )
        {
            if (!string.IsNullOrEmpty(frameWorkString))
            {
                var splits = frameWorkString
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .OrderByDescending(s => s);
                var frameWorkPairs = App
                    .Current.Resources["EditionFrameWorks"]
                    .ToString()
                    .Split(new char[] { ';' })
                    .ToList();
                var defaultCheckFrameWorksSplits = defaultCheckFrameWorks?.Split(
                    new char[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries
                );
                if (defaultCheckFrameWorksSplits != null)
                {
                    foreach (var split in splits)
                    {
                        if (frameWorkPairs.Any(p => p.StartsWith(split)))
                        {
                            var frameWorkPair = frameWorkPairs
                                .FirstOrDefault(p => p.StartsWith(split))
                                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            var installableFrameWork = new InstallOption
                            {
                                Display = App.Current.Resources[frameWorkPair[1]].ToString(),
                                IsExpanded = true,
                                IsSelected = false,
                                InstallOptions = null,
                                Level = 1,
                                IsChecked =
                                    installationStatus.FrameWorkInstalled?.Count() > 0
                                        ? installationStatus.FrameWorkInstalled.Contains(
                                            frameWorkPair[0]
                                        )
                                        : defaultCheckFrameWorksSplits.Contains(frameWorkPair[0]),
                                Tag = frameWorkPair[2],
                            };
                            installOption.InstallOptions.Add(installableFrameWork);
                        }
                    }
                }
            }
            installOption.InstallOptions.Add(
                new InstallOption
                {
                    Display = App.Current.Resources["InstallSmplsTxt"].ToString(),
                    Level = 1,
                    IsChecked =
                        installationStatus.InstallationState == InstallationStates.NotInstalled
                            ? true
                            : installationStatus.IsSamplesInstalled,
                    IsExpanded = false,
                    IsSelected = false,
                    Tag = "0",
                }
            );
            return installOption;
        }

        /// <summary>
        /// adds to an observablecollection
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="item"></param>
        internal static void AddToCollection<T>(ObservableCollection<T> collection, T item)
        {
            if (!collection.Contains(item))
            {
                collection.Add(item);
            }
        }

        /// <summary>
        /// sends installation info to server
        /// </summary>
        internal static void SendInstallationInfoToServer(List<Activity> activities)
        {
            var machineInfo = new S1MachineInfo
            {
                MachineID = RegistryOps.GetMachineID(),
                OS = RegistryOps.GetSendMcInfoFromRegistry()
                    ? new Microsoft.VisualBasic.Devices.ComputerInfo().OSFullName
                    : "",
                VS = RegistryOps.GetSendMcInfoFromRegistry() ? BuildVSVersionString() : "",
                Source = App.Current.Resources["dataUploaderStr"].ToString(),
                SourceVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString(),
                LogUsageData = RegistryOps.GetLoggingFromRegistry(),
                CustomerId = RegistryOps.GetCustomerID(out string c, out string s),
                Mode = 1,
            };

            var transactions = activities
                ?.Where(activity => activity?.Type == 1)
                .Select(activity => new S1Transaction
                {
                    Action = "Installation",
                    ProductSKU = activity.ProductSKU,
                    ProductVersion = activity.Version,
                    FrameWorks = activity.FrameWorks,
                    Success = true,
                })
                .ToList();

            if (!transactions.Any())
                return;
            machineInfo.Transactions = transactions;
            Task.Factory.StartNew(() =>
            {
                ServiceOneInteractionOps.UpdateMachineInfo(machineInfo);
            });
        }

        /// <summary>
        /// gets the visual studio installed in the machine
        /// to a string
        /// </summary>
        /// <returns></returns>
        static string BuildVSVersionString()
        {
            string vsVersionString = string.Empty;
            VsOps.PopulateVsDirectories();
            var vsVersions = new List<string>();

            if (!string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k10ide")))
                vsVersions.Add("10.0");

            if (!string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k12ide")))
                vsVersions.Add("11.0");

            if (!string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k13ide")))
                vsVersions.Add("12.0");

            if (!string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k15ide")))
                vsVersions.Add("14.0");

            if (!string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k17ide")))
                vsVersions.Add("15.0");

            if (
                !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k19prvextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k19comuextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k19entextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k19proextensions"))
            )
                vsVersions.Add("16.0");

            if (
                !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22prvextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22proextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22comuextensions"))
                || !string.IsNullOrEmpty(DirectoryOps.DecodeBaseDirectory("vs2k22entextensions"))
            )
                vsVersions.Add("17.0");

            if (vsVersions.Any())
            {
                vsVersionString = string.Join(",", vsVersions);
            }

            return vsVersionString;
        }

        /// <summary>
        /// writes the performed activities
        /// to a file
        /// </summary>
        /// <param name="operationActivities"></param>
        internal static void LogActivitiesInMachineFile(List<Activity> operationActivities)
        {
            try
            {
                /// https://grapecity.atlassian.net/browse/C1-7304
                var activityFolder = System.IO.Path.Combine(
                    new string[]
                    {
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "GrapeCity",
                    }
                );

                if (!Directory.Exists(activityFolder))
                    Directory.CreateDirectory(activityFolder);
                var activityFile = System.IO.Path.Combine(
                    new string[]
                    {
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "GrapeCity",
                        "c1act.c1json",
                    }
                );
                var activities = new List<Activity>();
                if (File.Exists(activityFile))
                {
                    var existingText = CryptOps.Decrypt(
                        File.ReadAllText(activityFile, Encoding.UTF8)
                    );
                    try
                    {
                        activities = JsonConvert.DeserializeObject<List<Activity>>(
                            JObject.Parse(existingText)["Activities"].ToString()
                        );
                    }
                    catch { }
                    try
                    {
                        activities.AddRange(
                            JsonConvert.DeserializeObject<List<Activity>>(existingText)
                        );
                    }
                    catch { }
                }
                foreach (var activity in operationActivities)
                {
                    activities.Add(activity);
                }
                File.WriteAllText(
                    activityFile,
                    CryptOps.Encrypt(JsonConvert.SerializeObject(activities)),
                    Encoding.UTF8
                );
            }
            catch { }
        }

        /// <summary>
        /// performs some common actions
        /// needs for installation
        /// </summary>
        internal static void PerformCommonInstallationActivities(
            List<FallBackFolder> fallbackFolders,
            string controlPanelData
        )
        {
            try
            {
                if (!RegistryOps.GetLoggingFromRegistry(false))
                {
                    var delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("comnfls"),
                            "ComponentOne Shared",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }

                    delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("vs2k17extensions"),
                            "MESCIUS",
                            "ComponentOne",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }

                    delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("vs2k19proextensions"),
                            "MESCIUS",
                            "ComponentOne",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }

                    delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("vs2k19entextensions"),
                            "MESCIUS",
                            "ComponentOne",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }

                    delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("vs2k19prvextensions"),
                            "MESCIUS",
                            "ComponentOne",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }

                    delDirectory = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("vs2k19comuextensions"),
                            "MESCIUS",
                            "ComponentOne",
                            "UserExperience",
                        }
                    );
                    try
                    {
                        if (Directory.Exists(delDirectory))
                        {
                            Directory.Delete(delDirectory, true);
                        }
                    }
                    catch { }
                }
            }
            catch { }
            try
            {
                File.Delete(@"C:\Users\Public\Desktop\Component One.lnk");
            }
            catch { }

            try
            {
                RemoveC1NugetFromAppdataConfig();
            }
            catch { }

            try
            {
                AddC1NugetConfig(fallbackFolders);
            }
            catch { }

            try
            {
                DeleteOldC1Directories();
            }
            catch { }

            try
            {
                Update60Solutions();
            }
            catch { }

            try
            {
                UpdateVisualStudioExtensionsFile();
            }
            catch { }

            try
            {
                SetPermissionsOnC1Extension();
            }
            catch { }

            DeleteEmptySamplesDirectory();

            RegistryOps.AddNugetPath();

            RegistryOps.RemoveC1StudiosControlPanelEntry();

            DirectoryOps.SetAccessToDirectory(@"C:\ProgramData\GrapeCity\gclm");

            LicenseOps.AddEvalKey();

            AddToControlPanel(controlPanelData);
            RegistryOps.SetFullVersion();

            AddDeskTopShortCut();

            ShellOps.RefreshDeskTop();
        }

        /// <summary>
        /// deletes the subdirectories in the Samples directory
        /// if they donot contain files.
        /// </summary>
        static void DeleteEmptySamplesDirectory()
        {
            var samplesDirectory = string.Empty;
            try
            {
                samplesDirectory = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory("mydocuments1"),
                        "ComponentOne Samples",
                    }
                );
                foreach (var subDir in Directory.GetDirectories(samplesDirectory))
                {
                    if (Directory.GetFiles(subDir, "*.*", SearchOption.AllDirectories).Count() > 0)
                        continue;
                    DirectoryOps.DeleteDirectory(subDir);
                }
            }
            catch { }

            try
            {
                samplesDirectory = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory("mydocuments"),
                        "ComponentOne Samples",
                    }
                );
                foreach (var subDir in Directory.GetDirectories(samplesDirectory))
                {
                    if (Directory.GetFiles(subDir, "*.*", SearchOption.AllDirectories).Count() > 0)
                        continue;
                    DirectoryOps.DeleteDirectory(subDir);
                }
            }
            catch { }
        }

        static void SendMessage(
            Action<MessageArgWithPercent> progresseventHandler,
            int total,
            int current
        )
        {
            var percentage = Convert.ToInt32(
                (Convert.ToDouble(current) / Convert.ToDouble(total)) * 100
            );
            progresseventHandler?.Invoke(
                new MessageArgWithPercent
                {
                    Message = App.Current.Resources["UnInstCommonTxt"].ToString(),
                    Percentage = percentage,
                }
            );
        }

        /// <summary>
        /// performs common actions
        /// needs for uninstallation
        /// </summary>
        internal static bool PerformCommonUninstallationActivities(
            Action<MessageArgWithPercent> progresseventHandler,
            out string errorMessage
        )
        {
            int totalActions = 14;
            int currentAction = 1;
            SendMessage(progresseventHandler, totalActions, currentAction);

            if (!DeleteC1Directories(out errorMessage))
                return false;
            DeleteMesciusDirectories();

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            RegistryOps.RemoveNugetPath();

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            RemoveC1NugetFromAppdataConfig();

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            var ngConfigDir = Path.Combine(
                new string[] { DirectoryOps.DecodeBaseDirectory("pgmfls1"), "NuGet", "Config" }
            );

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);
            try
            {
                File.Delete(Path.Combine(ngConfigDir, "ComponentOne.config"));
            }
            catch { }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            try
            {
                var spth = Path.Combine(
                    new[]
                    {
                        DirectoryOps.DecodeBaseDirectory("pgmdata"),
                        @"Microsoft\Windows\Start Menu\Programs",
                        "ComponentOne.lnk",
                    }
                );
                if (File.Exists(spth))
                {
                    File.Delete(spth);
                }
            }
            catch { }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            try
            {
                File.Delete(
                    Path.Combine(DirectoryOps.DecodeBaseDirectory("desktop"), "Component One.lnk")
                );
            }
            catch { }

            try
            {
                File.Delete(
                    Path.Combine(DirectoryOps.DecodeBaseDirectory("desktop"), "ComponentOne.lnk")
                );
            }
            catch { }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            RegistryOps.DeleteC1SettingsRegistry(out string err);
            RegistryOps.DeleteC1UsageDataSettings();

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            RegistryOps.RemoveFullVersion();

            if (
                !RegistryOps.RemoveUninstallRegistry(
                    App.Current.Resources["controlPanelRegName"].ToString(),
                    out errorMessage
                )
            )
                return false;

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            try
            {
                var pgmFlder = Path.Combine(
                    new[]
                    {
                        DirectoryOps.DecodeBaseDirectory("pgmdata"),
                        "Package Cache",
                        "{60F081A4-1599-4305-86FB-B27BFC0D8F38}",
                    }
                );

                if (Directory.Exists(pgmFlder))
                    DirectoryOps.DeleteDirectory(pgmFlder);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            try
            {
                UpdateVisualStudioExtensionsFile();
            }
            catch { }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            RegistryOps.RemoveUID();

            try
            {
                var dskTopShtCut = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    "ComponentOneControlPanel.lnk"
                );
                if (File.Exists(dskTopShtCut))
                    File.Delete(dskTopShtCut);
            }
            catch { }

            currentAction++;
            SendMessage(progresseventHandler, totalActions, currentAction);

            try
            {
                var stMenuShtCut =
                    @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\ComponentOneControlPanel.lnk";
                if (File.Exists(stMenuShtCut))
                    File.Delete(stMenuShtCut);
            }
            catch { }
            return true;
        }

        /// <summary>
        /// Deletes C1 directories
        /// </summary>
        static bool DeleteC1Directories(out string error)
        {
            error = "";
            var baseDirectories = new[]
            {
                "mydocuments",
                "mydocuments1",
                "mydocuments2",
                "pgmfls",
                "pgmfls1",
                "pgmfls2",
                "comnfls",
                "vs2k22prvextensions",
                "VS2K22PROExtensions",
                "VS2K22COMUExtensions",
                "VS2K22ENTExtensions",
                "vs2k19prvextensions",
                "vs2k19comuextensions",
                "vs2k19entextensions",
                "vs2k19proextensions",
                "vs2k17extensions",
                "vs2k15extensions",
                "vs2k13extensions",
                "vs2k12extensions",
                "vs2k10extensions",
            };
            var pathsToDelete = new[]
            {
                new[] { "ComponentOne Samples" },
                new[] { "ComponentOne" },
                new[] { "MESCIUS", "ComponentOne" },
                new[] { "ComponentOne Shared" },
                new[] { "ComponentOne Icons" },
            };
            foreach (var baseDir in baseDirectories)
            {
                try
                {
                    var directoryToDelete = DirectoryOps.DecodeBaseDirectory(baseDir);
                    if (string.IsNullOrEmpty(directoryToDelete))
                        continue;
                    foreach (var path in pathsToDelete)
                    {
                        var combinedPath = Path.Combine(
                            new[] { directoryToDelete }.Concat(path).ToArray()
                        );
                        if (Directory.Exists(combinedPath))
                        {
                            if (!DirectoryOps.DeleteDirectory(combinedPath))
                                throw new Exception(
                                    string.Format(
                                        App.Current.Resources["ErrCmnDirTxt"].ToString(),
                                        combinedPath
                                    )
                                );
                        }
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Deletes Mescius directories
        /// </summary>
        static void DeleteMesciusDirectories()
        {
            var baseDirectories = new[]
            {
                "mydocuments",
                "mydocuments1",
                "mydocuments2",
                "pgmfls",
                "pgmfls1",
                "pgmfls2",
                "comnfls",
                "vs2k22prvextensions",
                "VS2K22PROExtensions",
                "VS2K22COMUExtensions",
                "VS2K22ENTExtensions",
                "vs2k19prvextensions",
                "vs2k19comuextensions",
                "vs2k19entextensions",
                "vs2k19proextensions",
                "vs2k17extensions",
                "vs2k15extensions",
                "vs2k13extensions",
                "vs2k12extensions",
                "vs2k10extensions",
            };
            foreach (var baseDir in baseDirectories)
            {
                try
                {
                    var directoryToDelete = DirectoryOps.DecodeBaseDirectory(baseDir);
                    if (string.IsNullOrEmpty(directoryToDelete))
                        continue;
                    directoryToDelete = Path.Combine(directoryToDelete, "MESCIUS");
                    if (
                        Directory
                            .GetFiles(directoryToDelete, "*.*", SearchOption.AllDirectories)
                            ?.Count() == 0
                    )
                        DirectoryOps.DeleteDirectory(directoryToDelete);
                }
                catch (Exception ex) { }
            }
        }

        static void AddDeskTopShortCut()
        {
            var desktopShortCut = new ShortCut
            {
                Icon = "C1UniversalIcon.ico",
                LongName = "ComponentOneControlPanel",
                TargetBase = "pgmdata",
                TargetDirectory = @"Package Cache\{60F081A4-1599-4305-86FB-B27BFC0D8F38}",
                TargetName = "ComponentOneControlPanel.exe",
                LocationBase = "DeskTop",
                LocationDirectory = ".",
            };
            desktopShortCut.InstallShortCut();
        }

        /// <summary>
        /// Deposits the required assemblies
        /// </summary>
        static void ExtractRequiredAssemblies(string directory)
        {
            var neededAssembly = Path.Combine(directory, "Newtonsoft.Json.dll");
            try
            {
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.Newtonsoft_Json
                );
            }
            catch { }

            try
            {
                neededAssembly = Path.Combine(directory, "C1.WPF.4.6.2.dll");
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_4_6_2
                );
            }
            catch { }

            try
            {
                neededAssembly = Path.Combine(directory, "C1.WPF.Theming.4.6.2.dll");
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Theming_4_6_2
                );
            }
            catch { }

            try
            {
                neededAssembly = Path.Combine(directory, "C1.WPF.Theming.Office2016.4.6.2.dll");
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Theming_Office2016_4_6_2
                );
            }
            catch { }

            try
            {
                neededAssembly = Path.Combine(directory, "C1.WPF.Tile.4.6.2.dll");
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_WPF_Tile_4_6_2
                );
            }
            catch { }

            try
            {
                neededAssembly = Path.Combine(directory, "C1.C1Zip.2.dll");
                if (File.Exists(neededAssembly))
                    File.Delete(neededAssembly);
                File.WriteAllBytes(
                    neededAssembly,
                    ComponentOneControlPanel.Properties.Resources.C1_C1Zip_2
                );
            }
            catch { }
        }

        /// <summary>
        /// Adds the application to Windows Control Panel
        ///Programs and Features
        /// </summary>
        static void AddToControlPanel(string controlPanelData)
        {
            try
            {
                var currentInstance = Assembly.GetExecutingAssembly().Location;
                var currentVersion = FileVersionInfo.GetVersionInfo(currentInstance).FileVersion;
                var currentInstanceHash = GetShaHash(currentInstance);

                var depositedInstanceHash = "";
                var depositFolder = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory("pgmdata"),
                        "Package Cache",
                        "{60F081A4-1599-4305-86FB-B27BFC0D8F38}",
                    }
                );
                if (!Directory.Exists(depositFolder))
                    Directory.CreateDirectory(depositFolder);
                if (!string.IsNullOrEmpty(controlPanelData))
                    File.WriteAllText(
                        Path.Combine(depositFolder, "c1ControlPanel.json"),
                        controlPanelData
                    );
                var controlPanelExe = Path.Combine(depositFolder, "ComponentOneControlPanel.exe");

                if (File.Exists(controlPanelExe))
                {
                    depositedInstanceHash = GetShaHash(controlPanelExe);
                }

                if (depositedInstanceHash != currentInstance)
                {
                    File.Copy(currentInstance, controlPanelExe, true);
                    File.Copy(currentInstance + ".config", controlPanelExe + ".config", true);
                    var iconPath = Path.Combine(depositFolder, "C1UniversalIcon.ico");
                    if (File.Exists(iconPath))
                        File.Delete(iconPath);
#if EN
                    using (var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write))
                    {
                        Properties.Resources.C1UniversalIcon.Save(fs);
                    }
                    var updaterPath = Path.Combine(
                        depositFolder,
                        "ComponentOneControlPanelUpdater.exe"
                    );
                    if (File.Exists(updaterPath))
                        File.Delete(updaterPath);
                    File.WriteAllBytes(
                        updaterPath,
                        Properties.Resources.ComponentOneControlPanelUpdater
                    );
#elif KR
                    using (var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write))
                    {
                        Properties.Resources.C1UniversalIcon.Save(fs);
                    }
                    var updaterPath = Path.Combine(
                        depositFolder,
                        "ComponentOneControlPanelUpdater.exe"
                    );
                    if (File.Exists(updaterPath))
                        File.Delete(updaterPath);
                    File.WriteAllBytes(
                        updaterPath,
                        Properties.Resources.ComponentOneControlPanelUpdater
                    );
#elif CN
                    using (var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write))
                    {
                        Properties.Resources.C1CNIcon.Save(fs);
                    }
                    var updaterPath = Path.Combine(
                        depositFolder,
                        "ComponentOneControlPanelUpdater.exe"
                    );
                    if (File.Exists(updaterPath))
                        File.Delete(updaterPath);
                    File.WriteAllBytes(
                        updaterPath,
                        Properties.Resources.ComponentOneControlPanelUpdaterCN
                    );
#elif JP
                    using (var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write))
                    {
                        Properties.Resources.C1CNIcon.Save(fs);
                    }
                    var updaterPath = Path.Combine(
                        depositFolder,
                        "ComponentOneControlPanelUpdater.exe"
                    );
                    if (File.Exists(updaterPath))
                        File.Delete(updaterPath);
                    File.WriteAllBytes(
                        updaterPath,
                        Properties.Resources.ComponentOneControlPanelUpdaterCN
                    );
#endif

                    ExtractRequiredAssemblies(depositFolder);

#if Offline
                    if (Environment.CurrentDirectory != depositFolder)
                    {
                        var productsZipFile = Path.Combine(depositFolder, "Product.7z");
                        var currentZipFile = Path.Combine(
                            Environment.CurrentDirectory,
                            "Product.7z"
                        );

                        if (!File.Exists(productsZipFile))
                        {
                            File.Copy(currentZipFile, productsZipFile);
                        }
                        else
                        {
                            var zpba = File.ReadAllBytes(currentZipFile);
                            var zpnewfileHash = "";
                            using (
                                SHA256CryptoServiceProvider sha1 = new SHA256CryptoServiceProvider()
                            )
                            {
                                zpnewfileHash = BitConverter
                                    .ToString(sha1.ComputeHash(zpba))
                                    .Replace("-", string.Empty);
                            }
                            var zpexistingFileHash = "";
                            var zpba1 = File.ReadAllBytes(productsZipFile);
                            using (
                                SHA256CryptoServiceProvider sha1 = new SHA256CryptoServiceProvider()
                            )
                            {
                                zpexistingFileHash = BitConverter
                                    .ToString(sha1.ComputeHash(zpba1))
                                    .Replace("-", string.Empty);
                            }
                            if (zpexistingFileHash != zpnewfileHash)
                            {
                                File.Copy(currentZipFile, productsZipFile, true);
                            }
                        }
                    }
#endif
                    RegistryOps.MakeControlPanelEntry(
                        currentVersion,
                        "ComponentOneControlPanel",
                        controlPanelExe,
                        Path.Combine(depositFolder, "C1UniversalIcon.ico")
                    );
                }
            }
            catch { }
        }

        /// <summary>
        /// sets permissions on the C1Extensions directory
        /// </summary>
        internal static void SetPermissionsOnC1Extension()
        {
            string[] baseDirectories =
            {
                "vs2k22prvextensions",
                "VS2K22PROExtensions",
                "VS2K22COMUExtensions",
                "VS2K22ENTExtensions",
                "vs2k19prvextensions",
                "vs2k19comuextensions",
                "vs2k19entextensions",
                "vs2k19proextensions",
                "vs2k17extensions",
                "vs2k15extensions",
                "vs2k13extensions",
                "vs2k12extensions",
                "vs2k10extensions",
            };
            foreach (string baseDirectory in baseDirectories)
            {
                string c1ExtensionsDir = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory(baseDirectory.ToLower()),
                    "ComponentOne"
                );
                try
                {
                    if (Path.IsPathRooted(c1ExtensionsDir) && Directory.Exists(c1ExtensionsDir))
                        SetPermissionsOnC1Extension(c1ExtensionsDir);
                }
                catch { }

                c1ExtensionsDir = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory(baseDirectory.ToLower()),
                        "MESCIUS",
                        "ComponentOne",
                    }
                );
                try
                {
                    if (Path.IsPathRooted(c1ExtensionsDir) && Directory.Exists(c1ExtensionsDir))
                        SetPermissionsOnC1Extension(c1ExtensionsDir);
                }
                catch { }
            }
        }

        /// <summary>
        /// sets permissions all subdirectories
        /// </summary>
        /// <param name="extensiondir"></param>
        static void SetPermissionsOnC1Extension(string extensiondir)
        {
            var subDirs = Directory
                .GetDirectories(extensiondir, "*.*", SearchOption.AllDirectories)
                ?.ToList();
            if (subDirs?.Count() > 0)
            {
                foreach (var subDir in subDirs)
                    DirectoryOps.SetAccessToDirectory(subDir);
            }
        }

        /// <summary>
        /// updates some samples
        /// to open in VS 2022
        /// </summary>
        internal static void Update60Solutions()
        {
            try
            {
                var c1SamplesFolders = RegistryOps.GetC1SampleDirectoriesFromRegistry();
                if (c1SamplesFolders.Count() == 0)
                    return;
                foreach (var c1SampleFolder in c1SamplesFolders)
                {
                    try
                    {
                        var slnFls = Directory
                            .GetFiles(c1SampleFolder, "*.sln", SearchOption.AllDirectories)
                            .Where(s => s.Split(Path.DirectorySeparatorChar).Contains("v6.0"));
                        foreach (var slnFl in slnFls)
                        {
                            try
                            {
                                var lns = File.ReadAllLines(slnFl, Encoding.UTF8);
                                var modified = false;
                                for (var cnt = 0; cnt < lns.Length; cnt++)
                                {
                                    var lnTxt = lns[cnt];
                                    if (
                                        lnTxt.Trim().StartsWith("# Visual Studio Version")
                                        && !lnTxt.Trim().EndsWith("17")
                                    )
                                    {
                                        lns[cnt] = "# Visual Studio Version 17";
                                        modified = true;
                                        break;
                                    }
                                }
                                if (modified)
                                {
                                    File.WriteAllLines(slnFl, lns, Encoding.UTF8);
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        /// <summary>
        /// adds C1 package source directory
        /// to nuget.config
        /// </summary>
        static void AddC1NugetConfig(List<FallBackFolder> fallbackFolders)
        {
            try
            {
                var ngDir = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory("pgmfls1"),
                        "ComponentOne",
                        "Packages",
                    }
                );
#if EN
                ngDir = Path.Combine(
                    new string[]
                    {
                        DirectoryOps.DecodeBaseDirectory("pgmfls1"),
                        "MESCIUS",
                        "ComponentOne",
                        "Packages",
                    }
                );
#endif
                if (Directory.GetFiles(ngDir, "*.nupkg")?.Count() == 0)
                    return;
                var ngConfigDir = Path.Combine(
                    new string[] { DirectoryOps.DecodeBaseDirectory("pgmfls1"), "NuGet", "Config" }
                );
                if (!Directory.Exists(ngConfigDir))
                    Directory.CreateDirectory(ngConfigDir);
                var doc = new XDocument();
                doc.Add(new XElement("configuration"));
                var pkgSource = new XElement("packageSources");
                pkgSource.Add(
                    new XElement(
                        "add",
                        new XAttribute("key", "ComponentOne Local"),
                        new XAttribute("value", ngDir)
                    )
                );
                doc.Root.Add(pkgSource);
                if (fallbackFolders?.Count > 0)
                {
                    var fallBacks = new List<XElement>();
                    foreach (var fallbackFolder in fallbackFolders)
                    {
                        try
                        {
                            var pth = DirectoryOps.DecodeBaseDirectory(fallbackFolder.Base);
                            if (!Directory.Exists(pth))
                                continue;
                            pth = Path.Combine(pth, fallbackFolder.Path);
                            if (!Directory.Exists(pth))
                                continue;
                            var elem = new XElement(
                                "add",
                                new XAttribute("key", fallbackFolder.Key),
                                new XAttribute("value", pth + @"\")
                            );
                            fallBacks.Add(elem);
                        }
                        catch { }
                    }
                    if (fallBacks.Count() > 0)
                    {
                        var flBackElem = new XElement("fallbackPackageFolders");
                        foreach (var flBk in fallBacks)
                        {
                            flBackElem.Add(flBk);
                        }
                        doc.Root.Add(flBackElem);
                    }
                }
                doc.Save(Path.Combine(ngConfigDir, "ComponentOne.config"));
            }
            catch { }
        }

        static void RemoveC1NugetFromAppdataConfig()
        {
            try
            {
                var nugtcnfgFl = Path.Combine(
                    new string[]
                    {
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "NuGet",
                        "NuGet.Config",
                    }
                );
                if (File.Exists(nugtcnfgFl))
                {
                    var nugetDoc = XDocument.Parse(File.ReadAllText(nugtcnfgFl, Encoding.UTF8));
                    nugetDoc
                        .Root.Descendants(nugetDoc.Root.GetDefaultNamespace() + "packageSources")
                        ?.FirstOrDefault()
                        ?.Descendants("add")
                        .Where(a => a.Attribute("key").Value == "ComponentOne Local")
                        .FirstOrDefault()
                        .Remove();
                    nugetDoc.Save(nugtcnfgFl, SaveOptions.None);
                }
            }
            catch { }
        }

        /// <summary>
        /// deleting old C1 extensions if present
        /// caters directory changes to install to
        /// MESCIUS folder
        /// </summary>
        static void DeleteOldC1Directories()
        {
#if CN
            return;
#elif JP
            return;
#endif
            string[] baseDirectories =
            {
                "vs2k22prvextensions",
                "VS2K22PROExtensions",
                "VS2K22COMUExtensions",
                "VS2K22ENTExtensions",
                "vs2k19prvextensions",
                "vs2k19comuextensions",
                "vs2k19entextensions",
                "vs2k19proextensions",
                "vs2k17extensions",
                "vs2k15extensions",
                "vs2k13extensions",
                "vs2k12extensions",
                "vs2k10extensions",
            };
            foreach (string baseDirectory in baseDirectories)
            {
                string oldDir = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory(baseDirectory.ToLower()),
                    "ComponentOne"
                );
                DirectoryOps.DeleteDirectory(oldDir);
            }
        }

        /// <summary>
        /// updates VS 2022
        /// by calling devenv.exe
        /// </summary>
        internal static void UpdateVisualStudioConfiguration()
        {
            string[] baseDirectories =
            {
                "vs2k22prvide",
                "vs2k22proide",
                "vs2k22comuide",
                "vs2k22entide",
            };
            var processes = new List<Process>();
            foreach (string baseDirectory in baseDirectories)
            {
                try
                {
                    string devEnv = Path.Combine(
                        DirectoryOps.DecodeBaseDirectory(baseDirectory.ToLower()),
                        "devenv.exe"
                    );
                    if (File.Exists(devEnv))
                    {
                        var process = new Process();
                        var startInfo = new ProcessStartInfo
                        {
                            FileName = devEnv,
                            Arguments = "/updateconfiguration",
                        };
                        startInfo.CreateNoWindow = Properties.Settings.Default.DisplayUnZip;
                        startInfo.WindowStyle = Properties.Settings.Default.DisplayUnZip
                            ? ProcessWindowStyle.Normal
                            : ProcessWindowStyle.Hidden;
                        process.StartInfo = startInfo;
                        process.Start();
                        processes.Add(process);
                    }
                }
                catch { }
            }
            foreach (var process in processes)
            {
                process.WaitForExit();
            }
        }

        /// <summary>
        /// updates the extensions.configuration file
        /// to reflect the installed extensions in VS
        /// </summary>
        internal static void UpdateVisualStudioExtensionsFile()
        {
            string[] baseDirectories =
            {
                "vs2k22prvextensions",
                "VS2K22PROExtensions",
                "VS2K22COMUExtensions",
                "VS2K22ENTExtensions",
                "vs2k19prvextensions",
                "vs2k19comuextensions",
                "vs2k19entextensions",
                "vs2k19proextensions",
                "vs2k17extensions",
                "vs2k15extensions",
                "vs2k13extensions",
                "vs2k12extensions",
                "vs2k10extensions",
            };
            foreach (string baseDirectory in baseDirectories)
            {
                try
                {
                    string extensionsFile = Path.Combine(
                        DirectoryOps.DecodeBaseDirectory(baseDirectory.ToLower()),
                        "extensions.configurationchanged"
                    );
                    File.SetLastWriteTime(extensionsFile, DateTime.Now);
                }
                catch { }
            }
        }

        /// <summary>
        /// changes paths in report
        /// it is an legacy op
        /// </summary>
        /// <param name="fxDb"></param>
        internal static void ModifyC1ReportsDataPath(string downloadFolder)
        {
            try
            {
                var fxDb = Path.Combine(downloadFolder, "fixdb.exe");
                if (!File.Exists(fxDb))
                    File.WriteAllBytes(fxDb, Properties.Resources.FixRDNW);
                var rpDr = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory("mydocuments"),
                    @"ComponentOne Samples\WinForms\C1Report"
                );
                var cmndbpth = @"ComponentOne Samples\Common";
                Process process = new Process();
                process.EnableRaisingEvents = true;
                ProcessStartInfo startinfo = new ProcessStartInfo();
                startinfo.CreateNoWindow = !Properties.Settings.Default.DisplayUnZip;
                startinfo.WindowStyle = Properties.Settings.Default.DisplayUnZip
                    ? ProcessWindowStyle.Normal
                    : ProcessWindowStyle.Hidden;
                startinfo.FileName = fxDb;
                startinfo.Arguments = "-dir \"" + rpDr + "\"";
                startinfo.Arguments += " -dbfile \"c1nwind.mdb\"";
                startinfo.Arguments += " -mydoc";
                startinfo.Arguments += " -newpath \"" + cmndbpth + "\"";
                process.StartInfo = startinfo;
                process.Start();
                process.WaitForExit();
            }
            catch { }
        }

        /// <summary>
        /// checks if any msi is not installing
        /// </summary>
        /// <param name="maxWaitTime"></param>
        /// <returns></returns>
        internal static bool IsMsiExecFree(TimeSpan maxWaitTime)
        {
            //var msiProcess= Process.GetProcessesByName("msiexec");
            //if (msiProcess.Length > 0) return false;
            const string installerServiceMutexName = "Global\\_MSIExecute";
            Mutex msiExecuteMutex = null;
            var isMsiExecFree = false;

            try
            {
                msiExecuteMutex = Mutex.OpenExisting(
                    installerServiceMutexName,
                    MutexRights.Synchronize
                );
                isMsiExecFree = msiExecuteMutex.WaitOne(maxWaitTime, false);
            }
            catch (WaitHandleCannotBeOpenedException)
            {
                // Mutex doesn't exist, do nothing
                isMsiExecFree = true;
            }
            catch (ObjectDisposedException)
            {
                // Mutex was disposed between opening it and attempting to wait on it, do nothing
                isMsiExecFree = true;
            }
            finally
            {
                if (msiExecuteMutex != null && isMsiExecFree)
                    msiExecuteMutex.ReleaseMutex();
            }

            return isMsiExecFree;
        }

        /// <summary>
        /// checks if there are
        /// no running instances of visual studio
        /// </summary>
        /// <returns></returns>
        internal static bool IsVSClosed()
        {
#if DEBUG
            return true;
#endif
            var processNames = new[]
            {
                "devenv",
                "VCSExpress",
                "VBExpress",
                "WDExpress",
                "VWDExpress",
            };

            return !processNames.Any(processName =>
                Process.GetProcessesByName(processName).Length > 0
            );
        }

        /// <summary>
        /// gets hash of text/file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="content">whether to read the text or the file itself</param>
        /// <returns></returns>
        internal static string GetShaHash(string file, bool content = false)
        {
            try
            {
                if (!content)
                {
                    var fileHash = File.ReadAllBytes(file);
                    using (SHA256CryptoServiceProvider sha1 = new SHA256CryptoServiceProvider())
                    {
                        return BitConverter
                            .ToString(sha1.ComputeHash(fileHash))
                            .Replace("-", string.Empty);
                    }
                }
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(File.ReadAllText(file, Encoding.UTF8))
                    );
                    StringBuilder builder = new StringBuilder();
                    foreach (byte b in bytes)
                    {
                        builder.Append(b.ToString("x2"));
                    }
                    return builder.ToString();
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
