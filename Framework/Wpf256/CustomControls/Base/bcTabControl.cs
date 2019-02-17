using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public class bcTabItem : TabItem
    {
        public bcTabItem()
        {
            GotFocus += OnGotFocus;
        }

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            foreach (CustomControls.ccLblTextBlock lbl in ControlsHelper.FindVisualChildren<CustomControls.ccLblTextBlock>(this))
            {
                lbl.lblForeground = Brushes.White;
            }
            cnChildToolBar cnCrud = ControlsHelper.FindParentcnChildToolBar(this);
            if (cnCrud != null)
            {
                cnCrud.TabName = this.Name;
                cnCrud.TabFocus();
                bcChildWindow ucCrud = ControlsHelper.FindParentChildWindow(cnCrud);
                if (ucCrud != null)
                {
                    UserControl MdiContainer = ControlsHelper.FindParentUserControl(ucCrud);
                    if (MdiContainer != null)
                    {
                        foreach (ccSliderForm Sli in ControlsHelper.FindVisualChildren<ccSliderForm>(MdiContainer))
                        {
                            if (Sli.FormID == cnCrud.FormID)
                            {
                                string GrdReSize = "grdChildForm"+this.Name.Replace("Tab","");
                                Sli.ValueChanged(GrdReSize);
                                break;
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}
