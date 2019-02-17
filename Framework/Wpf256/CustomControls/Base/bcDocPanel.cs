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
    public class bcDockPanel : DockPanel
    {
        public bcDockPanel()
        {
            SizeChanged += OnSizeChanged;
        }

        #region OnSizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    ControlsHelper.ResizeContainer(this, chw.SChange);
                }
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCDOCKPANEL", oEx);
            }
        }
        #endregion
    }
}
