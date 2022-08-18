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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsInventories : Wpf256.cnDocs
    {
        private EdlDRO.cmDocInventories objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsInventories()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocInventories ndf = new EdlDRO.cmDocInventories();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.MinExpDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.cmDocInventories def = new EdlDRO.cmDocInventories();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocInventories();
            _oBrl = new BrlDRO.brDocsInventories();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocInventories)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Detail;
            dtgDViewS.ItemsSource = objDoc.Series;
        }


        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IN");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                objDoc.MinExpDate = objDoc.CreDate;
                BrlDRO.brDocsInventories oBrl = new BrlDRO.brDocsInventories();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        //public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        oSerial.Clear();
        //        BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
        //        sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
        //    }
        //    catch { }
        //}
        public override void ItemDetailView(string View)
        {
            if (View == "S")
            {
                if (objDoc.DocID != 0 & objDoc.Series.Count == 0)
                {
                    oSerial.Clear();
                    BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                    sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgInventoriesDetail objDet = (EdlDRO.dgInventoriesDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            dtgDetail.Columns[4].IsReadOnly = objDet.BatchID == 0 ? false : true;
            dtgDetail.Columns[5].IsReadOnly = objDet.BatchID == 0 ? false : true;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            if (cell != null)
            {
                cell.IsTabStop = objDet.BatchID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 5);
                cell.IsTabStop = objDet.BatchID != 0 ? false : true;
            }
        }
        #endregion

        #region dtgDetail_RowDetailsVisibilityChanged
        private void dtgDetail_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            if (dgp.RowDetailVisible)
            {
                try
                {
                    objDoc.IncomesControl.Clear();
                    int ProductID = objDoc.Detail[dtgDetail.SelectedIndex].ProductID;
                    int BatchID = objDoc.Detail[dtgDetail.SelectedIndex].BatchID;
                    BrlDRO.brDocsIncomesControl oBrl = new BrlDRO.brDocsIncomesControl();
                    oBrl.GetIncomeControl(objDoc.IncomesControl, objDoc.DocTyp, objDoc.DocID, ProductID, BatchID, Wpf256.bcApplication._UserLog);
                    foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        dtg.ItemsSource = objDoc.IncomesControl;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

