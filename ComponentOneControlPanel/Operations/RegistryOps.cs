using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Containers;
using Microsoft.Win32;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    internal class RegistryOps
    {
        internal static event EventHandler LogGenerated;
        static Log _operationLog;

        /// <summary>
        /// deletes the registry entry
        /// that is set for sending usagedata
        /// </summary>
        internal static void DeleteC1UsageDataSettings()
        {
            try
            {
                var rtStr = @"Software\ComponentOne";
                var reg = Registry.CurrentUser.OpenSubKey(rtStr, true);
                reg.DeleteSubKey("UserExperience");
            }
            catch { }
        }

        /// <summary>
        /// sets whether or not the installer will
        /// send across data about installed VS and the OS of the machine
        /// </summary>
        /// <param name="usedForUserInput"></param>
        /// <returns></returns>
        internal static bool GetSendMcInfoFromRegistry(bool usedForUserInput = false)
        {
            try
            {
                var rtStr = @"Software\ComponentOne\UserExperience";
                var reg = Registry.CurrentUser.OpenSubKey(rtStr, false);
                if (reg != null)
                    return bool.Parse(reg.GetValue("SendMcInfo").ToString());
            }
            catch
            {
                return usedForUserInput;
            }
            return usedForUserInput ? true : false;
        }

        /// <summary>
        /// sets whether or not to transmit
        /// machine info to server
        /// </summary>
        /// <param name="send"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static bool SetSendMcInRegistry(bool send, out string error)
        {
            error = "";

            try
            {
                var rtStr = @"Software\ComponentOne\UserExperience";
                var reg = Registry.CurrentUser.OpenSubKey(rtStr, true);
                if (reg != null)
                {
                    reg.SetValue("SendMcInfo", send);
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return false;
        }

        /// <summary>
        /// Gets whether or not to send
        /// userexperience data to server
        /// when in the initial screen it will be set to true
        /// </summary>
        /// <returns></returns>
        internal static bool GetLoggingFromRegistry(bool usedForUserInput = false)
        {
            try
            {
                var rtStr = @"Software\ComponentOne\UserExperience";
                var reg = Registry.CurrentUser.OpenSubKey(rtStr, false);
                if (reg != null)
                    return Convert.ToBoolean(reg.GetValue("UserExperience"));
            }
            catch
            {
                return usedForUserInput;
            }
            return usedForUserInput ? true : false;
        }

        /// <summary>
        /// Sets whether or not to send
        /// userexperience data to server
        /// when in the initial screen it will be set to true
        /// </summary>
        /// <returns></returns>
        internal static bool SetLoggingInRegistry(bool logging, out string error)
        {
            error = "";
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ComponentOne", true);
                if (c1Reg == null)
                {
                    Registry.CurrentUser.CreateSubKey(@"SOFTWARE\ComponentOne\UserExperience");
                }
                c1Reg = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\ComponentOne\UserExperience",
                    true
                );
                if (c1Reg == null)
                {
                    Registry.CurrentUser.CreateSubKey(@"SOFTWARE\ComponentOne\UserExperience");
                }
                c1Reg = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\ComponentOne\UserExperience",
                    true
                );
                if (c1Reg != null)
                {
                    c1Reg.SetValue("UserExperience", logging);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return true;
        }

        /// <summary>
        /// sets the directory to install the dlls
        /// </summary>
        /// <returns></returns>
        internal static bool SetInstallationDirectoryInRegistry(string folder, out string error)
        {
            error = string.Empty;
            try
            {
                if (!Path.IsPathRooted(folder))
                {
                    throw new Exception(App.Current.Resources["PathNotRootedTxt"].ToString());
                }
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                    DirectoryOps.SetAccessToDirectory(folder);
                }

#if JP
#elif CN
#else
                var defaultinstallationDirectory = CheckIf64()
                    ? Path.Combine(
                        new string[]
                        {
                            Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
                            "MESCIUS",
                            "ComponentOne",
                        }
                    )
                    : Path.Combine(
                        new string[]
                        {
                            Environment.GetEnvironmentVariable("ProgramFiles"),
                            "MESCIUS",
                            "ComponentOne",
                        }
                    );
                if (folder == defaultinstallationDirectory)
                    folder = new DirectoryInfo(folder).Parent.Parent.FullName;
#endif
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                reg.SetValue("PGMFLS", folder, RegistryValueKind.String);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// gets the directory to install the dlls
        /// </summary>
        /// <returns></returns>
        internal static string GetInstallationDirectoryFromRegistry(out bool inRegistry)
        {
            inRegistry = false;
            var installationDirectory = CheckIf64()
                ? Path.Combine(
                    new string[]
                    {
                        Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
                        "MESCIUS",
                        "ComponentOne",
                    }
                )
                : Path.Combine(
                    new string[]
                    {
                        Environment.GetEnvironmentVariable("ProgramFiles"),
                        "MESCIUS",
                        "ComponentOne",
                    }
                );
            var defaultinstallationDirectory = CheckIf64()
                ? Environment.GetEnvironmentVariable("ProgramFiles(x86)")
                : Environment.GetEnvironmentVariable("ProgramFiles");
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    try
                    {
                        var val = reg.GetValue("PGMFLS");
                        if (val != null && !string.IsNullOrEmpty(val.ToString()))
                            inRegistry = true;
                    }
                    catch { }
                    if (reg.GetValue("PGMFLS").ToString() == defaultinstallationDirectory)
                        return installationDirectory;
                    if (string.IsNullOrEmpty(reg.GetValue("PGMFLS").ToString()))
                        return installationDirectory;
                    return reg.GetValue("PGMFLS").ToString();
                }
            }
            catch { }
            return installationDirectory;
        }

        /// <summary>
        /// sets the samples folder in registry
        ///
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static bool SetSamplesFolderInRegistry(string folder, out string error)
        {
            error = "";
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                reg.SetValue("DOCUMENTS", folder);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// gets the saved location
        /// where the samples are to be deposited
        /// </summary>
        /// <returns></returns>
        internal static string GetSamplesFolderFromRegistry(out bool inRegistry)
        {
            inRegistry = false;
            var samplesFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "ComponentOne Samples"
            );
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    samplesFolder = reg.GetValue("DOCUMENTS").ToString();
                    if (
                        samplesFolder
                        == Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                    )
                    {
                        samplesFolder = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            "ComponentOne Samples"
                        );
                    }
                    if (string.IsNullOrEmpty(samplesFolder))
                    {
                        samplesFolder = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            "ComponentOne Samples"
                        );
                        inRegistry = false;
                    }
                    else
                    {
                        inRegistry = true;
                    }
                }
            }
            catch { }
            return samplesFolder;
        }

        /// <summary>
        /// sets the location of the samples folder
        /// in registry
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static bool SetSamplesFolderinRegistry(string folder, out string error)
        {
            error = string.Empty;
            try
            {
                if (!Path.IsPathRooted(folder))
                {
                    throw new Exception(App.Current.Resources["PathNotRootedTxt"].ToString());
                }
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                    DirectoryOps.SetAccessToDirectory(folder);
                }
#if JP
#elif CN
#else
                if (
                    folder
                    == Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "ComponentOne Samples"
                    )
                )
                    folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
