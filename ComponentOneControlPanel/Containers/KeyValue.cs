using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using C1.Tools.ComponentOneControlPanel.Operations;
using Microsoft.Win32;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// values in the registry entry
    /// </summary>
    public class KeyValue
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Base { get; set; }
        public string Value { get; set; }

        /// <summary>
        /// writes values to a registry key
        /// </summary>
        /// <param name="mainKey"></param>
        /// <returns></returns>
        public bool WriteValue(RegistryKey mainKey)
        {
            try
            {
                var value = "";
                if (!string.IsNullOrEmpty(Base))
                {
                    value = DirectoryOps.DecodeBaseDirectory(Base);
                }
                value = Path.Combine(value, Value);
                switch (Type)
                {
                    case "string":
                    {
                        mainKey.SetValue(Name, value, RegistryValueKind.String);
                        break;
                    }
                    case "stringx":
                    {
                        mainKey.SetValue(Name, value, RegistryValueKind.ExpandString);
                        break;
                    }
                    case "word":
                    {
                        mainKey.SetValue(Name, Convert.ToInt32(value, 16), RegistryValueKind.DWord);
                        break;
                    }
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
