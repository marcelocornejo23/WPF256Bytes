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
    public partial class cnValCheckPSum : Wpf256.ucDocExp
    {
        public cnValCheckPSum()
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
                    EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
                    dtgDetail.ItemsSource = obj.ChecPSumm;
                }
                catch { }
            }
        }
        #endregion

        #region Set
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }
        #endregion

        #region dtgDetail
        private void DtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocBankStatements objDoc = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
            EdlERP.Finanzas.dgChecPSumm obj = (EdlERP.Finanzas.dgChecPSumm)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDoc.SetChecP(obj);
        }

        private void DtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            EdlERP.Finanzas.cmDocBankStatements objDoc = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
            EdlERP.Finanzas.dgChecPSumm obj = (EdlERP.Finanzas.dgChecPSumm)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (dep is DataGridCell)
            {
                DataGridCell cell = dep as DataGridCell;
                int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                switch (IndexCol)
                {
                    case 3:
                        obj.Acre = !obj.Acre;
                        break;
                    case 4:
                        obj.Rech = !obj.Rech;
                        break;
                }
                objDoc.SetChecP(obj);
            }
        }
        #endregion
    }
}
