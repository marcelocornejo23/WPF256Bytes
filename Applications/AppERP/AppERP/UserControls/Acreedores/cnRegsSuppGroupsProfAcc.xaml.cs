using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;

namespace AppERP
{
    public partial class cnRegsSuppGroupsProfAcc : Wpf256.cnRegs
    {
        public cnRegsSuppGroupsProfAcc()
        {
            _oEntContext = new EdlERP.rgEntityGroupProfAcc();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgEntityGroupProfAcc obj = (EdlERP.rgEntityGroupProfAcc)_oEntContext;
            dtgGroups.ItemsSource = obj.Groups;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            btnSearch.ToolTip = Environment.NewLine +
                "Doble Click Sobre los Titulos de la Grilla, Se Aplica a Todos los Items.";
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                UserGroupID.IsEnabled = true;
                SUserGroupID.IsEnabled = true;
                UserProfileID.IsEnabled = true;
                SUserProfileID.IsEnabled = true;
                btnSearch.IsEnabled = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.rgEntityGroupProfAcc obj = (EdlERP.rgEntityGroupProfAcc)_oEntContext;
            if (obj.UserGroupID == 0 || obj.UserProfileID == 0 || obj.SUserGroupID == 0 || obj.SUserProfileID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL GRUPO Y PERFIL");
            }
            else
            {
                try
                {
                    UserGroupID.IsEnabled = false;
                    SUserGroupID.IsEnabled = false;
                    UserProfileID.IsEnabled = false;
                    SUserProfileID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    BrlERP.Acreedores.brRegsSupplierGroupsProfAcc oBiz = new BrlERP.Acreedores.brRegsSupplierGroupsProfAcc();
                    oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    Init();
                }
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                EdlERP.rgEntityGroupProfAcc obj = (EdlERP.rgEntityGroupProfAcc)_oEntContext;
                pgbBegin(10);
                BrlERP.Acreedores.brRegsSupplierGroupsProfAcc oBiz = new BrlERP.Acreedores.brRegsSupplierGroupsProfAcc();
                oBiz.UpdData(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region dtgGroups_MouseDoubleClick
        private void dtgGroups_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlERP.rgEntityGroupProfAcc obj = (EdlERP.rgEntityGroupProfAcc)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA DESHABILITAR DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    obj.Groups.Update(x => x.UnLocked = null);
                    obj.Groups.Update(x => x.Locked = null);
                }
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.rgEntityGroupProfAcc obj = (EdlERP.rgEntityGroupProfAcc)_oEntContext;
        }
    }
}
