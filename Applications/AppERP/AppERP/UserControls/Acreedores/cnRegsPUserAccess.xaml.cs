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
        public List<EdlERP.dgUserAcces> _oGrpCollection = new List<EdlERP.dgUserAcces>();
        public List<EdlERP.dgUserAcces> _oEntCollection = new List<EdlERP.dgUserAcces>();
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
            btnSearch.ToolTip = Environment.NewLine +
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
                SUserID.IsEnabled = true;
                IsCustom.IsEnabled = false;
                btnSearch.IsEnabled = true;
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
            if (obj.UserID == 0 || obj.SUserID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN USUARIO");
            }
            else
            {
                try
                {
                    BrlERP.Acreedores.brRegsUserAccess oBiz = new BrlERP.Acreedores.brRegsUserAccess();
                    oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                    _oGrpCollection.Clear();
                    _oGrpCollection.AddRange(obj.Groups);
                    _oEntCollection.Clear();
                    _oEntCollection.AddRange(obj.Entities);
                    obj.CheckIsCustom();
                    UserID.IsEnabled = false;
                    SUserID.IsEnabled = false;
                    IsCustom.IsEnabled = true;
                    btnSearch.IsEnabled = false;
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
            EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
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
            objEnt.CheckIsCustom();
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
            EdlERP.rgUserAccess objEnt = (EdlERP.rgUserAccess)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS RESTRICCIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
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
                        EdlERP.dgUserAcces obj = (EdlERP.dgUserAcces)dtgParent.Items[dtgParent.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS RESTRICCIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.UnLocked = null);
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Locked = null);
                        }
                    }
                }
            }
            objEnt.CheckIsCustom();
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

        #region SetDefaultRestrictions
        private void IsCustom_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
            if (!obj.IsCustom)
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA APLICAR LAS RESTRICCIONES POR DEFECTO") == MessageBoxResult.Yes)
                {
                    string UserName = obj.Groups[0].UserName;
                    obj.Groups.Clear();
                    obj.Groups.AddRange(obj.Profile.Where(x => x.GroupName.Trim() != "PROVEEDORES"));
                    obj.Groups.Update(x => x.UserName = UserName);
                    dtgGroups.ItemsSource = "";
                    _collectionView = new ListCollectionView(obj.Groups);
                    _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
                    dtgGroups.ItemsSource = _collectionView;
                    dtgParent.ItemsSource = "";
                    obj.Entities.Clear();
                    obj.Entities.AddRange(obj.Profile.Where(x => x.GroupName.Trim() == "PROVEEDORES").OrderBy(x => x.EntityName));
                    obj.Entities.Update(x => x.UserName = UserName);
                    dtgParent.ItemsSource = obj.Entities;
                    obj.CheckIsCustom();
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
                EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
                EdlERP.dgUserAcces item = (EdlERP.dgUserAcces)obj.Profile.Where(x => x.GroupName == _oGrpCollection[i].GroupName & x.EntityID == _oGrpCollection[i].EntityID).First();
                if (_oGrpCollection[i].UnLocked != item.UnLocked ||
                    _oGrpCollection[i].Locked != item.Locked)
                    _oGrpCollection[i].IsCustom = true;
                else
                    _oGrpCollection[i].IsCustom = false;
                obj.CheckIsCustom();
            }
        }
        #endregion

        #region CheckEnCustom
        private void CheckEnt_Events(object sender, RoutedEventArgs e)
        {
            CheckEnCustom();
        }
        private void CheckEnCustom()
        {
            int i = dtgParent.SelectedIndex;
            if (i > -1)
            {
                EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
                bool iscustom = true;
                foreach (EdlERP.dgUserAcces item in obj.Profile.Where(x => x.GroupName == "PROVEEDORES" & x.EntityID == _oEntCollection[i].EntityID))
                {
                    if (_oEntCollection[i].UnLocked != item.UnLocked ||
                        _oEntCollection[i].Locked != item.Locked)
                        iscustom = true;
                    else
                        iscustom = false;
                }
                _oEntCollection[i].IsCustom = iscustom;
                obj.CheckIsCustom();
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.rgUserAccess obj = (EdlERP.rgUserAccess)_oEntContext;
        }
    }
}
