using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C1.WPF.Theming;
using C1.WPF.Theming.Office2016;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    public class ThemeApplicator
    {
        private static C1Theme _officeTheme = null;
        public static C1Theme OfficeTheme
        {
            get
            {
                if (_officeTheme == null)
                    _officeTheme = new C1ThemeOffice2016White();
                return _officeTheme;
            }
        }
    }
}
