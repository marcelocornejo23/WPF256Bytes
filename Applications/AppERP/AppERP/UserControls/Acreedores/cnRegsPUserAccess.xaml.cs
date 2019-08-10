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
    public partial class cnRegsPUserAccess : Wpf256.cnRegs
    {
        private ListCollectionView _collectionView;
        public cnRegsPUserAccess()
        {
            _oEntContext = new EdlERP.rgUserAccess();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
            dtgGroups.ItemsSource = obj.Groups;
            dtgParent.ItemsSource = obj.Entities;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ToolTip = Environment.NewLine +
                "Doble Click Sobre los Titulos de la Grilla, Se Aplica a Todos los Items." + Environment.NewLine +
                "Doble Click Sobre la Columna Tipo, Se Aplica a Todo el Grupo" + Environment.NewLine +
                "Doble Click Sobre la Columna Codigo, Se Aplica al Renglon." + Environment.NewLine;
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                dtgParent.IsReadOnly = true;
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
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
            if (obj.UserID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN USUARIO");
            }
            else
            {
                try
                {
                    BrlERP.Acreedores.brRegsUserAccess oBiz = new BrlERP.Acreedores.brRegsUserAccess();
                    oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                    dtgParent.IsReadOnly = false;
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
                EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
                pgbBegin(10);
                if (!obj.Detail[obj.Detail.Count - 1].IsValid)
                    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                pgbUpdate(5);
                BrlERP.Acreedores.brRegsUserAccess oBiz = new BrlERP.Acreedores.brRegsUserAccess();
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
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS RESTRICCIONES DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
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
                        EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
                        EdlERP.dgUserAcces obj = (EdlERP.dgUserAcces)dtgGroups.Items[dtgGroups.SelectedIndex];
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

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
            obj.Entities.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS RESTRICCIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
                    objEnt.Entities.Update(x => x.UnLocked = null);
                    objEnt.Entities.Update(x => x.Locked = null);
                }
            }
            else
            {
                if (dep is DataGridCell)
                {

                    DataGridCell cell = dep as DataGridCell;
                    int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                    if (IndexCol == 1)
                    {
                        EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
                        EdlERP.dgUserAcces obj = (EdlERP.dgUserAcces)dtgParent.Items[dtgParent.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS RESTRICCIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.UnLocked = null);
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Locked = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
            EdlERP.dgUserAcces obj = (EdlERP.dgUserAcces)dtgParent.Items[dtgParent.SelectedIndex];
            if (String.IsNullOrEmpty(obj.UserName))
            {
                obj.UserName = objEnt.Groups[0].UserName;
                obj.GroupName = "PROVEEDORES";
                obj.UnLocked = false;
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
        }
    }
}
