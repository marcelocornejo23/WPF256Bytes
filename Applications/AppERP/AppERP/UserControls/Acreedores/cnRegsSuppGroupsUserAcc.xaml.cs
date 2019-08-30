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
    public partial class cnRegsSuppGroupsUserAcc : Wpf256.cnRegs
    {
        public cnRegsSuppGroupsUserAcc()
        {
            _oEntContext = new EdlERP.rgEntityGroupUserAcc();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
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
                UserID.IsEnabled = true;
                SUserID.IsEnabled = true;
                IsCustom.IsEnabled = false;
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
            EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
            if (obj.UserID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN USUARIO");
            }
            else
            {
                try
                {
                    UserID.IsEnabled = false;
                    SUserID.IsEnabled = false;
                    IsCustom.IsEnabled = true;
                    btnSearch.IsEnabled = false;
                    BrlERP.Acreedores.brRegsSupplierGroupsUserAcc oBiz = new BrlERP.Acreedores.brRegsSupplierGroupsUserAcc();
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
                EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
                pgbBegin(10);
                BrlERP.Acreedores.brRegsSupplierGroupsUserAcc oBiz = new BrlERP.Acreedores.brRegsSupplierGroupsUserAcc();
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
            EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA DESHABILITAR DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    obj.Groups.Update(x => x.UnLocked = null);
                    obj.Groups.Update(x => x.Locked = null);
                }
            }
            obj.CheckIsCustom();
        }
        #endregion

        #region SetDefaultRestrictions
        private void IsCustom_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
            if (!obj.IsCustom)
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA APLICAR LOS PERMISOS POR DEFECTO") == MessageBoxResult.Yes)
                {
                    string UserName = obj.Groups[0].UserName;
                    obj.Groups.Clear();
                    obj.Groups.AddRange(obj.Profile);
                    obj.Groups.Update(x => x.UserName = UserName);
                    dtgGroups.ItemsSource = "";
                    dtgGroups.ItemsSource = obj.Groups;
                }
            }
        }
        #endregion

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            CheckIsCustom();
        }
        private void CheckIsCustom()
        {
            int i = dtgGroups.SelectedIndex;
            if (i > -1)
            {
                EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
                EdlERP.dgEntityGroupUserAcc item = (EdlERP.dgEntityGroupUserAcc)obj.Profile.Where(x => x.GroupName == obj.Groups[i].GroupName & x.GroupID == obj.Groups[i].GroupID).First();
                if (obj.Groups[i].UnLocked != item.UnLocked ||
                    obj.Groups[i].Locked != item.Locked)
                    obj.Groups[i].IsCustom = true;
                else
                    obj.Groups[i].IsCustom = false;
                obj.CheckIsCustom();
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.rgEntityGroupUserAcc obj = (EdlERP.rgEntityGroupUserAcc)_oEntContext;
        }
    }
}
