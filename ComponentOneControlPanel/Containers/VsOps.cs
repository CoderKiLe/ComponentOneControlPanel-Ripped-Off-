using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.Tools.ComponentOneControlPanel.Operations;
using Newtonsoft.Json.Linq;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// class to perform various
    /// Visual Studio related operation
    /// </summary>
    internal class VsOps
    {
        internal static string VS2019PreviewExtension;
        internal static string VS2019CommunityExtension;
        internal static string VS2019ProfessionalExtension;
        internal static string VS2019EnterpriseExtension;
        internal static string VS2022PreviewExtension;
        internal static string VS2022CommunityExtension;
        internal static string VS2022ProfessionalExtension;
        internal static string VS2022EnterpriseExtension;
        internal static string VS2022PreviewIDE;
        internal static string VS2022CommunityIDE;
        internal static string VS2022ProfessionalIDE;
        internal static string VS2022EnterpriseIDE;

        /// <summary>
        /// populates the values
        /// of the various visual studio directories
        /// </summary>
        internal static void PopulateVsDirectories()
        {
            try
            {
                var tempFolder = RegistryOps.GetDownLoadFolderFromRegistry();
                tempFolder = Path.Combine(tempFolder, Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempFolder);
                var vsWhere = Path.Combine(tempFolder, "vswhere.exe");
                File.WriteAllBytes(vsWhere, Properties.Resources.vswhere);
                var vsWhereBat = Path.Combine(tempFolder, "testvs.bat");
                File.WriteAllText(vsWhereBat, Properties.Resources.testvsdirs);
                var prc = new Process();
                var startInfo = new ProcessStartInfo
                {
                    FileName = Path.Combine(tempFolder, "testvs.bat"),
                    Arguments = "\"" + tempFolder + "\"",
                    CreateNoWindow = !Properties.Settings.Default.DisplayUnZip,
                    WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden,
                };
                prc.StartInfo = startInfo;
                prc.Start();
                prc.WaitForExit();
                var vsDetailsFile = Path.Combine(tempFolder, "vsdetails.txt");
                var json = File.ReadAllText(vsDetailsFile);
                var vsArray = JArray.Parse(json);
                var vs2019Instances = vsArray
                    .Where(v =>
                        v["installationVersion"] != null
                        && v["installationVersion"].ToString().StartsWith("16")
                    )
                    ?.ToList();
                foreach (var instance in vs2019Instances)
                {
                    var productID = instance["productId"]?.ToString();
                    if (string.IsNullOrEmpty(productID))
                        continue;
                    productID = productID.ToLower();
                    var productPath = instance["productPath"]?.ToString();
                    if (string.IsNullOrEmpty(productPath))
                        continue;
                    var channelID = instance["channelId"]?.ToString();
                    var extensionsDir = "";
                    try
                    {
                        if (!File.Exists(productPath))
                            continue;
                        var ideDir = Path.GetDirectoryName(productPath);
                        extensionsDir = Path.Combine(ideDir, "Extensions");
                        if (!Directory.Exists(extensionsDir))
                            continue;
                    }
                    catch
                    {
                        continue;
                    }
                    switch (productID)
                    {
                        case "microsoft.visualstudio.product.community":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2019PreviewExtension = extensionsDir;
                            }
                            else
                            {
                                VS2019CommunityExtension = extensionsDir;
                            }

                            break;
                        }
                        case "microsoft.visualstudio.product.professional":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2019PreviewExtension = extensionsDir;
                            }
                            else
                            {
                                VS2019ProfessionalExtension = extensionsDir;
                            }

                            break;
                        }

                        case "microsoft.visualstudio.product.enterprise":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2019PreviewExtension = extensionsDir;
                            }
                            else
                            {
                                VS2019EnterpriseExtension = extensionsDir;
                            }
                            break;
                        }
                    }
                }
                var vs2022Instances = vsArray
                    .Where(v =>
                        v["installationVersion"] != null
                        && v["installationVersion"].ToString().StartsWith("17")
                    )
                    ?.ToList();
                foreach (var instance in vs2022Instances)
                {
                    var productID = instance["productId"]?.ToString();
                    if (string.IsNullOrEmpty(productID))
                        continue;
                    productID = productID.ToLower();
                    var productPath = instance["productPath"]?.ToString();
                    if (string.IsNullOrEmpty(productPath))
                        continue;
                    var channelID = instance["channelId"]?.ToString();
                    var extensionsDir = "";
                    var ideDir = "";
                    try
                    {
                        if (!File.Exists(productPath))
                            continue;
                        ideDir = Path.GetDirectoryName(productPath);
                        extensionsDir = Path.Combine(ideDir, "Extensions");
                        if (!Directory.Exists(extensionsDir))
                            continue;
                    }
                    catch
                    {
                        continue;
                    }
                    switch (productID)
                    {
                        case "microsoft.visualstudio.product.community":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2022PreviewExtension = extensionsDir;
                                VS2022PreviewIDE = ideDir;
                            }
                            else
                            {
                                VS2022CommunityExtension = extensionsDir;
                                VS2022CommunityIDE = ideDir;
                            }

                            break;
                        }
                        case "microsoft.visualstudio.product.professional":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2022PreviewExtension = extensionsDir;
                                VS2022PreviewIDE = ideDir;
                            }
                            else
                            {
                                VS2022ProfessionalExtension = extensionsDir;
                                VS2022ProfessionalIDE = ideDir;
                            }

                            break;
                        }

                        case "microsoft.visualstudio.product.enterprise":
                        {
                            if (channelID.ToLower().EndsWith("preview"))
                            {
                                VS2022PreviewExtension = extensionsDir;
                                VS2022PreviewIDE = ideDir;
                            }
                            else
                            {
                                VS2022EnterpriseExtension = extensionsDir;
                                VS2022EnterpriseIDE = ideDir;
                            }
                            break;
                        }
                    }
                }
                DoubleCheckVS19Details();
                DoubleCheckVS22Details();
            }
            catch { }
        }

        /// <summary>
        /// double checking vs19 directories
        /// from know directories
        /// in case vswhere does not work
        /// </summary>
        static void DoubleCheckVS19Details()
        {
            var pgmFilesPath = RegistryOps.CheckIf64()
                ? Environment.GetEnvironmentVariable("ProgramFiles(x86)")
                : Environment.GetEnvironmentVariable("ProgramFiles");
            var extendir = "";
            if (string.IsNullOrEmpty(VS2019CommunityExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2019",
                            "Community",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2019CommunityExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2019ProfessionalExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2019",
                            "Professional",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2019ProfessionalExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2019PreviewExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2019",
                            "Preview",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2019PreviewExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2019EnterpriseExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2019",
                            "Enterprise",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2019EnterpriseExtension = extendir;
                    }
                }
                catch { }
            }
        }

        /// <summary>
        /// double checking vs22 directories
        /// from know directories
        /// in case vswhere does not work
        /// </summary>
        static void DoubleCheckVS22Details()
        {
            var pgmFilesPath = Environment.GetEnvironmentVariable("ProgramFiles");
            var extendir = "";
            if (string.IsNullOrEmpty(VS2022CommunityExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2022",
                            "Community",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2022CommunityExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2022ProfessionalExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2022",
                            "Professional",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2022ProfessionalExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2022PreviewExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2022",
                            "Preview",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2022PreviewExtension = extendir;
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(VS2022EnterpriseExtension))
            {
                try
                {
                    extendir = Path.Combine(
                        new string[]
                        {
                            pgmFilesPath,
                            "Microsoft Visual Studio",
                            "2022",
                            "Enterprise",
                            "Common7",
                            "IDE",
                            "Extensions",
                        }
                    );
                    if (Directory.Exists(extendir))
                    {
                        VS2022EnterpriseExtension = extendir;
                    }
                }
                catch { }
            }
        }
    }
}
