using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Media;
using C1.WPF;

namespace C1.Tools.ComponentOneControlPanel.UserControls
{
    public class C1LiveVersionsPopup : Popup
    {
        public C1LiveVersionsPopup()
        {
            this.Opened += (s, e) =>
            {
                var dropDown = this.TemplatedParent as C1DropDown;
                PlacementTarget = dropDown;
                PlacementRectangle = new Rect(dropDown.ActualWidth, -1 * dropDown.ActualHeight, 0, 0);
                Placement = PlacementMode.Right;
            };
        }
    }
}
