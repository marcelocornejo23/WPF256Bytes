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
    public partial class cnRegsFGroupAccess : Wpf256.cnRegs
    {
        public List<EdlERP.dgGroupAcces> _oGrpCollection = new List<EdlERP.dgGroupAcces>();
        private ListCollectionView _collectionView;
        public cnRegsFGroupAccess()
        {
            _oEntContext = new EdlERP.rgGroupAccess();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgGroupAccess obj = (EdlERP.rgGroupAccess)_oEntContext;
            dtgGroups.ItemsSource = obj.Groups;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            btnSearch.ToolTip = Environment.NewLine +
                "Doble Click Sobre los Titulos de la Grilla, Se Aplica a Todos los Items." + Environment.NewLine +
                "Doble Click Sobre la Columna Tipo, Se Aplica a Todo el Grupo" + Environment.NewLine +
                "Doble Click Sobre la Columna Codigo, Se Aplica al Renglon." + Environment.NewLine;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                UserGroupID.IsEnabled = true;
                UserProfileID.IsEnabled = true;
                SUserGroupID.IsEnabled = true;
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
            EdlERP.rgGroupAccess obj = (EdlERP.rgGroupAccess)_oEntContext;
            if (obj.UserGroupID == 0 || obj.UserProfileID == 0 || obj.SUserGroupID == 0 || obj.SUserProfileID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL GRUPO Y PERFIL");
            }
            else
            {
                try
                {
                    UserGroupID.IsEnabled = false;
                    UserProfileID.IsEnabled = false;
                    SUserGroupID.IsEnabled = false;
                    SUserProfileID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    BrlERP.Finanzas.brRegsGroupAccess oBiz = new BrlERP.Finanzas.brRegsGroupAccess();
                    oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                    _oGrpCollection.Clear();
                    _oGrpCollection.AddRange(obj.Groups);
                    _collectionView = new ListCollectionView(obj.Groups);
                    _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
                    dtgGroups.ItemsSource = _collectionView;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    dtgGroups.GetCell(0, 1).Focus();
                    dtgGroups.BeginEdit();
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
                EdlERP.rgGroupAccess obj = (EdlERP.rgGroupAccess)_oEntContext;
                pgbBegin(10);
                BrlERP.Finanzas.brRegsGroupAccess oBiz = new BrlERP.Finanzas.brRegsGroupAccess();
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
            EdlERP.rgGroupAccess objEnt = (EdlERP.rgGroupAccess)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS RESTRICCIONES DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    objEnt.Groups.Update(x => x.UnLocked = null);
                    objEnt.Groups.Update(x => x.Locked = null);
                }
            }
            else
            {
                if (dep is DataGridCell)
                {
                    DataGridCell cell = dep as DataGridCell;
                    int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                    if (IndexCol == 0 || IndexCol == 1)
                    {
                        EdlERP.dgGroupAcces obj = (EdlERP.dgGroupAcces)dtgGroups.Items[dtgGroups.SelectedIndex];
                        if (IndexCol == 0)
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("GRUPO " + obj.GroupName, "DESEA QUITAR LAS RESTRICCIONES DE ESTE GRUPO") == MessageBoxResult.Yes)
                            {
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName).Update(x => x.UnLocked = null);
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName).Update(x => x.Locked = null);
                            }
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS RESTRICCIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                            {
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName & x.EntityID == obj.EntityID).Update(x => x.UnLocked = null);
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName & x.EntityID == obj.EntityID).Update(x => x.Locked = null);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.rgGroupAccess obj = (EdlERP.rgGroupAccess)_oEntContext;
        }
    }
}
