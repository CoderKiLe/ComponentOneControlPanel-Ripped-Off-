using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Containers;
using Microsoft.Win32;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs various actions
    /// related to directories
    /// </summary>
    internal class DirectoryOps
    {
        internal static event EventHandler LogGenerated;
        static Log _operationLog;

        /// <summary>
        /// List of installed directories
        /// </summary>
        /// <returns></returns>
        internal static List<string> GetInstalledDirectories()
        {
            var folders = new List<string>();
            var rtStr = RegistryOps.CheckIf64() ? @"SOFTWARE\Wow6432Node" : @"SOFTWARE";
            var key = Registry.LocalMachine.OpenSubKey(
                rtStr + @"\Microsoft\Windows\CurrentVersion\Uninstall"
            );
            try
            {
                foreach (var subKeyName in key.GetSubKeyNames())
                {
                    try
                    {
                        var subkey = key.OpenSubKey(subKeyName);
                        var publisher = subkey.GetValue("Publisher")?.ToString();
                        if (publisher == null)
                            continue;
                        if (publisher != "MESCIUS inc.")
                            continue;
                        var dsplynm = subkey.GetValue("DisplayName")?.ToString();
                        if (dsplynm == null)
                            continue;
                        var pgmFls = subkey.GetValue("PGMFLS")?.ToString();
                        var documents = subkey.GetValue("DOCUMENTS")?.ToString();
                        if (documents != null)
                        {
                            documents = Path.Combine(documents, "ComponentOne Samples");
                            if (!folders.Contains(documents))
                                folders.Add(documents);
                        }
                        if (pgmFls != null)
                        {
                            pgmFls = Path.Combine(pgmFls, "ComponentOne");
                            if (!folders.Contains(pgmFls))
                                folders.Add(pgmFls);
                        }
                    }
                    catch { }
                }

                var baseDirectories = new[]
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

                foreach (var baseDir in baseDirectories)
                {
                    AddFolderIfRooted(baseDir, new[] { "ComponentOne" }, folders);
                    AddFolderIfRooted(baseDir, new[] { "MESCIUS", "ComponentOne" }, folders);
                }
            }
            catch { }
            return folders;
        }

        static void AddFolderIfRooted(string baseDir, string[] additionalDirs, List<string> folders)
        {
            try
            {
                var extensionsDir = Path.Combine(
                    DirectoryOps.DecodeBaseDirectory(baseDir.ToLower()),
                    Path.Combine(additionalDirs)
                );
                if (Path.IsPathRooted(extensionsDir) && Directory.Exists(extensionsDir))
                {
                    folders.Add(extensionsDir);
                }
            }
            catch { }
        }

        /// <summary>
        /// sets permissions to everyone on some directories
        /// </summary>
        /// <param name="dir"></param>
        internal static void SetAccessToDirectory(string dir)
        {
            try
            {
                if (!Directory.Exists(dir))
                    return;
                var dInfo = new DirectoryInfo(dir);
                var dSecurity = dInfo.GetAccessControl();
                dSecurity.AddAccessRule(
                    new FileSystemAccessRule(
                        new SecurityIdentifier(WellKnownSidType.WorldSid, null),
                        FileSystemRights.FullControl,
                        InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit,
                        PropagationFlags.NoPropagateInherit,
                        AccessControlType.Allow
                    )
                );
                dInfo.SetAccessControl(dSecurity);
            }
            catch { }
        }

        /// <summary>
        /// moves a directory from source to destination
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="destinationDirectory"></param>
        /// <returns></returns>
        static bool MoveDirectory(string sourceDirectory, string destinationDirectory)
        {
            try
            {
                Directory.Move(sourceDirectory, destinationDirectory);
            }
            catch
            {
                if (!LongPathDirectoryOperator.MoveDirectory(sourceDirectory, destinationDirectory))
                {
                    var longPathOperator = "LongPathOperator.exe";
                    if (!File.Exists(longPathOperator))
                        File.WriteAllBytes(longPathOperator, Properties.Resources.LongPathOperator);
                    string args = $"-t2 -i\"{sourceDirectory}\" -o\"{destinationDirectory}\"";
                    var processInfo = new ProcessStartInfo(longPathOperator, args)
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
            return !Directory.Exists(sourceDirectory);
        }

        /// <summary>
        /// deletes a directory
        /// </summary>
        /// <param name="existingDirectory"></param>
        /// <returns></returns>
        internal static bool DeleteDirectory(string existingDirectory)
        {
            try
            {
                Directory.Delete(existingDirectory, true);
            }
            catch
            {
                if (!LongPathDirectoryOperator.DeleteDirectory(existingDirectory))
                {
                    var longPathOperator = "LongPathOperator.exe";
                    if (!File.Exists(longPathOperator))
                        File.WriteAllBytes(longPathOperator, Properties.Resources.LongPathOperator);
                    string args = $"-t1 -i\"{existingDirectory}\"";
                    var processInfo = new ProcessStartInfo(longPathOperator, args)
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
            return !Directory.Exists(existingDirectory);
        }

        /// <summary>
        /// Deletes a backupDirectory
        /// if present
        /// </summary>
        /// <param name="bkDir"></param>
        internal static bool DeleteBackUpDirectory(BackUpDirectory bkDir, bool revert = false)
        {
            try
            {
                var existingDirectory = DecodeBaseDirectory(bkDir.Base);
                if (string.IsNullOrEmpty(existingDirectory))
                    return true;
                existingDirectory = !revert
                    ? Path.Combine(existingDirectory, bkDir.BackedupValue)
                    : Path.Combine(existingDirectory, bkDir.Value);
                if (!Directory.Exists(existingDirectory))
                    return true;
                _operationLog = new Log
                {
                    LogText = $"Deleting directory {existingDirectory}",
                    StartTime = DateTime.Now,
                };
                if (revert)
                {
                    var backedUpDirectory = Path.Combine(
                        new[] { DecodeBaseDirectory(bkDir.Base), bkDir.BackedupValue }
                    );
                    if (!Directory.Exists(backedUpDirectory))
                        return true;
                }
                var directoryDeleted = DeleteDirectory(existingDirectory);
                if (!directoryDeleted && !revert)
                    throw new Exception();
                EndLog(true, string.Empty);
                return true;
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        static void EndLog(bool result, string error)
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = error;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s:{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
        }

        /// <summary>
        /// backs up an installation directory
        /// </summary>
        /// <param name="bkDir"></param>
        /// <returns></returns>
        internal static bool BackUpDirectory(BackUpDirectory bkDir, bool revert = false)
        {
            try
            {
                var baseDirectory = DecodeBaseDirectory(bkDir.Base);
                if (string.IsNullOrEmpty(baseDirectory))
                    return true;
                var existingDirectory = !revert
                    ? Path.Combine(baseDirectory, bkDir.Value)
                    : Path.Combine(baseDirectory, bkDir.BackedupValue);
                if (!Directory.Exists(existingDirectory))
                    return true;
                _operationLog = new Log
                {
                    LogText = $"Backingup directory {existingDirectory}",
                    StartTime = DateTime.Now,
                };
                var backUpDirectory = !revert
                    ? Path.Combine(baseDirectory, bkDir.BackedupValue)
                    : Path.Combine(baseDirectory, bkDir.Value);
                var directoryMoved = MoveDirectory(existingDirectory, backUpDirectory);
                if (!directoryMoved && !revert)
                    throw new Exception();
                EndLog(true, string.Empty);
                return true;
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// decodes the path of
        /// a predecided directory
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal static string DecodeBaseDirectory(string name)
        {
            var pgmFilesPath = RegistryOps.CheckIf64()
                ? Environment.GetEnvironmentVariable("ProgramFiles(x86)")
                : Environment.GetEnvironmentVariable("ProgramFiles");
            var nm = name.ToLower().Trim();
            switch (nm)
            {
                case "pgmdata":
                {
                    return @"C:\ProgramData";
                }
                case "mydocuments1":
                {
                    return Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                        "Documents"
                    );
                }
                case "mydocuments":
                {
                    var flDr = RegistryOps.GetMyDocumentsFromRegistry();
                    if (!string.IsNullOrEmpty(RegistryOps.GetMyDocumentsFromRegistry()))
                    {
                        return flDr;
                    }
                    return Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                        "Documents"
                    );
                }
                case "pgmfls":
                {
                    var flDr = RegistryOps.GetProgramFilesFromRegistry();
                    if (!string.IsNullOrEmpty(RegistryOps.GetProgramFilesFromRegistry()))
                    {
                        return flDr;
                    }
                    return pgmFilesPath;
                }
                case "pgmfls1":
                {
                    return pgmFilesPath;
                }
                case "c1shortcutsmenu":
                {
#if JP
                    var winVersion = RegistryOps.GetWindowsVersion();
                    if (winVersion.Trim().StartsWith("6"))
                        return Path.Combine(
                            DecodeBaseDirectory("pgmfls"),
                            @"ComponentOne\C1StartMenu"
                        );
                    if (winVersion.Trim().StartsWith("5"))
                        return @"C:\Documents and Settings\All Users\Start Menu\Programs\ComponentOne";
                    return @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\ComponentOne";
#elif CN
                    var winVersion = RegistryOps.GetWindowsVersion();
                    if (winVersion.Trim().StartsWith("6"))
                        return Path.Combine(
                            DecodeBaseDirectory("pgmfls"),
                            @"ComponentOne\C1StartMenu"
                        );
                    if (winVersion.Trim().StartsWith("5"))
                        return @"C:\Documents and Settings\All Users\Start Menu\Programs\ComponentOne";
                    return @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\ComponentOne";
#else
                    var winVersion = RegistryOps.GetWindowsVersion();
                    if (winVersion.Trim().StartsWith("6"))
                        return Path.Combine(
                            DecodeBaseDirectory("pgmfls"),
                            @"Mescius\ComponentOne\C1StartMenu"
                        );
                    if (winVersion.Trim().StartsWith("5"))
                        return @"C:\Documents and Settings\All Users\Start Menu\Programs\Mescius\ComponentOne";
                    return @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\Mescius\ComponentOne";
#endif
                }
                case "c1shortcutsmenu1":
                {
                    return DecodeBaseDirectory("c1shortcutsmenu");
                }
                case "winv81extensions":
                {
                    return Path.Combine(pgmFilesPath, @"Microsoft SDKs\Windows\v8.1\ExtensionSDKs");
                }
                case "phnv81extensions":
                {
                    return Path.Combine(
                        pgmFilesPath,
                        @"Microsoft SDKs\WindowsPhoneApp\v8.1\ExtensionSDKs"
                    );
                }
                case "win10sdkdir":
                {
                    return Path.Combine(
                        pgmFilesPath,
                        @"Microsoft SDKs\Windows Kits\10\ExtensionSDKs"
                    );
                }
                case "vs2k12ide":
                {
                    return RegistryOps.GetVSVersionInstallPath("11.0");
                }
                case "vs2k12extensions":
                {
                    return Path.Combine(DecodeBaseDirectory("vs2k12ide"), @"Extensions");
                }
                case "vs2k13ide":
                {
                    return RegistryOps.GetVSVersionInstallPath("12.0");
                }
                case "vs2k13extensions":
                {
                    return Path.Combine(DecodeBaseDirectory("vs2k13ide"), @"Extensions");
                }
                case "vs2k10ide":
                {
                    return RegistryOps.GetVSVersionInstallPath("10.0");
                }
                case "vs2k10extensions":
                {
                    return Path.Combine(DecodeBaseDirectory("vs2k10ide"), @"Extensions");
                }
                case "vs2k15ide":
                {
                    return RegistryOps.GetVSVersionInstallPath("14.0");
                }
                case "vs2k15extensions":
                {
                    return Path.Combine(DecodeBaseDirectory("vs2k15ide"), @"Extensions");
                }
                case "vs2k17ide":
                {
                    return RegistryOps.GetVSVersionInstallPath("15.0");
                }
                case "vs2k17extensions":
                {
                    return Path.Combine(DecodeBaseDirectory("vs2k17ide"), @"Extensions");
                }
                case "comnfls":
                {
                    return Path.Combine(DecodeBaseDirectory("pgmfls1"), "Common Files");
                }
                case "desktop":
                {
                    return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                }
                case "vs2k19prvextensions":
                {
                    return VsOps.VS2019PreviewExtension;
                }
                case "vs2k19comuextensions":
                {
                    return VsOps.VS2019CommunityExtension;
                }
                case "vs2k19entextensions":
                {
                    return VsOps.VS2019EnterpriseExtension;
                }
                case "vs2k19proextensions":
                {
                    return VsOps.VS2019ProfessionalExtension;
                }
                case "localappdata":
                {
                    return Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData
                    );
                }
                case "vs2k22prvextensions":
                {
                    return VsOps.VS2022PreviewExtension;
                }
                case "vs2k22proextensions":
                {
                    return VsOps.VS2022ProfessionalExtension;
                }
                case "vs2k22comuextensions":
                {
                    return VsOps.VS2022CommunityExtension;
                }
                case "vs2k22entextensions":
                {
                    return VsOps.VS2022EnterpriseExtension;
                }
                case "vs2k22prvide":
                {
                    return VsOps.VS2022PreviewIDE;
                }
                case "vs2k22proide":
                {
                    return VsOps.VS2022ProfessionalIDE;
                }
                case "vs2k22comuide":
                {
                    return VsOps.VS2022CommunityIDE;
                }
                case "vs2k22entide":
                {
                    return VsOps.VS2022EnterpriseIDE;
                }
                case "c1shortcutsmenu2":
                {
                    var winVersion = RegistryOps.GetWindowsVersion();
                    if (winVersion.Trim().StartsWith("6"))
                        return Path.Combine(
                            DecodeBaseDirectory("pgmfls"),
                            @"ComponentOne\C1StartMenu"
                        );
                    if (winVersion.Trim().StartsWith("5"))
                        return @"C:\Documents and Settings\All Users\Start Menu\Programs\ComponentOne";
                    return @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\ComponentOne";
                }
                case "c1shortcutsmenu3":
                {
                    var winVersion = RegistryOps.GetWindowsVersion();
                    if (winVersion.Trim().StartsWith("6"))
                        return Path.Combine(pgmFilesPath, @"ComponentOne\C1StartMenu");
                    if (winVersion.Trim().StartsWith("5"))
                        return @"C:\Documents and Settings\All Users\Start Menu\Programs\ComponentOne";
                    return @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\ComponentOne";
                }
                case "windowsdir":
                {
                    return "C:\\Windows";
                }
            }
            return "";
        }

        /// <summary>
        /// creating a subdirectory if not present
        /// </summary>
        /// <param name="folders"></param>
        /// <returns></returns>
        internal static string CreateDirectoryViaLoop(string[] folders)
        {
            var directory = "";
            foreach (var folder in folders)
            {
                directory = Path.Combine(directory, folder);
                if (!Path.IsPathRooted(directory))
                    return string.Empty;
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);
            }
            return directory;
        }
    }
}
