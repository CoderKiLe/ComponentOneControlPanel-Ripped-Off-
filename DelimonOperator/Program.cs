using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace DelimonOperator
{
    internal class Program
    {
        static string _input;
        static string _output;
        static string _typeofOperation="0";
        static void Main(string[] args)
        {
            try
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("-i")) _input = arg.Substring(2);
                    if (arg.StartsWith("-o")) _output = arg.Substring(2);
                    if (arg.StartsWith("-t")) _typeofOperation = arg.Substring(2);
                }
                switch (int.Parse(_typeofOperation))
                {
                    case 1:
                        {
                            DeleteFolder(_input);
                            break;
                        }
                    case 2: 
                        {
                            MoveFolder(_input,_output);
                            break;
                        }
                    case 3:
                        {
                            DeleteFile(_input);
                            break;
                        }
                    case 4:
                        {
                            MoveFile(_input,_output);
                            break;
                        }
                }
            }
            catch
            {

            }
           
        }
        /// <summary>
        /// deletes directory
        /// </summary>
        /// <param name="folder"></param>
        internal static void DeleteFolder(string folder)
        {
            try
            {
                var dmAss = Assembly.Load(Properties.Resources.Delimon_Win32_IO, null);
                var dir = dmAss.GetType("Delimon.Win32.IO.Directory");
                if (dir != null)
                {
                    var instance = Activator.CreateInstance(dir, null);

                    ParameterModifier p = new ParameterModifier(2);
                    p[0] = true;
                    p[1] = true;
                    var mi = dir.GetMethod("Delete", new Type[] { typeof(string), typeof(bool) }, new ParameterModifier[] { p });
                    if (mi != null)
                    {
                        var invoked = mi.Invoke(instance, new object[] { folder, true });
                        if (invoked != null)
                        {
                            if (Convert.ToBoolean(invoked)) return ;
                        }
                    }
                }
            }
            catch
            {

            }
            
        }

        /// <summary>
        /// moves a folder to another
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        internal static void MoveFolder(string source, string destination)
        {
            try
            {
                var dmAss = Assembly.Load(Properties.Resources.Delimon_Win32_IO, null);
                var dir = dmAss.GetType("Delimon.Win32.IO.Directory");
                if (dir != null)
                {
                    var instance = Activator.CreateInstance(dir, null);
                    var mi = dir.GetMethod("Move", new Type[] { typeof(string), typeof(string) });
                    if (mi != null)
                    {
                        var invoked = mi.Invoke(instance, new object[] { source, destination });
                        if (invoked != null)
                        {
                            if (Convert.ToBoolean(invoked)) return ;
                        }
                    }
                }
            }
            catch
            {

            }
            
        }

        /// <summary>
        /// moves files
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        static void MoveFile(string source, string destination)
        {
            try
            {
                var dmAss = Assembly.Load(Properties.Resources.Delimon_Win32_IO, null);
                var file = dmAss.GetType("Delimon.Win32.IO.File");
                if(file!= null)
                {
                    var instance = Activator.CreateInstance(file, null);
                    var mi = file.GetMethod("Move", new Type[] { typeof(string), typeof(string) });
                    if (mi != null)
                    {
                        var invoked = mi.Invoke(instance, new object[] { source, destination });
                        if (invoked != null)
                        {
                            if (Convert.ToBoolean(invoked)) return;
                        }
                    }
                }
            }
            catch { }
        }
        /// <summary>
        /// deletes a file
        /// </summary>
        /// <param name="deletableFile"></param>
        static void DeleteFile(string deletableFile)
        {
            try
            {
                var dmAss = Assembly.Load(Properties.Resources.Delimon_Win32_IO, null);
                var file = dmAss.GetType("Delimon.Win32.IO.File");
                if (file != null)
                {
                    var instance = Activator.CreateInstance(file, null);
                    var mi = file.GetMethod("Delete", new Type[] { typeof(string)});
                    if (mi != null)
                    {
                        var invoked = mi.Invoke(instance, new object[] { deletableFile });
                        if (invoked != null)
                        {
                            if (Convert.ToBoolean(invoked)) return;
                        }
                    }
                }
            }
            catch { }
        }
    }
}
