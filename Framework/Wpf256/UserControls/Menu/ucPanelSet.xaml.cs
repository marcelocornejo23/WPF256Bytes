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
            DataContext = bcApplication._oUserLog;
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
            try
            {
                if (CustomControls.TaskDialog.ShowNoYes("DESEA ACTUALIZAR SU PERFIL") == MessageBoxResult.Yes)
                {
                    Brl256.brUsers oBiz = new Brl256.brUsers();
                    Edl256.cmUser obj = (Edl256.cmUser)DataContext;
                    oBiz.UpdData(obj, bcApplication._UserLog);
                }
            }
            catch (Exception ex)
            {
                CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion
    }
    #endregion
}
