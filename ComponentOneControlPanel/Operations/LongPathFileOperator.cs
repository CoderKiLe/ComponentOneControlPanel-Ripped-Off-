using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    public class LongPathFileOperator
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        private const uint FO_DELETE = 0x0003;
        private const uint FO_MOVE = 0x0001;
        private const ushort FOF_SILENT = 0x0004;
        private const ushort FOF_NOCONFIRMATION = 0x0010;

        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int SHFileOperation(ref SHFILEOPSTRUCT lpFileOp);

        public static bool DeleteFile(string filePath)
        {
            var fileOp = new SHFILEOPSTRUCT
            {
                wFunc = FO_DELETE,
                pFrom = filePath + '\0' + '\0',
                fFlags = FOF_SILENT | FOF_NOCONFIRMATION,
            };

            int result = SHFileOperation(ref fileOp);
            return result == 0;
        }

        public static bool MoveFile(string sourceFile, string destinationFilePath)
        {
            var fileOp = new SHFILEOPSTRUCT
            {
                wFunc = FO_MOVE,
                pFrom = sourceFile + '\0' + '\0',
                pTo = destinationFilePath + '\0' + '\0',
                fFlags = FOF_SILENT | FOF_NOCONFIRMATION,
            };

            int result = SHFileOperation(ref fileOp);
            return result == 0;
        }
    }
}
