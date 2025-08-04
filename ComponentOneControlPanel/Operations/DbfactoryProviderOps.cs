using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using C1.Tools.ComponentOneControlPanel.Containers;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs actions related to DbProviderFactories
    /// in machine.confi file
    /// </summary>
    internal class DbfactoryProviderOps
    {
        internal static event EventHandler LogGenerated;
        static Log _operationLog;

        /// <summary>
        /// Adds dbfactory entries to machine.config file
        /// </summary>
        internal static void AddEntries(
            string machineConfigFile,
            List<DbFactoryProvider> addDBFactories
        )
        {
            try
            {
                var machineDoc = XDocument.Parse(
                    File.ReadAllText(machineConfigFile, Encoding.UTF8)
                );
                var ns = machineDoc.Root.GetDefaultNamespace();
                var dbFactories = machineDoc.Root.Descendants(ns + "DbProviderFactories").First();
                if (dbFactories != null)
                {
                    _operationLog = new Log
                    {
                        LogText = $"Adding DbFactory Entries",
                        StartTime = DateTime.Now,
                    };
                    var elementsToKeep = dbFactories
                        .Descendants()
                        .Where(elem =>
                            !addDBFactories.Any(n => n.Name == elem.Attribute("name")?.Value)
                        )
                        .ToList();
                    foreach (var element in addDBFactories)
                    {
                        elementsToKeep.Add(
                            new XElement(
                                "add",
                                new XAttribute("name", element.Name),
                                new XAttribute("invariant", element.Name),
                                new XAttribute("description", element.Desc),
                                new XAttribute("type", element.Type)
                            )
                        );
                    }
                    dbFactories.RemoveAll();
                    foreach (var elem in elementsToKeep)
                    {
                        dbFactories.Add(elem);
                    }
                    machineDoc.Save(machineConfigFile, SaveOptions.None);
                    EndLog(true);
                }
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
        }

        /// <summary>
        /// removes the dbfactory entries for the specified ones
        ///
        /// </summary>
        /// <param name="machineConfigFile"></param>
        /// <param name="removeDBFactories"></param>
        internal static void RemoveEntries(
            string machineConfigFile,
            List<DbFactoryProvider> removeDBFactories
        )
        {
            try
            {
                var machineDoc = XDocument.Parse(
                    File.ReadAllText(machineConfigFile, Encoding.UTF8)
                );
                var ns = machineDoc.Root.GetDefaultNamespace();
                var dbFactories = machineDoc.Root.Descendants(ns + "DbProviderFactories").First();

                if (dbFactories != null)
                {
                    _operationLog = new Log
                    {
                        LogText = $"Removing DbFactory Entries",
                        StartTime = DateTime.Now,
                    };
                    var elementsToKeep = dbFactories
                        .Descendants()
                        .Where(elem =>
                            !removeDBFactories.Any(n => n.Name == elem.Attribute("name")?.Value)
                        )
                        .ToList();
                    dbFactories.RemoveAll();
                    foreach (var elem in elementsToKeep)
                    {
                        dbFactories.Add(elem);
                    }
                    machineDoc.Save(machineConfigFile, SaveOptions.None);
                    EndLog(true, string.Empty);
                }
            }
            catch (Exception ex)
            {
                EndLog(false, ex.Message);
            }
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
