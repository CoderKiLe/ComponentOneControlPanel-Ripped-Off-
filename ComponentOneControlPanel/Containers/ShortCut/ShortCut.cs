using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Operations;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for a shortcut
    /// created by the installer
    /// </summary>
    public class ShortCut
    {
        public event EventHandler LogGenerated;
        public string LongName { get; set; }
        public string TargetBase { get; set; }
        public string TargetDirectory { get; set; }
        public string TargetName { get; set; }
        public string LocationBase { get; set; }
        public string LocationDirectory { get; set; }
        public string Icon { get; set; }
        public string WorkingDirectory { get; set; }
        public string TranslatedName { get; set; }
        public ShortCutArgument Argument { get; set; }
        Log _operationLog;

        /// <summary>
        /// creates the shortcut
        /// </summary>
        /// <returns></returns>
        internal bool InstallShortCut()
        {
            try
            {
                TargetBase = DirectoryOps.DecodeBaseDirectory(TargetBase);
                LocationBase = DirectoryOps.DecodeBaseDirectory(LocationBase);
                if (
                    string.IsNullOrEmpty(LongName)
                    || string.IsNullOrEmpty(TargetBase)
                    || string.IsNullOrEmpty(TargetDirectory)
                    || string.IsNullOrEmpty(TargetName)
                    || string.IsNullOrEmpty(LocationBase)
                    || string.IsNullOrEmpty(LocationDirectory)
                )
                    return true;
                if (TargetDirectory == ".")
                    TargetDirectory = "";
                if (LocationDirectory == ".")
                    LocationDirectory = "";
                TargetName = Path.Combine(new[] { TargetBase, TargetDirectory, TargetName });
                if (!File.Exists(TargetName))
                    return true;
                LongName =
                    $"{Path.Combine(new[] { LocationBase, LocationDirectory, LongName })}.lnk";
                _operationLog = new Log
                {
                    LogText = $"Creating shotcut {LongName}",
                    StartTime = DateTime.Now,
                };
                if (!Directory.Exists(LocationBase))
                    Directory.CreateDirectory(LocationBase);

                LocationDirectory = Path.Combine(LocationBase, LocationDirectory);
                if (!Directory.Exists(LocationDirectory))
                    Directory.CreateDirectory(LocationDirectory);

                var tpe = Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")); //Windows Script Host Shell Object
                var shell = Activator.CreateInstance(tpe);
                try
                {
                    var lnk = tpe.InvokeMember(
                        "CreateShortcut",
                        BindingFlags.InvokeMethod,
                        null,
                        shell,
                        new object[] { LongName }
                    );
                    tpe.InvokeMember(
                        "TargetPath",
                        BindingFlags.SetProperty,
                        null,
                        lnk,
                        new object[] { TargetName }
                    );
                    if (
                        !string.IsNullOrEmpty(WorkingDirectory)
                        && Directory.Exists(WorkingDirectory)
                    )
                    {
                        tpe.InvokeMember(
                            "WorkingDirectory",
                            BindingFlags.SetProperty,
                            null,
                            lnk,
                            new object[] { WorkingDirectory }
                        );
                    }
                    if (!string.IsNullOrEmpty(Icon))
                    {
                        Icon = Path.Combine(
                            new[]
                            {
                                DirectoryOps.DecodeBaseDirectory("comnfls"),
                                "ComponentOne Icons",
                                Icon,
                            }
                        );
                        tpe.InvokeMember(
                            "IconLocation",
                            BindingFlags.SetProperty,
                            null,
                            lnk,
                            new object[] { Icon }
                        );
                    }
                    if (Argument != null)
                    {
                        var argument = "";
                        if (!string.IsNullOrEmpty(Argument.Base))
                        {
                            argument = DirectoryOps.DecodeBaseDirectory(Argument.Base);
                        }
                        if (!string.IsNullOrEmpty(argument))
                        {
                            argument = Path.Combine(argument, Argument.Path);
                            tpe.InvokeMember(
                                "Arguments",
                                BindingFlags.SetProperty,
                                null,
                                lnk,
                                new object[] { argument }
                            );
                        }
                        else
                            argument = Argument.Path;
                    }
                    tpe.InvokeMember("Save", BindingFlags.InvokeMethod, null, lnk, null);
                    if (!string.IsNullOrEmpty(TranslatedName))
                    {
                        TranslatedName =
                            $"{Path.Combine(new[] { LocationBase, LocationDirectory, TranslatedName })}.lnk";
                        File.Move(LongName, TranslatedName);
                    }
                    EndLog(true);
                }
                catch (Exception ex)
                {
                    EndLog(false, ex.Message);
                }
                finally
                {
                    Marshal.FinalReleaseComObject(shell);
                }
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result, string errorMsg = "")
        {
            _operationLog.EndTime = DateTime.Now;
            _operationLog.Result = result;
            _operationLog.Error = errorMsg;
            var timeTaken = (_operationLog.EndTime - _operationLog.StartTime);
            _operationLog.TotalTime =
                $"{timeTaken.Minutes}m:{timeTaken.Seconds}s{timeTaken.Milliseconds}ms";
            LogGenerated?.Invoke(this, new LogEventArgs { OperationLog = _operationLog });
        }
    }
}
