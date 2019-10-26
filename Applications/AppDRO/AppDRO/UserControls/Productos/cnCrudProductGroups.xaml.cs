using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace AppDRO
{
    public partial class cnCrudProductGroups : Wpf256.cnCRUD
    {
        public List<EdlERP.dgEntityGroup> _oGrpCollection = new List<EdlERP.dgEntityGroup>();
        private ListCollectionView _collectionView;
        public cnCrudProductGroups()
        {
            EdlDRO.cmCrudProductGroup def = new EdlDRO.cmCrudProductGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudProductGroup();
            _oBrl = new BrlDRO.brCrudProductGroups();
            InitializeComponent();
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            dtgGroups.ItemsSource = obj.Groups;
            dtgEntities.ItemsSource = obj.Entities;
            dtgLaboratories.ItemsSource = obj.Laboratories;
            dtgDrugs.ItemsSource = obj.Drugs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            BrlDRO.brCrudProductGroups oBrl = new BrlDRO.brCrudProductGroups();
            try
            {
                oBrl.GetDetail(obj, Wpf256.bcApplication._UserLog);
                _collectionView = new ListCollectionView(obj.Groups);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
                dtgGroups.ItemsSource = _collectionView;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            if (obj.GroupID != 0)
            {
                BrlDRO.brCrudProductGroups oBrl = new BrlDRO.brCrudProductGroups();
                try
                {
                    oBrl.GetDetail(obj, Wpf256.bcApplication._UserLog);
                    _collectionView = new ListCollectionView(obj.Groups);
                    _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
                    dtgGroups.ItemsSource = _collectionView;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudProductGroups oBrl = new BrlDRO.brCrudProductGroups();
                try
                {
                    EdlDRO.cmCrudProductGroup objEnt = (EdlDRO.cmCrudProductGroup)_oEntContext;
                    objEnt.RemoveInvalidItems();
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Wpf256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Wpf256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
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
            EdlERP.cmCrudEntityGroup objEnt = (EdlERP.cmCrudEntityGroup)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    objEnt.Groups.Update(x => x.Include = null);
                    objEnt.Groups.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgGroups.Items[dtgGroups.SelectedIndex];
                        if (IndexCol == 0)
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("GRUPO " + obj.GroupName, "DESEA QUITAR LAS INCLUSIONES DE ESTE GRUPO") == MessageBoxResult.Yes)
                            {
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName).Update(x => x.Include = null);
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName).Update(x => x.Exclude = null);
                            }
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                            {
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName & x.EntityID == obj.EntityID).Update(x => x.Include = null);
                                objEnt.Groups.Where(x => x.GroupName == obj.GroupName & x.EntityID == obj.EntityID).Update(x => x.Exclude = null);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgEntities_DataGridRowDelete
        private void dtgEntities_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            obj.Entities.RemoveAt(dtgEntities.SelectedIndex);
        }
        #endregion

        #region dtgEntities_MouseDoubleClick
        private void dtgEntities_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlERP.cmCrudEntityGroup objEnt = (EdlERP.cmCrudEntityGroup)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objEnt.Entities.Update(x => x.Include = null);
                    objEnt.Entities.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgEntities.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Include = null);
                            objEnt.Entities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgEntities_DataGridCellValue
        private void dtgEntities_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.cmCrudEntityGroup objEnt = (EdlERP.cmCrudEntityGroup)_oEntContext;
            EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgEntities.Items[dtgEntities.SelectedIndex];
            if (String.IsNullOrEmpty(obj.GroupName))
            {
                obj.GroupName = "PRODUCTOS";
                obj.Include = true;
            }
        }
        #endregion

        #region dtgLaboratories_DataGridRowDelete
        private void dtgLaboratories_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            obj.Laboratories.RemoveAt(dtgLaboratories.SelectedIndex);
        }
        #endregion

        #region dtgLaboratories_MouseDoubleClick
        private void dtgLaboratories_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlDRO.cmCrudProductGroup objEnt = (EdlDRO.cmCrudProductGroup)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objEnt.Laboratories.Update(x => x.Include = null);
                    objEnt.Laboratories.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgLaboratories.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Laboratories.Where(x => x.EntityID == obj.EntityID).Update(x => x.Include = null);
                            objEnt.Laboratories.Where(x => x.EntityID == obj.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgLaboratories_DataGridCellValue
        private void dtgLaboratories_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudProductGroup objEnt = (EdlDRO.cmCrudProductGroup)_oEntContext;
            EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgLaboratories.Items[dtgLaboratories.SelectedIndex];
            if (String.IsNullOrEmpty(obj.GroupName))
            {
                obj.GroupName = "LABORATORIOS";
                obj.Include = true;
            }
        }
        #endregion

        #region dtgDrugs_DataGridRowDelete
        private void dtgDrugs_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudProductGroup obj = (EdlDRO.cmCrudProductGroup)_oEntContext;
            obj.Drugs.RemoveAt(dtgDrugs.SelectedIndex);
        }
        #endregion

        #region dtgDrugs_MouseDoubleClick
        private void dtgDrugs_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlDRO.cmCrudProductGroup objEnt = (EdlDRO.cmCrudProductGroup)_oEntContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objEnt.Drugs.Update(x => x.Include = null);
                    objEnt.Drugs.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgDrugs.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Drugs.Where(x => x.EntityID == obj.EntityID).Update(x => x.Include = null);
                            objEnt.Drugs.Where(x => x.EntityID == obj.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgDrugs_DataGridCellValue
        private void dtgDrugs_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudProductGroup objEnt = (EdlDRO.cmCrudProductGroup)_oEntContext;
            EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgDrugs.Items[dtgDrugs.SelectedIndex];
            if (String.IsNullOrEmpty(obj.GroupName))
            {
                obj.GroupName = "DROGAS";
                obj.Include = true;
            }
        }
        #endregion
    }
}
