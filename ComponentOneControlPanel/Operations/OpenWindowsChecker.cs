using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    [Serializable]
    public class OpenWindowsChecker : MarshalByRefObject
    {
        private T CreateOnAppDomain<T>(AppDomain domain)
        {
            var type = typeof(T);
            return (T)domain.CreateInstanceFromAndUnwrap(type.Assembly.Location, type.FullName);
        }

        public List<string> GetOpenWindows()
        {
            var allOpenWindows = new List<string>();
            var appdomainSetup = new AppDomainSetup();
            appdomainSetup.ApplicationBase = @"C:\WINDOWS\Microsoft.NET\Framework\v4.0.30319";
            AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(
                Domain_AssemblyResolve
            );
            var domain = AppDomain.CreateDomain(Guid.NewGuid().ToString(), null, appdomainSetup);
            var loader = CreateOnAppDomain<OpenWindowsChecker>(domain);

            if (loader != null)
            {
                allOpenWindows = loader.LoadInDomainAndOpenWindows(domain);
            }
            AppDomain.Unload(domain);
            return allOpenWindows;
        }

        public List<string> LoadInDomainAndOpenWindows(AppDomain dmn)
        {
            var openWindows = new List<string>();
            dmn.AssemblyResolve += Domain_AssemblyResolve;
            var assemBly = dmn.Load(Properties.Resources.Interop_SHDocVw);
            Type shellWindow = assemBly.GetType("SHDocVw.ShellWindowsClass");
            Type ieExplorer = assemBly.GetType("SHDocVw.InternetExplorer");
            IEnumerable shellWindows = null;
            try
            {
                if (shellWindows == null)
                {
                    shellWindows = Activator.CreateInstance(shellWindow) as IEnumerable;
                }

                foreach (var o in shellWindows)
                {
                    string typeName = ComHelper.GetTypeName(o);
                    Type objectType = assemBly.GetType("SHDocVw." + typeName);
                    if (objectType.IsAssignableFrom(ieExplorer))
                    {
                        var props = objectType.GetProperties(
                            BindingFlags.FlattenHierarchy
                                | BindingFlags.Public
                                | BindingFlags.Instance
                        );
                        PropertyInfo fullNameProp = props
                            .Where(t => t.Name == "FullName")
                            .FirstOrDefault();
                        PropertyInfo locationUrlProp = props
                            .Where(t => t.Name == "LocationURL")
                            .FirstOrDefault();
                        if (fullNameProp == null || locationUrlProp == null)
                            continue;
                        var fulleNameValue = fullNameProp.GetValue(o, null) as string;
                        var locationURLValue = locationUrlProp.GetValue(o, null) as string;
                        string processType = Path.GetFileNameWithoutExtension(fulleNameValue)
                            .ToLower();

                        if (
                            processType.Equals("explorer")
                            && (locationURLValue.ToLower().Contains("componentone"))
                        )
                        {
                            var localPath = new Uri(locationURLValue).LocalPath;
                            var mydocuments = DirectoryOps.DecodeBaseDirectory("mydocuments");
                            var pgmFls = DirectoryOps.DecodeBaseDirectory("pgmfls");
                            var vs2k12extensions = DirectoryOps.DecodeBaseDirectory(
                                "vs2k12extensions"
                            );
                            var vs2k13extensions = DirectoryOps.DecodeBaseDirectory(
                                "vs2k13extensions"
                            );
                            var vs2k10extensions = DirectoryOps.DecodeBaseDirectory(
                                "vs2k10extensions"
                            );
                            var vs2k15extensions = DirectoryOps.DecodeBaseDirectory(
                                "vs2k15extensions"
                            );
                            var vs2k17extensions = DirectoryOps.DecodeBaseDirectory(
                                "vs2k17extensions"
                            );
                            var c1shortcutsmenu = DirectoryOps.DecodeBaseDirectory(
                                "c1shortcutsmenu"
                            );
                            if (
                                !string.IsNullOrEmpty(mydocuments)
                                && localPath.Contains(mydocuments)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);
                            if (
                                !string.IsNullOrEmpty(pgmFls)
                                && localPath.Contains(pgmFls)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(vs2k12extensions)
                                && localPath.Contains(vs2k12extensions)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(vs2k13extensions)
                                && localPath.Contains(vs2k13extensions)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(vs2k10extensions)
                                && localPath.Contains(vs2k10extensions)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(vs2k15extensions)
                                && localPath.Contains(vs2k15extensions)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(vs2k17extensions)
                                && localPath.Contains(vs2k17extensions)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);

                            if (
                                !string.IsNullOrEmpty(c1shortcutsmenu)
                                && localPath.Contains(c1shortcutsmenu)
                                && !openWindows.Contains(localPath)
                            )
                                openWindows.Add(localPath);
                        }
                    }
                }
            }
            catch (Exception ex) { }
            return openWindows;
        }

        Assembly Domain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            var nm = args.Name.Split(new char[] { ',' })[0];

            //nm = string.Format("{0}.dll", nm);
            //var complete = Path.Combine(GlobalVariables.AssemblyFolder, nm);
            //if (File.Exists(complete))
            //{
            //    var retass = Assembly.LoadFile(complete);
            //    return retass;
            //}
            //try
            //{
            //    var packagesFolder = ((AppDomain)sender).GetData("PackagesFolder").ToString();
            //    if (!string.IsNullOrEmpty(packagesFolder) && Directory.Exists(packagesFolder))
            //    {
            //        var pkgFl = Directory.GetFiles(packagesFolder, nm, SearchOption.AllDirectories)?.FirstOrDefault();
            //        if (pkgFl != null)
            //        {

            //            var retAss = Assembly.LoadFile(pkgFl);
            //            return retAss;
            //        }
            //    }

            //    var rootPath = Misc.CheckIf64() ? Environment.GetEnvironmentVariable("ProgramFiles(x86)")
            //        : Environment.GetEnvironmentVariable("ProgramFiles");
            //    rootPath = Path.Combine(rootPath, "ComponentOne");
            //    var fls = Directory.GetFiles(rootPath, nm, SearchOption.AllDirectories)?.FirstOrDefault();
            //    if (fls != null)
            //    {

            //        var retAss = Assembly.LoadFile(fls);
            //        return retAss;
            //    }

            //}
            //catch (Exception ex)
            //{

            //}

            return null;
        }
    }
}
