using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256.CustomControls;

namespace Wpf256
{
    public partial class ucMenuFly : UserControl
    {
        public ucMenuFly()
        {
            InitializeComponent();
            MenuFly.Height = bcApplication.PanelFlyHeight - 124;
            grdWin.Height =  bcApplication.PanelFlyHeight - 67;
            ucMWin.Width = bcApplication.MenuFlyWidthL;
            ucUserSetting.Height = bcApplication.PanelFlyHeight - 27;
            ucUserSetting.Width = bcApplication.MenuFlyWidthL - 10;
            grdFly.Width= bcApplication.MenuFlyWidthR;
            MenuFly.MenuWidth = bcApplication.MenuFlyWidthR;
            Loaded += OnLoaded;
            IsVisibleChanged += OnIsVisibleChanged;
        }

        #region IsVisibleChanged
        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            MenuFly.Height = bcApplication.PanelFlyHeight - 124;
            grdWin.Height = bcApplication.PanelFlyHeight - 67;
            ucUserSetting.Height = bcApplication.PanelFlyHeight - 27;
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var txt = (TextBlock)this.FindName("UserLog");
            if (txt != null)
                txt.Text = bcApplication._UserLog.ToUpper();

            var fly = (Wpf256.ucFlyout)this.FindName("ucUserSetting");
            if (fly != null)
            {
                Grid grd = fly.Template.FindName("grdPanel", fly) as Grid;
                if (grd != null)
                {
                    grd.Children.Add(new ucPanelSet());
                }
            }
            BrushConverter bc = new BrushConverter();
            if (bcApplication.MenuTouchStyle)
            {
                grdUser.Background = (Brush)bc.ConvertFrom("#ABABAB");
                grdArea.Background = (Brush)bc.ConvertFrom("#ABABAB");
            }
            else
            {
                grdUser.Background= (Brush)bc.ConvertFrom("#000000");
                grdArea.Background = (Brush)bc.ConvertFrom("#000000");
            }
        }
        #endregion

        #region btnUserBack
        private void btnUserBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (TouchMenu ctrl in ControlsHelper.FindVisualChildren<TouchMenu>(MenuFly))
                {
                    ctrl.Build(ctrl._SubMenu != "" ? ctrl._PadName : "", "");
                }
            }
            catch { }
        }
        #endregion
    }

    public class ccBtnUserBack : Button
    {

    }
    public class ccBtnSetting : Button
    {
        public ccBtnSetting()
        {
            Loaded += OnLoaded;  
            Click += OnClick;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            OnClick();
        }

        #region Events
        private void OnClick(object sender, RoutedEventArgs e)
        {
            UserControl ucParent = ControlsHelper.FindParentUserControl(this);
            if (ucParent != null)
            {
                var uc = (ucFlyout)ucParent.FindName("ucUserSetting");
                if (uc != null)
                {
                    string result = uc.ShowHide("R");
                    var ucWin = (UserControl)ucParent.FindName("ucMWin");
                    if (ucWin != null)
                    {
                        if (result == "r")
                            ucWin.Width = 0;
                        else
                            ucWin.Width = 170;
                    }
                }
            }
        }
        #endregion
    }
}
