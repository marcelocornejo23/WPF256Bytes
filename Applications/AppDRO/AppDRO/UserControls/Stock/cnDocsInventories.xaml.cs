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
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsInventories()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocInventories def = new EdlDRO.cmDocInventories();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocInventories();
            _oBrl = new BrlDRO.brDocsInventories();
            InitializeComponent();
            EdlDRO.cmDocInventories obj = (EdlDRO.cmDocInventories)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Detail;
            dtgDViewS.ItemsSource = obj.Series;
        }


        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IN");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.cmDocInventories def = new EdlDRO.cmDocInventories();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "IN";
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                def.MinExpDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.cmDocInventories obj = (EdlDRO.cmDocInventories)_oEntContext;
            if (obj.DocID != 0)
            {
                obj.MinExpDate = obj.CreDate;
                BrlDRO.brDocsInventories oBrl = new BrlDRO.brDocsInventories();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.cmDocInventories obj = (EdlDRO.cmDocInventories)_oEntContext;
            try
            {
                oSerial.Clear();
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                sBrl.GetSeries(oSerial, obj.Doc, obj.DocID, Wpf256.bcApplication._UserLog);
            }
            catch { }
        }
        public override void ItemDetailView(string View)
        {
            EdlDRO.cmDocInventories obj = (EdlDRO.cmDocInventories)_oEntContext;
            if (View == "S")
            {
                if (obj.DocID != 0 & obj.Series.Count == 0)
                {
                    obj.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.cmDocInventories obj = (EdlDRO.cmDocInventories)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgInventoriesDetail obj = (EdlDRO.dgInventoriesDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            dtgDetail.Columns[4].IsReadOnly = obj.BatchID == 0 ? false : true;
            dtgDetail.Columns[5].IsReadOnly = obj.BatchID == 0 ? false : true;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            cell.IsTabStop = obj.BatchID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 5);
            cell.IsTabStop = obj.BatchID != 0 ? false : true;
        }
        #endregion
    }
}

