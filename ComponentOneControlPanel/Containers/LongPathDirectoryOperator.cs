using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Containers
{
    /// <summary>
    /// operator to handle long paths
    /// which cannot be handled by standard C#
    /// </summary>
    public class LongPathDirectoryOperator
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;

            [MarshalAs(UnmanagedType.U4)]
            public int wFunc;
            public string pFrom;
            public string pTo;
            public short fFlags;

            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        private const int FO_DELETE = 3;
        private const int FOF_SILENT = 0x0004;
        private const int FOF_NOCONFIRMATION = 0x0010;
        private const int FOF_NOERRORUI = 0x0400;
        private const int FOF_NORECURSION = 0x1000;
        private const int FO_MOVE = 0x0001;

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern int SHFileOperation(ref SHFILEOPSTRUCT FileOp);

        public static bool MoveDirectory(string sourceDir, string destDir)
        {
            var fileOp = new SHFILEOPSTRUCT
            {
                wFunc = FO_MOVE,
                pFrom = sourceDir + '\0' + '\0', // Double null-terminator required
                pTo = destDir + '\0' + '\0', // Double null-terminator required
                fFlags = FOF_SILENT | FOF_NOCONFIRMATION,
            };

            int result = SHFileOperation(ref fileOp);
            return result == 0;
        }

        public static bool DeleteDirectory(string path)
        {
            if (!System.IO.Directory.Exists(path))
            {
                return false;
            }

            var fileOp = new SHFILEOPSTRUCT
            {
                wFunc = FO_DELETE,
                pFrom = path + '\0' + '\0',
                fFlags = FOF_SILENT | FOF_NOCONFIRMATION | FOF_NOERRORUI,
            };

            int result = SHFileOperation(ref fileOp);
            return result == 0;
        }
    }
}
