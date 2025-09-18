using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public class cnDetTemplate : UserControl
    {
        #region SetCtrEnabled
        public void SetCtrEnabled(bool ctrlsEnabled)
        {
            ucPopup ucp = ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                cnINPC cnp=(cnINPC)ucp.ucParent;
                if (cnp != null)
                {
                    try
                    {
                        foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                        {
                            ControlsHelper.SetCtrEnabled(cnp.FormAction, ctrlsEnabled, ctrl, 0);
                        }
                    }
                    catch { }
                }
            }
        }
        #endregion
    }
}
