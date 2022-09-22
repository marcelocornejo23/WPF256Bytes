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
        private EdlDRO.cmDocStockControl objDoc;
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
                    objDoc = (EdlDRO.cmDocStockControl)this.DataContext;
                    dtgProducts.ItemsSource = objDoc.StockCont;
                }
                catch { }
            }
        }

        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgProducts.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }


        #region dtgProducts_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgStockControlProd objDet = (EdlDRO.dgStockControlProd)dtgProducts.Items[dtgProducts.SelectedIndex];
            objDet.StockID = objDoc.StockID;
            objDet.Quantity = objDet.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgStockControlProd objDet = (EdlDRO.dgStockControlProd)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (objDet.BatchID == 0)
            {
                objDet.WarehID = 0;
                objDet.WarehName = "";
                objDet.Quantity = 0;
            }
        }
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgStockControlProd objDet = (EdlDRO.dgStockControlProd)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (objDet.WarehID == 0)
            {
                objDet.Quantity = 0;
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValid
        private void dtgProducts_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (dtgProducts.CurrentColumn != null & objDoc.StockCont.Count > dtgProducts.SelectedIndex)
                objDoc.StockCont[dtgProducts.SelectedIndex].Validate = dtgProducts.CurrentColumn.DisplayIndex == 0 || dtgProducts.CurrentColumn.DisplayIndex == 5 ? true : false;
        }
        #endregion

        #region dtgProducts_DataGridColumnEdit
        private void dtgProducts_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgStockControlProd obj;
            Edl256.edComboBox cbo = dtgProducts.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.dgStockControlProd() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.dgStockControlProd)dtgProducts.Items[dtgProducts.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.dgStockControlProd obj)
        {
            int ColLot = 2;
            int ColDep = 7;
            int ColCan = 8;
            dtgProducts.Columns[ColLot].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProducts.Columns[ColDep].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProducts.Columns[ColCan].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgProducts, dtgProducts.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, ColLot);
            if (cell != null)
            {
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, ColDep);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, ColCan);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            }
        }
        #endregion
    }
}
