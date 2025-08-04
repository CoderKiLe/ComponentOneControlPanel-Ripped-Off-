using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Operations;
using Microsoft.Win32;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for registry entry
    /// </summary>
    public class RegistryEntry
    {
        internal event EventHandler LogGenerated;
        Log _operationLog;
        public string Base { get; set; }
        public string BaseValue { get; set; }
        public string Name { get; set; }
        public bool NoWow64 { get; set; }

        public List<string> Tags { get; set; }
        public string DefaultRootDir { get; set; }
        public string DefaultValue { get; set; }
        public List<KeyValue> Keys { get; set; }
        public List<RegitryChildKey> ChildKeys { get; set; }

        /// <summary>
        /// removes an entry for registry
        /// </summary>
        /// <returns></returns>
        internal bool Remove(out string errorMessage)
        {
            errorMessage = string.Empty;
            var is64Bit = RegistryOps.CheckIf64();
            _operationLog = new Log
            {
                LogText = $"Removing registry {Name}",
                StartTime = DateTime.Now,
            };
            try
            {
                switch (Base.ToLower())
                {
                    case "hklm":
                    {
                        if (!NoWow64 && is64Bit && !string.IsNullOrEmpty(BaseValue))
                        {
                            BaseValue = BaseValue.Replace("SOFTWARE", @"SOFTWARE\Wow6432Node");
                        }
                        using (var rootReg = Registry.LocalMachine.OpenSubKey(BaseValue, true))
                        {
                            if (rootReg != null)
                            {
                                var subKey = rootReg.OpenSubKey(Name, false);
                                if (subKey == null)
                                    return true;
                                rootReg.DeleteSubKeyTree(Name);
                            }
                        }
                        break;
                    }
                    case "hkcr":
                    {
                        Name = Path.Combine(BaseValue, Name);
                        if (Registry.ClassesRoot.OpenSubKey(Name) == null)
                            return true;
                        Registry.ClassesRoot.DeleteSubKeyTree(Name);
                        break;
                    }
                    case "hkcu":
                    {
                        Name = Path.Combine(BaseValue, Name);
                        if (Registry.CurrentUser.OpenSubKey(Name) == null)
                            return true;
                        Registry.CurrentUser.DeleteSubKeyTree(Name);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                EndLog(false, errorMessage);
                return false;
            }
            EndLog(true, string.Empty);
            return true;
        }

        /// <summary>
        /// Adds a registry key
        /// </summary>
        /// <param name="checkTags"></param>
        /// <param name="noVS2022"></param>
        /// <param name="is64Bit"></param>
        /// <param name="errMessage"></param>
        /// <returns></returns>
        internal bool Add(
            bool checkTags,
            bool noVS2022,
            bool is64Bit,
            List<string> installOptions,
            out string errMessage
        )
        {
            errMessage = string.Empty;
            try
            {
                if (Tags?.Count > 0 && installOptions != null)
                {
                    bool areAllOptionsNotSelected = Tags.Any(item =>
                        !installOptions.Contains(item)
                    );
                    if (areAllOptionsNotSelected)
                    {
                        return true;
                    }
                }
                if (noVS2022 && NoWow64)
                    return true;
                RegistryKey subKey = null;
                _operationLog = new Log
                {
                    LogText = $"Adding registry {Name}",
                    StartTime = DateTime.Now,
                };
                switch (Base.ToLower())
                {
                    case "hklm":
                    {
                        if (!NoWow64 && is64Bit && !string.IsNullOrEmpty(BaseValue))
                        {
                            BaseValue = BaseValue.Replace("SOFTWARE", @"SOFTWARE\Wow6432Node");
                        }
                        using (var rootReg = Registry.LocalMachine.OpenSubKey(BaseValue, true))
                        {
                            if (rootReg == null)
                                return true;
                            subKey = rootReg.CreateSubKey(Name, true);
                            subKey = rootReg.OpenSubKey(Name, true);
                            if (!string.IsNullOrEmpty(DefaultRootDir))
                            {
                                var directory = DirectoryOps.DecodeBaseDirectory(DefaultRootDir);
                                if (!string.IsNullOrEmpty(directory))
                                {
                                    directory = Path.Combine(directory, DefaultValue);
                                    if (!Directory.Exists(directory))
                                        return true;
                                    subKey.SetValue("", directory);
                                }
                            }
                        }
                        break;
                    }
                    case "hkcr":
                    {
                        var subKeyName = Path.Combine(new[] { BaseValue, Name });
                        Registry.ClassesRoot.CreateSubKey(subKeyName);
                        subKey = Registry.ClassesRoot.OpenSubKey(subKeyName, true);
                        if (DefaultRootDir == null && DefaultValue != null)
                        {
                            subKey.SetValue("", DefaultValue);
                            break;
                        }
                        if (!string.IsNullOrEmpty(DefaultRootDir))
                        {
                            var directory = DirectoryOps.DecodeBaseDirectory(DefaultRootDir);
                            if (!string.IsNullOrEmpty(directory))
                            {
                                directory = Path.Combine(directory, DefaultValue);
                                var index = directory.IndexOf(" '");
                                directory =
                                    (index >= 0) ? directory.Substring(0, index) : directory;
                                if (!Directory.Exists(directory) && !File.Exists(directory))
                                    return true;
                                subKey.SetValue("", directory);
                            }
                        }
                        break;
                    }
                    case "hkcu":
                    {
                        var subKeyName = Path.Combine(new[] { BaseValue, Name });
                        Registry.CurrentUser.CreateSubKey(subKeyName);
                        subKey = Registry.CurrentUser.OpenSubKey(subKeyName, true);
                        if (DefaultRootDir == null && DefaultValue != null)
                        {
                            subKey.SetValue("", DefaultValue);
                            break;
                        }
                        if (!string.IsNullOrEmpty(DefaultRootDir))
                        {
                            var directory = DirectoryOps.DecodeBaseDirectory(DefaultRootDir);
                            if (!string.IsNullOrEmpty(directory))
                            {
                                directory = Path.Combine(directory, DefaultValue);
                                var index = directory.IndexOf(" '");
                                directory =
                                    (index >= 0) ? directory.Substring(0, index) : directory;
                                if (!Directory.Exists(directory) && !File.Exists(directory))
                                    return true;
                                subKey.SetValue("", directory);
                            }
                        }

                        break;
                    }
                }
                if (Keys?.Count > 0 && subKey != null)
                {
                    foreach (var key in Keys)
                    {
                        if (!key.WriteValue(subKey))
                            throw new Exception();
                    }
                }
                if (ChildKeys?.Count > 0 && subKey != null)
                {
                    foreach (var key in ChildKeys)
                    {
                        if (!key.WriteValue(subKey))
                            throw new Exception();
                    }
                }
                EndLog(true);
            }
            catch (Exception ex)
            {
                errMessage = ex.Message;
                EndLog(false, ex.Message);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ends log creation
        /// </summary>
        void EndLog(bool result, string error = "")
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
