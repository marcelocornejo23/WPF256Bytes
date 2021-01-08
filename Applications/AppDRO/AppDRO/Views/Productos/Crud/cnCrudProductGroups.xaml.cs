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
        private EdlDRO.cmCrudProductGroup objDat;
        public List<EdlERP.dgEntityGroup> _oGrpCollection = new List<EdlERP.dgEntityGroup>();
        private ListCollectionView _collectionView;
        public cnCrudProductGroups()
        {
            EdlDRO.cmCrudProductGroup def = new EdlDRO.cmCrudProductGroup();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudProductGroup();
            _oBrl = new BrlDRO.brCrudProductGroups();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudProductGroup)_oEntContext;
            dtgGroups.ItemsSource = objDat.Groups;
            dtgEntities.ItemsSource = objDat.Entities;
            dtgLaboratories.ItemsSource = objDat.Laboratories;
            dtgDrugs.ItemsSource = objDat.Drugs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            BrlDRO.brCrudProductGroups oBrl = new BrlDRO.brCrudProductGroups();
            try
            {
                oBrl.GetDetail(objDat, Wpf256.bcApplication._UserLog);
                _collectionView = new ListCollectionView(objDat.Groups);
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
            if (objDat.GroupID != 0)
            {
                BrlDRO.brCrudProductGroups oBrl = new BrlDRO.brCrudProductGroups();
                try
                {
                    oBrl.GetDetail(objDat, Wpf256.bcApplication._UserLog);
                    _collectionView = new ListCollectionView(objDat.Groups);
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
                     objDat.RemoveInvalidItems();
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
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
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODOS LOS GRUPOS") == MessageBoxResult.Yes)
                {
                    objDat.Groups.Update(x => x.Include = null);
                    objDat.Groups.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgGroups.Items[dtgGroups.SelectedIndex];
                        if (IndexCol == 0)
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("GRUPO " + objDet.GroupName, "DESEA QUITAR LAS INCLUSIONES DE ESTE GRUPO") == MessageBoxResult.Yes)
                            {
                                objDat.Groups.Where(x => x.GroupName == objDet.GroupName).Update(x => x.Include = null);
                                objDat.Groups.Where(x => x.GroupName == objDet.GroupName).Update(x => x.Exclude = null);
                            }
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(objDet.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                            {
                                objDat.Groups.Where(x => x.GroupName == objDet.GroupName & x.EntityID == objDet.EntityID).Update(x => x.Include = null);
                                objDat.Groups.Where(x => x.GroupName == objDet.GroupName & x.EntityID == objDet.EntityID).Update(x => x.Exclude = null);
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
            objDat.Entities.RemoveAt(dtgEntities.SelectedIndex);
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
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objDat.Entities.Update(x => x.Include = null);
                    objDat.Entities.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgEntities.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(objDet.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objDat.Entities.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Include = null);
                            objDat.Entities.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgEntities_DataGridCellValue
        private void dtgEntities_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgEntities.Items[dtgEntities.SelectedIndex];
            if (String.IsNullOrEmpty(objDet.GroupName))
            {
                objDet.GroupName = "PRODUCTOS";
                objDet.Include = true;
            }
        }
        #endregion

        #region dtgLaboratories_DataGridRowDelete
        private void dtgLaboratories_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            objDat.Laboratories.RemoveAt(dtgLaboratories.SelectedIndex);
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
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objDat.Laboratories.Update(x => x.Include = null);
                    objDat.Laboratories.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgLaboratories.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(objDet.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objDat.Laboratories.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Include = null);
                            objDat.Laboratories.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgLaboratories_DataGridCellValue
        private void dtgLaboratories_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgLaboratories.Items[dtgLaboratories.SelectedIndex];
            if (String.IsNullOrEmpty(objDet.GroupName))
            {
                objDet.GroupName = "LABORATORIOS";
                objDet.Include = true;
            }
        }
        #endregion

        #region dtgDrugs_DataGridRowDelete
        private void dtgDrugs_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            objDat.Drugs.RemoveAt(dtgDrugs.SelectedIndex);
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
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objDat.Drugs.Update(x => x.Include = null);
                    objDat.Drugs.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgDrugs.Items[dtgEntities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(objDet.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objDat.Drugs.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Include = null);
                            objDat.Drugs.Where(x => x.EntityID == objDet.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgDrugs_DataGridCellValue
        private void dtgDrugs_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.dgEntityGroup objDet = (EdlERP.dgEntityGroup)dtgDrugs.Items[dtgDrugs.SelectedIndex];
            if (String.IsNullOrEmpty(objDet.GroupName))
            {
                objDet.GroupName = "DROGAS";
                objDet.Include = true;
            }
        }
        #endregion
    }
}
