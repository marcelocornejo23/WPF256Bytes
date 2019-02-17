using System;
using System.Collections.Generic;
using System.Data;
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
    public class cnPopup: UserControl
    {
        public cnPopup()
        {
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ucPopup ucp = ControlsHelper.FindParentucPopup(this);
            if (ucp!=null)
            {
                Button btn = (Button)ucp.FindName("btn");
                if (btn != null)
                {
                    Grid grdCollapsed = (Grid)FindName("grdCollapsed");
                    if (grdCollapsed != null)
                    {
                        grdCollapsed.Visibility = btn.Content.ToString() == "═╬═" ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
                if (ucp.Tag != null)
                {
                    double Schange = Convert.ToDouble(ucp.Tag.ToString());
                    Grid grd = (Grid)ucp.FindName("grdPopupExpander");
                    if (grd != null)
                    {
                        ControlsHelper.ResizeContainer(grd, Schange);
                    }
                }
            }
        }
        #endregion
    }
}
