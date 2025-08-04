using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Containers;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs various file related operations
    /// </summary>
    internal class FileOps
    {
        internal static event EventHandler LogGenerated;
        static Log _operationLog;

        /// <summary>
        /// deletes a file
        /// handles long paths as well
        /// </summary>
        /// <param name="existingFile"></param>
        /// <returns></returns>
        static bool DeleteFile(string existingFile)
        {
            try
            {
                File.Delete(existingFile);
            }
            catch
            {
                if (!LongPathFileOperator.DeleteFile(existingFile))
                {
                    var longPathOperator = "LongPathOperator.exe";
                    if (!File.Exists(longPathOperator))
                        File.WriteAllBytes(longPathOperator, Properties.Resources.LongPathOperator);
                    string args = $"-t3 -i\"{existingFile}\"";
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
            return !File.Exists(existingFile);
        }

        /// <summary>
        /// deletes a backupfile
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        internal static bool DeleteBackupFiles(BackupFile file, bool revert = false)
        {
            try
            {
                var backupFile = DirectoryOps.DecodeBaseDirectory(file.Base);
                if (!Directory.Exists(backupFile))
                    return true;
                backupFile = Path.Combine(backupFile, file.Path);
                if (!Directory.Exists(backupFile))
                    return true;
                backupFile = !revert
                    ? Path.Combine(backupFile, file.BackedupValue)
                    : Path.Combine(backupFile, file.Value);
                if (!File.Exists(backupFile))
                    return true;
                _operationLog = new Log
                {
                    LogText = $"Deleting file {backupFile}",
                    StartTime = DateTime.Now,
                };
                if (revert)
                {
                    var backedUpFile = Path.Combine(
                        new[]
                        {
                            DirectoryOps.DecodeBaseDirectory(file.Base),
                            file.Path,
                            file.BackedupValue,
                        }
                    );
                    if (!File.Exists(backedUpFile))
                        return true;
                }
                var fileDeleted = DeleteFile(backupFile);
                if (!fileDeleted && !revert)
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
        /// moves file
        /// handles long paths as well
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        /// <returns></returns>
        static bool MoveFile(string source, string destination)
        {
            try
            {
                File.Move(source, destination);
            }
            catch
            {
                if (!LongPathFileOperator.MoveFile(source, destination))
                {
                    var longPathOperator = "LongPathOperator.exe";
                    if (!File.Exists(longPathOperator))
                        File.WriteAllBytes(longPathOperator, Properties.Resources.LongPathOperator);
                    string args = $"-t4 -i\"{source}\" -o\"{destination}\"";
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
            return !File.Exists(source);
        }

        /// <summary>
        /// backs up the file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        internal static bool BackUpFile(BackupFile file, bool revert = false)
        {
            try
            {
                var locationDirectory = DirectoryOps.DecodeBaseDirectory(file.Base);
                if (!Directory.Exists(locationDirectory))
                    return true;
                locationDirectory = Path.Combine(locationDirectory, file.Path);
                if (!Directory.Exists(locationDirectory))
                    return true;
                var backupFile = !revert
                    ? Path.Combine(locationDirectory, file.Value)
                    : Path.Combine(locationDirectory, file.BackedupValue);
                if (!File.Exists(backupFile))
                    return true;
                var backedUpFile = !revert
                    ? Path.Combine(locationDirectory, file.BackedupValue)
                    : Path.Combine(locationDirectory, file.Value);
                _operationLog = new Log
                {
                    LogText = $"Backingup file {backupFile}",
                    StartTime = DateTime.Now,
                };
                var fileMoved = MoveFile(backupFile, backedUpFile);
                if (!fileMoved && !revert)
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
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(null, new LogEventArgs { OperationLog = _operationLog });
        }

        /// <summary>
        /// changes the strucure of vsix directroies
        /// </summary>
        /// <param name="dir"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static void FormatVsixFilesAndDirectories(string dir)
        {
            try
            {
                var correctableDirs = Directory.GetDirectories(
                    dir,
                    "*%20*",
                    SearchOption.TopDirectoryOnly
                );
                if (correctableDirs?.Count() > 0)
                {
                    foreach (var subDir in correctableDirs)
                    {
                        var newDir = Path.Combine(
                            Path.GetDirectoryName(subDir),
                            Path.GetFileName(subDir).Replace("%20", " ").Trim()
                        );
                        if (Directory.Exists(newDir))
                            DirectoryOps.DeleteDirectory(newDir);
                        Directory.Move(subDir, newDir);
                    }
                }
                var correctableFiles = Directory.GetFiles(
                    dir,
                    "*%20*",
                    SearchOption.TopDirectoryOnly
                );
                if (correctableFiles?.Count() > 0)
                {
                    foreach (var fl in correctableFiles)
                    {
                        var newFlNm = Path.Combine(
                            dir,
                            Path.GetFileNameWithoutExtension(fl).Replace("%20", " ").Trim()
                                + Path.GetExtension(fl)
                        );
                        if (File.Exists(newFlNm))
                            File.Delete(newFlNm);
                        File.Move(fl, newFlNm);
                    }
                }
                var subDirs = Directory.GetDirectories(dir, "**", SearchOption.TopDirectoryOnly);
                if (subDirs?.Count() > 0)
                {
                    foreach (var subDir in subDirs)
                    {
                        FormatVsixFilesAndDirectories(subDir);
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// sets the installedbymsi property to true
        /// </summary>
        /// <param name="dir"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        internal static void SetInstallByMsiTrue(string dir)
        {
            try
            {
                var extensionFiles = Directory.EnumerateFiles(
                    dir,
                    "extension.vsixmanifest",
                    SearchOption.AllDirectories
                );
                foreach (var extnFl in extensionFiles)
                {
                    var doc = XDocument.Parse(File.ReadAllText(extnFl, Encoding.UTF8));
                    var defNmSpc = doc.Root.GetDefaultNamespace();
                    var installNode = doc
                        .Root.Descendants(defNmSpc + "Installation")
                        ?.FirstOrDefault();
                    if (installNode != null)
                    {
                        var installByMsiAttribute = installNode.Attribute("InstalledByMsi");
                        if (installByMsiAttribute == null)
                        {
                            installNode.Add(new XAttribute("InstalledByMsi", true));
                        }
                        else
                        {
                            installByMsiAttribute.Value = "true";
                        }
                        doc.Save(extnFl);
                    }
                }
            }
            catch { }

            return;
        }
    }
}
