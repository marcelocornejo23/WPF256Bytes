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

namespace Wpf256
{
    public partial class ucPanelSet : UserControl
    {
        public ucPanelSet()
        {
            InitializeComponent();
            grdMain.Height = bcApplication.MenuFlyHeight;
            grdMain.Width = bcApplication.MenuFlyWidthL - 10;
            cboThemes.valWidth = bcApplication.MenuFlyWidthL - 30;
        }
    }

    #region btnShortCut
    public class ccBtnShortCut : CustomControls.bcBtnMenu
    {
        public ccBtnShortCut()
        {
            _MenuID = 6;
            _Assembly = "Wpf256";
            _ParentControl = "ucRegs";
            _UserControl = "cnRegsMenuUsers";
            _PadMenu = "Utilidades";
        }
    }
    #endregion

    #region btnKeyBinding
    public class ccBtnKeyBinding : CustomControls.bcBtnMenu
    {
        public ccBtnKeyBinding()
        {
            _MenuID = 6;
            _Assembly = "Wpf256";
            _ParentControl = "ucRegs";
            _UserControl = "cnRegsKeyBindings";
            _PadMenu = "Utilidades";
        }
    }
    #endregion

    #region btnSaveProfile
    public class ccBtnSaveProfile : CustomControls.bcBtnPath
    {
        public ccBtnSaveProfile()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        Con.MdiLayout = Wpf256.MdiLayout.Cascade;
                    }
                }
            }
        }
        #endregion
    }
    #endregion
}
