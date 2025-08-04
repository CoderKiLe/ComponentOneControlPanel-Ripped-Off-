using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// performs various license related operations
    /// </summary>
    internal class LicenseOps
    {
        /// <summary>
        /// adds an 30 days eval key
        /// </summary>
        internal static void AddEvalKey(bool old = false)
        {
            if (!old)
            {
                try
                {
                    var folder = DirectoryOps.DecodeBaseDirectory("pgmdata");
                    folder = Path.Combine(folder, "GrapeCity");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
#if !JP
                    folder = Path.Combine(folder, "331cf6cd-b73c-429f-ba79-fa2f85eebd68");
#else
                    folder = Path.Combine(folder, "154b86e3-6b5b-4b2e-acdc-91d24d249879");
#endif
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
                    var infoFile = new XDocument();
#if !JP
                    infoFile.Add(
                        new XElement(
                            "Product",
                            new XAttribute("Name", "ComponentOne Studio Enterprise")
                        )
                    );
#else
                    infoFile.Add(
                        new XElement(
                            "Product",
                            new XAttribute("Name", "ComponentOne Studio Enterprise JP")
                        )
                    );
#endif
                    infoFile.Save(Path.Combine(folder, ".info"), SaveOptions.None);
                    var gclmExe = Path.Combine(
                        new string[]
                        {
                            DirectoryOps.DecodeBaseDirectory("pgmdata"),
                            "GrapeCity",
                            "gclm",
                            "gclm.exe",
                        }
                    );
                    if (!File.Exists(gclmExe))
                        return;
#if !JP
                    var licxargs = string.Format(
                        "331cf6cd-b73c-429f-ba79-fa2f85eebd68 -init \"{0}\"",
                        App.Current.Resources["gcEvalKey"].ToString()
                    );
#else
                    var licxargs = string.Format(
                        "154b86e3-6b5b-4b2e-acdc-91d24d249879 -init \"{0}\"",
                        App.Current.Resources["gcEvalKey"].ToString()
                    );
                    return;
#endif
                    var process = new Process();
                    var startinfo = new ProcessStartInfo();
                    startinfo.CreateNoWindow = !Properties.Settings.Default.DisplayUnZip;
                    startinfo.WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden;
                    startinfo.FileName = gclmExe;
                    startinfo.Arguments = licxargs;
                    process.StartInfo = startinfo;
                    process.Start();
                    process.WaitForExit();
                }
                catch { }
                AddEvalKey(true);
            }
            else
            {
                try
                {
                    var licxe = Path.Combine(
                        DirectoryOps.DecodeBaseDirectory("comnfls"),
                        @"ComponentOne Shared\C1LicenseActivation.exe"
                    );
                    if (!File.Exists(licxe))
                        return;
                    var licxargs = App.Current.Resources["EvalLicenseString"].ToString();
                    var process = new Process();
                    var startinfo = new ProcessStartInfo();
                    startinfo.CreateNoWindow = !Properties.Settings.Default.DisplayUnZip;
                    startinfo.WindowStyle = Properties.Settings.Default.DisplayUnZip
                        ? ProcessWindowStyle.Normal
                        : ProcessWindowStyle.Hidden;
                    startinfo.FileName = licxe;
                    startinfo.Arguments = licxargs;
                    process.StartInfo = startinfo;
                    process.Start();
                    process.WaitForExit();
                }
                catch { }
            }
        }
    }
}
