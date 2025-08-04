using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using Microsoft.Win32;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// container for registry subkey
    /// </summary>
    public class RegitryChildKey
    {
        public string Name { get; set; }
        public List<RegistrySubkeyValueString> Strings { get; set; }

        /// <summary>
        /// creates a subkey and assings values
        /// </summary>
        /// <param name="mainKey"></param>
        /// <returns></returns>
        public bool WriteValue(RegistryKey mainKey)
        {
            try
            {
                var subKey = mainKey.CreateSubKey(Name, true);
                subKey = mainKey.OpenSubKey(Name, true);
                foreach (var str in Strings)
                {
                    var value = str.Value == "dttm" ? DateTime.Now.ToString() : str.Value;
                    if (!string.IsNullOrEmpty(str.Base))
                    {
                        var bse = DirectoryOps.DecodeBaseDirectory(str.Base);
                        if (string.IsNullOrEmpty(bse))
                            continue;
                        if (!Path.IsPathRooted(bse))
                            continue;
                        value = Path.Combine(bse, value);
                        if (!Directory.Exists(value) && !File.Exists(value))
                            continue;
                    }
                    subKey.SetValue(str.Name, value);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// subkey values
    /// </summary>
    public class RegistrySubkeyValueString
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Base { get; set; }
    }
}