#endif
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                reg.SetValue("DOCUMENTS", folder);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// sets the accepted EULA version
        /// in the registry
        /// </summary>
        /// <param name="version"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static bool SetAcceptedEulaVersion(string version, out string error)
        {
            error = "";
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                if (reg != null)
                {
                    reg.SetValue("EULAAccept", true);
                    reg.SetValue("EULAAcceptVersion", version);
                }
                else
                {
                    rtStr = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                    reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                    reg.CreateSubKey("ComponentOne");
                    return SetAcceptedEulaVersion(version, out error);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// gets the version
        /// for which EULA has been accepted
        /// </summary>
        /// <returns></returns>
        internal static string GetEulaAcceptFromRegistry()
        {
            var version = "";
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    version = reg.GetValue("EULAAcceptVersion").ToString();
                }
            }
            catch { }
            return version;
        }

        /// <summary>
        /// saves the customer
        /// logged in details
        /// </summary>
        /// <param name="UID"></param>
        internal static void CreateUID(string UID)
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ComponentOne", true);
                if (c1Reg == null)
                {
                    Registry.CurrentUser.CreateSubKey(@"SOFTWARE\ComponentOne");
                }
                c1Reg = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ComponentOne", true);
                c1Reg.SetValue("UID", UID);
                c1Reg.SetValue(
                    "UsageMode",
                    (int)App.Current.Properties["ServiceConnectionType"],
                    RegistryValueKind.String
                );
            }
            catch { }
        }

        /// <summary>
        /// gets the key where the uid is to be placed
        /// </summary>
        /// <returns></returns>
        internal static string GetWebInstallerKey()
        {
            var keyval = @"Software\" + App.Current.Resources["WebInstallerReg"].ToString();
            RegistryKey key = Registry.CurrentUser.OpenSubKey(keyval, false);
            if (key != null)
            {
                try
                {
                    return key.GetValue("").ToString();
                }
                catch
                {
                    var gd = Guid.NewGuid().ToString();
                    RegistryKey sbkey = Registry.CurrentUser.OpenSubKey(keyval, true);
                    sbkey.SetValue("", gd);
                    return gd;
                }
            }
            else
            {
                RegistryKey keyrt = Registry.CurrentUser.OpenSubKey(@"Software", true);
                keyrt.CreateSubKey(App.Current.Resources["WebInstallerReg"].ToString());
                var gd = Guid.NewGuid().ToString();
                RegistryKey sbkey = Registry.CurrentUser.OpenSubKey(keyval, true);
                sbkey.SetValue("", gd);
                return gd;
            }
        }

        /// <summary>
        /// checks if the login screen needs to be displayed
        /// </summary>
        /// <param name="customerName"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        internal static bool IsLoginRequired(out string customerName, out string companyName)
        {
            customerName = companyName = "";
            var cutomerId = GetCustomerID(out customerName, out companyName);
            if (cutomerId == 0)
                return true;
            return false;
        }

        /// <summary>
        /// gets the root installation directory for an edition
        /// this can change when user chooses to change from settings
        /// </summary>
        /// <param name="controlPanelEntry"></param>
        /// <returns></returns>
        internal static string GetProgramDirectoryForEdition(string controlPanelEntry)
        {
            try
            {
                var rtStr = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                var key = Registry.LocalMachine.OpenSubKey(
                    rtStr + @"\Microsoft\Windows\CurrentVersion\Uninstall"
                );
                if (key != null && key.SubKeyCount > 0)
                {
                    foreach (var subKeyName in key.GetSubKeyNames())
                    {
                        try
                        {
                            if (Guid.TryParse(subKeyName, out Guid gd))
                                continue;
                            using (var subkey = key.OpenSubKey(subKeyName))
                            {
                                if (subkey == null)
                                    continue;
                                var publisher = subkey.GetValue("Publisher")?.ToString().ToLower();
                                if (
                                    publisher == null
                                    || (
                                        publisher != "mescius inc."
                                        && publisher != "grapecity, inc."
                                    )
                                )
                                    continue;
                                var dsplynm = subkey.GetValue("DisplayName")?.ToString();
                                if (dsplynm == null || dsplynm != controlPanelEntry)
                                    continue;
                                return subkey.GetValue("PGMFLS")?.ToString();
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
            }
            catch { }

            return string.Empty;
        }

        /// <summary>
        /// removes the registry setting for displaying
        /// the banner on the full version page
        /// </summary>
        internal static void AddFirstTimeViewed()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString(),
                    true
                );
                if (c1Reg == null)
                    return;
                c1Reg.SetValue("FirstTimeViewed", true);
            }
            catch { }
        }

        /// <summary>
        /// removes the registry setting for displaying
        /// the banner on the full version page
        /// </summary>
        internal static void RemoveFirstTimeViewed()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString(),
                    true
                );
                if (c1Reg == null)
                    return;

                c1Reg.DeleteValue("FirstTimeViewed");
            }
            catch { }
        }

        /// <summary>
        /// Checks if the full version is displayed for the first time
        /// used for displaying the banner
        /// </summary>
        internal static bool CheckIfFirstTimeViewed()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString()
                );
                if (c1Reg == null)
                    return false;

                var firstTimeViewed = c1Reg.GetValue("FirstTimeViewed");
                if (firstTimeViewed == null)
                    return false;
            }
            catch { }
            return true;
        }

        /// <summary>
        /// removes the registry value
        /// to indicate full version installation
        /// </summary>
        internal static void RemoveFullVersion()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString(),
                    true
                );
                if (c1Reg != null)
                {
                    c1Reg.DeleteValue("IsTrial");
                }
            }
            catch { }
        }

        /// <summary>
        /// updates the registry settings
        /// so that when the app is launched the next time
        /// it displays as full version
        /// </summary>
        internal static void SetFullVersion()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString(),
                    true
                );
                if (c1Reg == null)
                {
                    Registry.CurrentUser.CreateSubKey(
                        App.Current.Resources["C1RootReg"].ToString()
                    );
                    c1Reg = Registry.CurrentUser.OpenSubKey(
                        App.Current.Resources["C1RootReg"].ToString(),
                        true
                    );
                }
                c1Reg.SetValue("IsTrial", false);
            }
            catch { }
        }

        /// <summary>
        /// Checks if trial from registry
        /// </summary>
        internal static void CheckIfTrial()
        {
            try
            {
                if (App.Current.Properties["Testing"] != null)
                {
                    App.Current.Properties["IsTrial"] = true;
                    return;
                }
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString()
                );
                if (c1Reg == null)
                {
                    App.Current.Properties["IsTrial"] = true;
                    return;
                }
                var isTrial = c1Reg.GetValue("IsTrial");
                if (isTrial == null)
                {
                    App.Current.Properties["IsTrial"] = !CheckIfanyEditionInstalled();
                    return;
                }
                App.Current.Properties["IsTrial"] = bool.Parse(isTrial.ToString());
            }
            catch
            {
                App.Current.Properties["IsTrial"] = true;
            }
        }

        static bool CheckIfanyEditionInstalled()
        {
            var exstngPrdctsCntrlPnlNtries = new string[]
            {
                "ComponentOne Studio for WinForms",
                "ComponentOne Studio for WPF",
                "ComponentOne UWP",
                "ComponentOne WinUI",
                "ComponentOne Studio for MVC",
                "ComponentOne Studio for MVCCore",
                "ComponentOne Blazor",
                "ComponentOne Web API",
                "ComponentOne Xamarin Edition",
                "Xuni",
                "ComponentOne Studio for Xamarin",
                "ComponentOne MaUI",
                "ComponentOne Service Components",
                "ComponentOne IconPack",
                "ComponentOne IntelliSpell for Visual Studio",
                "ComponentOne XapOptimizer",
                "ComponentOne Studio for ActiveX",
                "ComponentOne Studio for ActiveX (x64)",
                "ComponentOne Studio for ASP.NET WebForms",
                "ComponentOne Studio for WinRT XAML 8.1",
                "ComponentOne Studio for Silverlight",
                "ComponentOne Studio for LightSwitch",
                "ComponentOne for WinForms",
                "ComponentOne for WPF",
                "ComponentOne UWP",
                "ComponentOne WinUI",
                "ComponentOne for MVC",
                "ComponentOne for MVCCore",
                "ComponentOne Blazor",
                "ComponentOne Web API",
                "ComponentOne for Xamarin",
                "ComponentOne for ASP.NET WebForms",
            };
            var queryRegistryPath = CheckIf64()
                ? @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
                : @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
            using (
                var key =
                    Registry.LocalMachine.OpenSubKey(queryRegistryPath)
                    ?? Registry.CurrentUser.OpenSubKey(queryRegistryPath)
            )
            {
                if (key != null && key.SubKeyCount > 0)
                {
                    foreach (var subKeyName in key.GetSubKeyNames())
                    {
                        try
                        {
                            if (Guid.TryParse(subKeyName, out Guid gd))
                                continue;
                            if (subKeyName == "ComponentOneControlPanel")
                                continue;
                            using (var subkey = key.OpenSubKey(subKeyName))
                            {
                                if (subkey == null)
                                    continue;
                                var publisher = subkey.GetValue("Publisher")?.ToString().ToLower();
                                if (
                                    publisher == null
                                    || (
                                        publisher != "mescius inc."
                                        && publisher != "grapecity, inc."
                                    )
                                )
                                    continue;
                                var displayName = subkey.GetValue("DisplayName")?.ToString();
                                if (displayName == null)
                                    continue;
                                if (exstngPrdctsCntrlPnlNtries.Contains(displayName))
                                    return true;
                            }
                        }
                        catch { }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// gets the customerid
        /// of the logged in customer
        /// </summary>
        /// <param name="custName"></param>
        /// <param name="custCompany"></param>
        /// <returns></returns>
        internal static int GetCustomerID(out string custName, out string custCompany)
        {
            custName = custCompany = "";
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(
                    App.Current.Resources["C1RootReg"].ToString()
                );
                if (c1Reg == null)
                    return 0;
                var uID = c1Reg.GetValue("UID");
                if (uID == null)
                    return 0;
                var UID = uID.ToString();
                if (string.IsNullOrEmpty(UID))
                    return 0;
                var decryptedText = CryptOps.Decrypt(UID);
                var doc = XDocument.Parse(decryptedText);
                if (doc.Root.Attribute("TargetService").Value == null)
                    return 0;
                if (doc.Root.Attribute("TargetService").Value != GetTargetService())
                    return 0;
                var customerID = doc
                    .Root.Descendants("Key")
                    ?.Where(k => k.Attribute("Name").Value == "CustomerID")
                    ?.FirstOrDefault()
                    .Attribute("Value")
                    ?.Value;
                if (customerID == null)
                    return 0;
                var lstLginVal = doc
                    .Root.Descendants("Key")
                    .Where(k => k.Attribute("Name").Value == "LastUpdateDate")
                    .FirstOrDefault()
                    .Attribute("Value")
                    .Value;
                if (!DateTime.TryParse(lstLginVal, out DateTime lastLogin))
                    return 0;
                var lastLogin1 = DateTime.Now.AddDays(-365);
                if (DateTime.Now.AddDays(-30) > lastLogin1)
                {
                    var custFname = "";
                    var custLName = "";
                    try
                    {
                        custFname = doc
                            .Root.Descendants("Key")
                            .Where(k => k.Attribute("Name").Value == "CustomerFName")
                            ?.FirstOrDefault()
                            .Attribute("Value")
                            .Value;
                    }
                    catch { }
                    try
                    {
                        custLName = doc
                            .Root.Descendants("Key")
                            .Where(k => k.Attribute("Name").Value == "CustomerLName")
                            ?.FirstOrDefault()
                            .Attribute("Value")
                            .Value;
                    }
                    catch { }

                    custName = string.Format("{0} {1}", custFname, custLName);
                    try
                    {
                        custCompany = doc
                            .Root.Descendants("Key")
                            .Where(k => k.Attribute("Name").Value == "CustomerCName")
                            ?.FirstOrDefault()
                            .Attribute("Value")
                            .Value;
                    }
                    catch { }

                    return int.Parse(customerID);
                }
            }
            catch { }

            return 0;
        }

        internal static string GetTargetService()
        {
            if ((int)App.Current.Properties["ServiceConnectionType"] == 1)
                return "USSG";
            return "USPR";
        }

        /// <summary>
        /// gets whether logging is enabled
        /// </summary>
        /// <returns></returns>
        internal static bool GetLoggingFromRegistry()
        {
            try
            {
                var rtStr = @"Software\ComponentOne\UserExperience";
                var reg = Registry.CurrentUser.OpenSubKey(rtStr, false);
                if (reg != null)
                    return Convert.ToBoolean(reg.GetValue("UserExperience"));
            }
            catch { }
            return false;
        }

        /// <summary>
        /// whether machine info needs to be sent to server
        /// will be decided during installation by user
        /// </summary>
        /// <returns></returns>
        internal static bool GetSendMcInfoFromRegistry()
        {
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                using (RegistryKey reg = Registry.LocalMachine.OpenSubKey(rtStr))
                {
                    if (reg?.GetValue("SendMcInfo") is string value)
                    {
                        return bool.TryParse(value, out bool result) ? result : false;
                    }
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// gets/sets an unique id for machine
        /// </summary>
        /// <returns></returns>
        internal static string GetMachineID()
        {
            var keyval = @"Software\" + App.Current.Resources["WebInstallerReg"].ToString();
            string machineID;
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(keyval, false))
            {
                if (key != null)
                {
                    machineID = key.GetValue("")?.ToString();
                    if (!string.IsNullOrEmpty(machineID))
                    {
                        return machineID;
                    }
                }
            }
            machineID = Guid.NewGuid().ToString();
            using (RegistryKey keyrt = Registry.CurrentUser.CreateSubKey(keyval))
            {
                keyrt.SetValue("", machineID);
            }
            return machineID;
        }

        /// <summary>
        /// adds entry to registry
        /// required for some editions' templates
        /// to work properly
        /// </summary>
        internal static void AddNugetPath()
        {
#if !JP
            var mvcInstalled = GetInstalledVersion(
                "ComponentOne Studio for MVC",
                ""
            ).InstallationState;
            var apiInstalled = GetInstalledVersion("ComponentOne Web API", "").InstallationState;
            var coreInstalled = GetInstalledVersion(
                "ComponentOne Studio for MVCCore",
                ""
            ).InstallationState;
#else
            var mvcInstalled = GetInstalledVersion("ComponentOne for MVC", "").InstallationState;
            var apiInstalled = GetInstalledVersion("ComponentOne Web API", "").InstallationState;
            var coreInstalled = GetInstalledVersion(
                "ComponentOne for MVCCore",
                ""
            ).InstallationState;
#endif
            var REPREG = @"SOFTWARE\NuGet\Repository";
            var repRegStr = CheckIf64()
                ? REPREG.Replace("SOFTWARE", @"SOFTWARE\WOW6432Node")
                : REPREG;
            try
            {
                var repRegKey = Registry.LocalMachine.OpenSubKey(repRegStr, true);
                if (repRegKey == null)
                {
                    Registry.LocalMachine.CreateSubKey(repRegStr);
                    repRegKey = Registry.LocalMachine.OpenSubKey(repRegStr, true);
                }
                try
                {
                    repRegKey.DeleteValue("ComponentOne WebAPI");
                }
                catch { }
                try
                {
                    repRegKey.DeleteValue("ComponentOne MVC");
                }
                catch { }

                bool IsInstalledOrOlderVersion(InstallationStates state) =>
                    state == InstallationStates.IsInstalled
                    || state == InstallationStates.IsOlderVersionInstalled;

                var packagesDirectory = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory("pgmfls1"),
                    @"MESCIUS\ComponentOne\Packages"
                );

#if JP
                var packagesDirectory = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory("pgmfls1"),
                    @"ComponentOne\Packages"
                );
#elif CN
                packagesDirectory = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory("pgmfls1"),
                    @"ComponentOne\Packages"
                );
#endif

                if (
                    IsInstalledOrOlderVersion(mvcInstalled)
                    || IsInstalledOrOlderVersion(apiInstalled)
                    || IsInstalledOrOlderVersion(coreInstalled)
                )
                {
                    try
                    {
                        repRegKey.SetValue(
                            "ComponentOne WebAPI",
                            packagesDirectory,
                            RegistryValueKind.String
                        );
                    }
                    catch { }
                }
                if (
                    IsInstalledOrOlderVersion(mvcInstalled)
                    || IsInstalledOrOlderVersion(coreInstalled)
                )
                {
                    try
                    {
                        repRegKey.SetValue(
                            "ComponentOne MVC",
                            packagesDirectory,
                            RegistryValueKind.String
                        );
                    }
                    catch { }
                }
            }
            catch { }
        }

        /// <summary>
        /// removes the UUID
        /// </summary>
        /// <param name="uninstall"></param>
        internal static void RemoveUID()
        {
            try
            {
                var c1Reg = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ComponentOne", true);
                if (c1Reg == null)
                    return;
                c1Reg.DeleteValue("UID");
            }
            catch { }
        }

        /// <summary>
        /// deletes C1 settings from registry
        /// </summary>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static bool DeleteC1SettingsRegistry(out string error)
        {
            error = "";
            try
            {
                var rtStr = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                foreach (var sbkey in reg.GetSubKeyNames())
                {
                    if (sbkey.ToLower() == "componentone")
                    {
                        reg.DeleteSubKeyTree(sbkey);
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// removes some nuget paths
        /// </summary>
        internal static void RemoveNugetPath()
        {
            var REPREG = @"SOFTWARE\NuGet\Repository";
            var repRegStr = CheckIf64()
                ? REPREG.Replace("SOFTWARE", @"SOFTWARE\WOW6432Node")
                : REPREG;
            try
            {
                var repRegKey = Registry.LocalMachine.OpenSubKey(repRegStr, true);
                try
                {
                    repRegKey.DeleteValue("ComponentOne WebAPI");
                }
                catch { }
                try
                {
                    repRegKey.DeleteValue("ComponentOne MVC");
                }
                catch { }
            }
            catch { }
        }

        /// <summary>
        /// makes entry in Windows Control Panel
        /// </summary>
        /// <param name="version"></param>
        /// <param name="name"></param>
        /// <param name="path"></param>
        /// <param name="displayIcon"></param>
        internal static void MakeControlPanelEntry(
            string version,
            string name,
            string path,
            string displayIcon
        )
        {
            try
            {
                var bsval = CheckIf64() ? "SOFTWARE\\Wow6432Node" : "SOFTWARE";
                bsval += "\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
                RegistryKey root = Registry.LocalMachine.OpenSubKey(bsval, true);
                if (root != null)
                {
                    var key = root.OpenSubKey(name, true);
                    if (key != null)
                    {
                        root.DeleteSubKey(name);
                    }
                    root.CreateSubKey(name);
                    key = root.OpenSubKey(name, true);
                    key.SetValue("DisplayName", name, RegistryValueKind.String);
                    key.SetValue("DisplayVersion", version, RegistryValueKind.String);
                    key.SetValue("ModifyPath", path, RegistryValueKind.ExpandString);
                    key.SetValue("Publisher", "MESCIUS inc.", RegistryValueKind.String);
                    key.SetValue("UninstallString", path + " -u", RegistryValueKind.ExpandString);
#if !JP
                    key.SetValue(
                        "URLInfoAbout",
                        "https://developer.mescius.com/componentone",
                        RegistryValueKind.String
                    );
                    key.SetValue(
                        "URLUpdateInfo",
                        "https://developer.mescius.com/componentone",
                        RegistryValueKind.String
                    );
#else
                    key.SetValue(
                        "URLInfoAbout",
                        "https://developer.mescius.jp/componentone",
                        RegistryValueKind.String
                    );
                    key.SetValue(
                        "URLUpdateInfo",
                        "https://developer.mescius.jp/componentone",
                        RegistryValueKind.String
                    );
#endif
#if CN
                    key.SetValue(
                        "URLInfoAbout",
                        "https://www.grapecity.com.cn/developer/componentone-enterprise",
                        RegistryValueKind.String
                    );
                    key.SetValue(
                        "URLUpdateInfo",
                        "https://www.grapecity.com.cn/developer/componentone-enterprise",
                        RegistryValueKind.String
                    );
                    key.SetValue("Publisher", "GrapeCity Software, Inc.", RegistryValueKind.String);
#endif
#if KR
                    key.SetValue(
                        "URLInfoAbout",
                        "https://dev.mescius.co.kr/bbs/board.php?bo_table=component_news",
                        RegistryValueKind.String
                    );
                    key.SetValue(
                        "URLUpdateInfo",
                        "https://dev.mescius.co.kr/bbs/board.php?bo_table=component_news",
                        RegistryValueKind.String
                    );
#endif
                    key.SetValue("DisplayIcon", displayIcon, RegistryValueKind.String);
                    try
                    {
                        var directories = DirectoryOps.GetInstalledDirectories();
                        long dirSize = 0;
                        foreach (var dir in directories)
                        {
                            try
                            {
                                var dirInfo = new DirectoryInfo(dir);
                                dirSize += dirInfo
                                    .EnumerateFiles("*.*", SearchOption.AllDirectories)
                                    .Sum(file => file.Length);
                            }
                            catch { }
                        }
                        key.SetValue("EstimatedSize", dirSize / 1000, RegistryValueKind.DWord);
                    }
                    catch { }
                }
            }
            catch { }
        }

        /// <summary>
        /// removes entry in Windows control panel
        /// </summary>
        internal static void RemoveC1StudiosControlPanelEntry()
        {
            try
            {
                var bsval = CheckIf64() ? "SOFTWARE\\Wow6432Node" : "SOFTWARE";
                bsval += "\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
                RegistryKey root = Registry.LocalMachine.OpenSubKey(bsval, true);
                if (root != null)
                {
                    if (root.OpenSubKey("ComponentOne Studio") != null)
                    {
                        root.DeleteSubKeyTree("ComponentOne Studio");
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// list of directories to which samples are installed
        /// </summary>
        /// <returns></returns>
        internal static List<string> GetC1SampleDirectoriesFromRegistry()
        {
            var sampleDirs = new List<string>();
            var rtStr = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
            RegistryKey key = null;
            try
            {
                key = Registry.LocalMachine.OpenSubKey(
                    rtStr + @"\Microsoft\Windows\CurrentVersion\Uninstall"
                );
                if (key != null && key.SubKeyCount > 0)
                {
                    foreach (var subKeyName in key.GetSubKeyNames())
                    {
                        var subkey = key.OpenSubKey(subKeyName);
                        var publisher = subkey.GetValue("Publisher")?.ToString();
                        if (publisher == null)
                            continue;
                        if (publisher != "MESCIUS inc.")
                            continue;
                        var documents = subkey.GetValue("DOCUMENTS")?.ToString();
                        if (documents == null)
                            continue;
                        try
                        {
                            documents = Path.Combine(documents, "ComponentOne Samples");
                            if (!Directory.Exists(documents))
                                continue;
                            if (sampleDirs.Contains(documents))
                                continue;
                            sampleDirs.Add(documents);
                        }
                        catch { }
                    }
                }
            }
            catch { }
            try
            {
                key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
                );
                if (key != null && key.SubKeyCount > 0)
                {
                    foreach (var subKeyName in key.GetSubKeyNames())
                    {
                        var subkey = key.OpenSubKey(subKeyName);
                        var publisher = subkey.GetValue("Publisher")?.ToString();
                        if (publisher == null)
                            continue;
                        if (publisher != "MESCIUS inc.")
                            continue;
                        var documents = subkey.GetValue("DOCUMENTS")?.ToString();
                        if (documents == null)
                            continue;
                        try
                        {
                            documents = Path.Combine(documents, "ComponentOne Samples");
                            if (!Directory.Exists(documents))
                                continue;
                            if (sampleDirs.Contains(documents))
                                continue;
                            sampleDirs.Add(documents);
                        }
                        catch { }
                    }
                }
            }
            catch { }
            try
            {
                rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    var val = reg.GetValue("DOCUMENTS")?.ToString();
                    if (!string.IsNullOrEmpty(val))
                    {
                        val = Path.Combine(val, "ComponentOne Samples");
                        if (Directory.Exists(val) && !sampleDirs.Contains(val))
                        {
                            sampleDirs.Add(val);
                        }
                    }
                }
            }
            catch { }

            try
            {
                var mydocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                mydocs = Path.Combine(mydocs, "ComponentOne Samples");
                if (!Directory.Exists(mydocs))
                    return sampleDirs;
                var mydocsSlnCount = Directory
                    .GetFiles(mydocs, "*.sln", SearchOption.AllDirectories)
                    ?.Count();
                if (mydocsSlnCount > 0 && !sampleDirs.Contains(mydocs))
                {
                    sampleDirs.Add(mydocs);
                }
            }
            catch { }

            return sampleDirs;
        }

        /// <summary>
        /// creates the edition's entry
        /// in the registry
        /// to mark it as installed
        /// </summary>
        /// <returns></returns>
        internal static bool CreateUninstallRegistry(
            string displayName,
            string installVersion,
            bool areSamplesInstlled,
            string frameWorks
        )
        {
            try
            {
                try
                {
                    displayName = displayName.Split(new char[] { ';' }, StringSplitOptions.None)[0];
                }
                catch { }
                _operationLog = new Log
                {
                    LogText = "Creating uninstallation registry",
                    StartTime = DateTime.Now,
                };
                var pgmDir = DirectoryOps.DecodeBaseDirectory("pgmfls");
                var documents = DirectoryOps.DecodeBaseDirectory("mydocuments");
                var basePath = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                var uninstallPath = $@"{basePath}\Microsoft\Windows\CurrentVersion\Uninstall";
                using (var regKey = Registry.LocalMachine.OpenSubKey(uninstallPath, true))
                {
                    regKey.CreateSubKey(displayName, true);
                    var subKey = regKey.OpenSubKey(displayName, true);
                    subKey.SetValue("DisplayName", displayName, RegistryValueKind.String);
                    subKey.SetValue("DisplayVersion", installVersion, RegistryValueKind.String);
                    subKey.SetValue(
                        "Publisher",
                        App.Current.Resources["publisherText"].ToString(),
                        RegistryValueKind.String
                    );
                    subKey.SetValue(
                        "URLInfoAbout",
                        App.Current.Resources["URLInfoAboutText"].ToString(),
                        RegistryValueKind.String
                    );
                    subKey.SetValue(
                        "URLUpdateInfo",
                        App.Current.Resources["URLInfoAboutText"].ToString(),
                        RegistryValueKind.String
                    );
                    subKey.SetValue(
                        "SamplesInstalled",
                        areSamplesInstlled,
                        RegistryValueKind.DWord
                    );
                    subKey.SetValue("PGMFLS", pgmDir, RegistryValueKind.String);
                    subKey.SetValue("DOCUMENTS", documents, RegistryValueKind.String);
                    if (!string.IsNullOrEmpty(frameWorks))
                        subKey.SetValue("FrameWorks", frameWorks, RegistryValueKind.String);
                }
                EndLog(true);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
            return true;
        }

        /// <summary>
        /// removes the edition's entry
        /// from the registry
        /// </summary>
        /// <param name="displayName"></param>
        /// <returns></returns>
        internal static bool RemoveUninstallRegistry(string displayName)
        {
            try
            {
                try
                {
                    displayName = displayName.Split(new char[] { ';' }, StringSplitOptions.None)[0];
                }
                catch { }
                _operationLog = new Log
                {
                    LogText = "Removing uninstallation registry",
                    StartTime = DateTime.Now,
                };
                var basePath = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                var uninstallPath = $@"{basePath}\Microsoft\Windows\CurrentVersion\Uninstall";
                using (var regKey = Registry.LocalMachine.OpenSubKey(uninstallPath, true))
                {
                    if (regKey == null)
                        return true;
                    var delKeyName = "";
                    foreach (var subKeyName in regKey.GetSubKeyNames())
                    {
                        using (var subKey = regKey.OpenSubKey(subKeyName))
                        {
                            var displayNameValue = subKey?.GetValue("DisplayName") as string;
                            if (
                                string.Equals(
                                    displayNameValue,
                                    displayName,
                                    StringComparison.OrdinalIgnoreCase
                                )
                            )
                            {
                                delKeyName = subKeyName;
                                break;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(delKeyName))
                    {
                        System.Threading.Thread.Sleep(2000);
                        regKey.DeleteSubKeyTree(delKeyName);
                    }
                }
                EndLog(true, string.Empty);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }

            return true;
        }

        internal static bool RemoveUninstallRegistry(string displayName, out string error)
        {
            error = "";
            try
            {
                try
                {
                    displayName = displayName.Split(new char[] { ';' }, StringSplitOptions.None)[0];
                }
                catch { }
                _operationLog = new Log
                {
                    LogText = "Removing uninstallation registry",
                    StartTime = DateTime.Now,
                };
                var basePath = CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
                var uninstallPath = $@"{basePath}\Microsoft\Windows\CurrentVersion\Uninstall";
                using (var regKey = Registry.LocalMachine.OpenSubKey(uninstallPath, true))
                {
                    if (regKey == null)
                        return true;
                    foreach (var subKeyName in regKey.GetSubKeyNames())
                    {
                        using (var subKey = regKey.OpenSubKey(subKeyName))
                        {
                            var displayNameValue = subKey?.GetValue("DisplayName") as string;
                            if (
                                string.Equals(
                                    displayNameValue,
                                    displayName,
                                    StringComparison.OrdinalIgnoreCase
                                )
                            )
                            {
                                regKey.DeleteSubKeyTree(subKeyName);
                            }
                        }
                    }
                }
                EndLog(true, string.Empty);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                EndLog(false, ex.Message);
                return false;
            }

            return true;
        }

        /// <summary>
        /// updates the jsintellispell file
        /// for MVC
        /// </summary>
        /// <param name="jsFile"></param>
        /// <param name="vsVersion"></param>
        /// <param name="install"></param>
        internal static void UpdateJsIntelliSense(
            string jsFile,
            string vsVersion,
            bool install = true
        )
        {
            var rtRegStr = string.Format(
                @"SOFTWARE\Microsoft\VisualStudio\{0}\JavaScriptLanguageService",
                vsVersion
            );
            try
            {
                _operationLog = new Log
                {
                    LogText = "Removing JS intellisense",
                    StartTime = DateTime.Now,
                };
                var rtReg = Registry.CurrentUser.OpenSubKey(rtRegStr, true);
                if (rtReg == null)
                    return;
                var newRegGroups = new List<string>();
                var regVal = rtReg.GetValue("ReferenceGroups") as string;
                var refGroups = regVal.Split(new char[] { ';' }, StringSplitOptions.None);
                foreach (var grp in refGroups)
                {
                    if (!grp.Trim().StartsWith("Implicit (Web)|"))
                    {
                        newRegGroups.Add(grp);
                        continue;
                    }
                    var grpText = grp.Replace("Implicit (Web)|", "").Trim();
                    var grpTextSplits = grpText.Split(new char[] { '|' }, StringSplitOptions.None);
                    var newGrp = "Implicit (Web)";
                    foreach (var wbGrp in grpTextSplits)
                    {
                        if (Path.GetFileName(wbGrp) != "c1.intellisense.js")
                        {
                            newGrp += "|" + wbGrp;
                        }
                    }
                    if (install)
                        newGrp += "|" + jsFile;
                    newRegGroups.Add(newGrp);
                }
                var newRegGroupString = string.Empty;
                var cnt = 0;
                foreach (var regGroup in newRegGroups)
                {
                    var grpString = cnt < newRegGroups.Count - 1 ? regGroup + ";" : regGroup;
                    newRegGroupString += grpString;
                    cnt++;
                }
                rtReg.SetValue("ReferenceGroups", newRegGroupString);
                EndLog(true, string.Empty);
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// gets the path of the IDE directory of VS
        /// </summary>
        /// <param name="vsver"></param>
        /// <returns></returns>
        internal static string GetVSVersionInstallPath(string vsver)
        {
            string retval = string.Empty;
            try
            {
                string baseKey = RegistryOps.CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\Microsoft\VisualStudio"
                    : @"SOFTWARE\Microsoft\VisualStudio";

                using (
                    RegistryKey vsroot = Registry.LocalMachine.OpenSubKey(
                        baseKey + @"\" + vsver,
                        false
                    )
                )
                {
                    if (vsroot != null)
                    {
                        retval = vsroot.GetValue("InstallDir")?.ToString() ?? string.Empty;
                    }
                }

                if (string.IsNullOrEmpty(retval) && vsver == "15.0")
                {
                    retval = GetVSVersionFromVS7(baseKey, vsver);
                }
            }
            catch { }

            return retval;
        }

        /// <summary>
        /// gets the path of the ide directory for vs 2017
        /// </summary>
        /// <param name="baseKey"></param>
        /// <param name="vsver"></param>
        /// <returns></returns>
        static string GetVSVersionFromVS7(string baseKey, string vsver)
        {
            string retVal = string.Empty;
            try
            {
                using (
                    RegistryKey vsroot = Registry.LocalMachine.OpenSubKey(
                        baseKey + @"\SxS\VS7",
                        false
                    )
                )
                {
                    if (vsroot != null)
                    {
                        string rtDir = vsroot.GetValue(vsver)?.ToString();

                        if (!string.IsNullOrEmpty(rtDir))
                        {
                            retVal = Path.Combine(rtDir, @"Common7\IDE");

                            if (!Directory.Exists(retVal))
                            {
                                retVal = string.Empty;
                            }
                        }
                    }
                }
            }
            catch { }

            return retVal;
        }

        /// <summary>
        /// gets the windows version
        /// </summary>
        /// <returns></returns>
        internal static string GetWindowsVersion()
        {
            var ret = "";
            using (RegistryKey key2 = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, ""))
            {
                using (
                    RegistryKey subkey2 = key2.OpenSubKey(
                        "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion"
                    )
                )
                {
                    ret = subkey2.GetValue("CurrentVersion").ToString();
                }
            }
            return ret;
        }

        /// <summary>
        /// gets the path of the
        /// dll installation folder
        /// </summary>
        /// <returns></returns>
        internal static string GetProgramFilesFromRegistry()
        {
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    return reg.GetValue("PGMFLS").ToString();
                }
            }
            catch { }
            return "";
        }

        /// <summary>
        /// gets the samples installed folder
        /// </summary>
        /// <returns></returns>
        internal static string GetMyDocumentsFromRegistry()
        {
            try
            {
                var rtStr = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr);
                if (reg != null)
                {
                    return reg.GetValue("DOCUMENTS").ToString();
                }
            }
            catch { }
            return "";
        }

        /// <summary>
        /// checks if an edition is installed
        /// </summary>
        internal static EditionInstallationStatus GetInstalledVersion(
            string displayName,
            string latestVersion
        )
        {
            var queryRegistryPath = CheckIf64()
                ? @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
                : @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
            using (
                var key =
                    Registry.LocalMachine.OpenSubKey(queryRegistryPath)
                    ?? Registry.CurrentUser.OpenSubKey(queryRegistryPath)
            )
            {
                if (key != null && key.SubKeyCount > 0)
                {
                    return GetInstalledVersionFromSubKeys(displayName, key, latestVersion);
                }
            }
            return null;
        }

        /// <summary>
        /// looping through registry key
        /// </summary>
        internal static EditionInstallationStatus GetInstalledVersionFromSubKeys(
            string displayName,
            RegistryKey key,
            string latestVersion
        )
        {
            var editionInstallationStatus = new EditionInstallationStatus();
            try
            {
                displayName = displayName.Split(new char[] { ';' }, StringSplitOptions.None)[0];
            }
            catch { }

            foreach (var subKeyName in key.GetSubKeyNames())
            {
                try
                {
                    if (Guid.TryParse(subKeyName, out Guid gd))
                        continue;
                    using (var subkey = key.OpenSubKey(subKeyName))
                    {
                        if (subkey == null)
                            continue;
                        var publisher = subkey.GetValue("Publisher")?.ToString().ToLower();
                        if (
                            publisher == null
                            || (publisher != "mescius inc." && publisher != "grapecity, inc.")
                        )
                            continue;
                        var dsplynm = subkey.GetValue("DisplayName")?.ToString();
                        if (dsplynm == null || dsplynm != displayName)
                            continue;
                        var version = subkey.GetValue("DisplayVersion")?.ToString();
                        if (version == null)
                            continue;
                        var splits = version.Split('.');
                        if (
                            splits.Length != 3
                            || !int.TryParse(splits[0], out int major)
                            || !int.TryParse(splits[1], out int minor)
                            || !int.TryParse(splits[2], out int build)
                        )
                            continue;
                        editionInstallationStatus.InstalledVersion = new Version(
                            major,
                            minor,
                            build
                        );
                        var frmeWorksInstalled = subkey.GetValue("FrameWorks")?.ToString();
                        if (!string.IsNullOrEmpty(frmeWorksInstalled))
                        {
                            editionInstallationStatus.FrameWorkInstalled = frmeWorksInstalled
                                .Split(new char[] { ',' })
                                .ToList();
                        }

                        editionInstallationStatus.InstallationState =
                            version == latestVersion
                                ? InstallationStates.IsInstalled
                                : InstallationStates.IsOlderVersionInstalled;
                        var samplesInstalled = subkey.GetValue("SamplesInstalled");
                        if (samplesInstalled is int dwordValue)
                        {
                            editionInstallationStatus.IsSamplesInstalled = dwordValue != 0;
                        }
                        editionInstallationStatus.UninstallString = subkey
                            .GetValue("UninstallString")
                            ?.ToString();
                        break;
                    }
                }
                catch
                {
                    continue;
                }
            }

            return editionInstallationStatus;
        }

        /// <summary>
        /// gets the folder to download the files to
        /// kind of temp directory
        /// </summary>
        /// <returns></returns>
        internal static string GetDownLoadFolderFromRegistry()
        {
            var downloadFolder = Environment.CurrentDirectory;
            try
            {
                var registryPath = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                using (var regKey = Registry.LocalMachine.OpenSubKey(registryPath))
                {
                    if (regKey != null)
                    {
                        downloadFolder = regKey.GetValue("DOWNLOADFOLDER").ToString();
                        if (
                            !string.IsNullOrEmpty(downloadFolder)
                            && Directory.Exists(downloadFolder)
                        )
                        {
                            return downloadFolder;
                        }
                    }
                }
            }
            catch { }
            try
            {
                downloadFolder = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Temp"
                );
                if (!Directory.Exists(downloadFolder))
                    Directory.CreateDirectory(downloadFolder);
            }
            catch { }
            return downloadFolder;
        }

        /// <summary>
        /// gets the folder to download the files to
        /// kind of temp directory
        /// </summary>
        /// <returns></returns>
        internal static bool SetDownLoadFolderInRegistry(string folder, out string error)
        {
            error = string.Empty;
            try
            {
                if (!Path.IsPathRooted(folder))
                {
                    throw new Exception(App.Current.Resources["PathNotRootedTxt"].ToString());
                }
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                    DirectoryOps.SetAccessToDirectory(folder);
                }

                var registryPath = CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                using (var regKey = Registry.LocalMachine.OpenSubKey(registryPath, true))
                {
                    regKey.SetValue("DOWNLOADFOLDER", folder);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Checks if m/c is 64 bit OS or 32 bit OS
        /// </summary>
        /// <returns>true/false</returns>
        internal static bool CheckIf64()
        {
            var retval = false;
            using (
                var rgp = Registry.LocalMachine.OpenSubKey(
                    @"HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                    false
                )
            )
            {
                if (rgp == null)
                    return false;
                var t = rgp.GetValue("Identifier").ToString();
                retval = !t.Contains("x86");
            }
            return retval;
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        static void EndLog(bool result, string error = "")
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = error;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
        }
    }
}
