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

namespace AppDRO
{
    public partial class cnStockControlSeriesCont : Wpf256.ucDocExp
    {
        public cnStockControlSeriesCont()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
                    dtgProducts.ItemsSource = obj.ExpenSumm;
                }
                catch { }
            }
        }

        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgProducts.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            //if (obj.Quantity != 0)
            //{
            //    if (obj.PackID == 0 & obj.SerialID == 0)
            //    {
            //        obj.QtyFocus = true;
            //        obj.QtyDes = CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
            //        obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
            //        obj.IsLocked = obj.IsValid;
            //    }
            //}
        }

        private int CheckQty(int ProductID, string ExpDate, int Quantity)
        {
            int RetVal = 0;
            //for (int j = 0; j < objReg.dgProdOrders.Count; j++)
            //{
            //    if (objReg.dgProdOrders[j].ProductID == ProductID &
            //        Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) ==
            //        Edl256.Helper.ConvertToInt32(ExpDate) &
            //        objReg.dgProdOrders[j].QtyOrd > objReg.dgProdOrders[j].QtyDes)
            //    {
            //        int QtyDes = objReg.dgProdOrders[j].QtyFal >= Quantity ? Quantity : objReg.dgProdOrders[j].QtyFal;
            //        objReg.dgProdOrders[j].QtyDes = objReg.dgProdOrders[j].QtyDes + QtyDes;
            //        Quantity = Quantity - QtyDes;
            //        RetVal = RetVal + QtyDes;
            //        if (Quantity == 0)
            //            break;
            //    }
            //}
            return RetVal;
        }
        #endregion

        #region dtgProducts_DataGridCellValid
        private void dtgProducts_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            //if (dtgProducts.CurrentColumn != null & objReg.Products.Count > dtgProducts.SelectedIndex)
            //    objReg.Products[dtgProducts.SelectedIndex].Validate = dtgProducts.CurrentColumn.DisplayIndex == 0 || dtgProducts.CurrentColumn.DisplayIndex == 5 ? true : false;
        }
        #endregion

        #region dtgProducts_DataGridColumnEdit
        private void dtgProducts_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            //EdlDRO.Ventas.dgWorkOrderProduct obj;
            //Edl256.edComboBox cbo = dtgProducts.cboEntity;
            //if (cbo != null)
            //    obj = new EdlDRO.Ventas.dgWorkOrderProduct() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            //else
            //    obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            //SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.Ventas.dgWorkOrderProduct obj)
        {
            //dtgProducts.Columns[2].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            //dtgProducts.Columns[4].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            //dtgProducts.Columns[5].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            //DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgProducts, dtgProducts.SelectedIndex);
            //DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 2);
            //if (cell != null)
            //{
            //    cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            //    cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 4);
            //    cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            //    cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 5);
            //    cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            //}
        }
        #endregion
    }
}
