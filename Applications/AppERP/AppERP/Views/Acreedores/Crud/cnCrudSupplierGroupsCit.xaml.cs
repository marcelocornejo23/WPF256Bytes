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

namespace AppERP
{
    public partial class cnCrudSupplierGroupsCit : Wpf256.ucDocExp
    {
        public cnCrudSupplierGroupsCit()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlERP.cmCrudSupplierGroup obj = (EdlERP.cmCrudSupplierGroup)this.DataContext;
                    dtgCities.ItemsSource = obj.Cities;
                    dtgCities.FormAction = FormAction;
                }
                catch { }
            }
        }
        #endregion

        #region Set
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgCities.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }
        #endregion

        #region dtgCities_DataGridRowDelete
        private void dtgCities_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.cmCrudSupplierGroup obj = (EdlERP.cmCrudSupplierGroup)this.DataContext;
            obj.Cities.RemoveAt(dtgCities.SelectedIndex);
        }
        #endregion

        #region dtgCities_MouseDoubleClick
        private void dtgCities_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlERP.cmCrudSupplierGroup objEnt = (EdlERP.cmCrudSupplierGroup)this.DataContext;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION GENERAL", "DESEA QUITAR LAS INCLUSIONES DE TODA ESTA GRILLA") == MessageBoxResult.Yes)
                {
                    objEnt.Cities.Update(x => x.Include = null);
                    objEnt.Cities.Update(x => x.Exclude = null);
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
                        EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgCities.Items[dtgCities.SelectedIndex];
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.EntityName, "DESEA QUITAR LAS INCLUSIONES DE ESTE RENGLON") == MessageBoxResult.Yes)
                        {
                            objEnt.Cities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Include = null);
                            objEnt.Cities.Where(x => x.EntityID == obj.EntityID).Update(x => x.Exclude = null);
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgCities_DataGridCellValue
        private void dtgCities_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.cmCrudSupplierGroup objEnt = (EdlERP.cmCrudSupplierGroup)this.DataContext;
            EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dtgCities.Items[dtgCities.SelectedIndex];
            if (String.IsNullOrEmpty(obj.GroupName))
            {
                obj.GroupName = "LOCALIDADES";
                obj.Include = true;
            }
        }
        #endregion
    }
}
