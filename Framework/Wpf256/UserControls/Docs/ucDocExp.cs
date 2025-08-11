using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf256
{
    public class ucDocExp : UserControl
    {
        public Forms.Action FormAction = Forms.Action.Init;
        public virtual void Set(bool Expand, string Param1, string Param2)
        {
            foreach (Grid grd in ControlsHelper.FindLogicalChildren<Grid>(this))
            {
                if (Expand)
                {
                    grd.Background = System.Windows.Media.Brushes.WhiteSmoke;
                }
                else
                {
                    grd.Background = System.Windows.Media.Brushes.Transparent;
                }
                break;
            }
        }
    }
}
