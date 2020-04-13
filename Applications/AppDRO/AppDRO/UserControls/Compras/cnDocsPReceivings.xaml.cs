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
    public partial class cnDocsPReceivings : Wpf256.cnDocs
    {
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsPReceivings()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocReceiving();
            _oBrl = new BrlDRO.Compras.brDocsReceivings();
            InitializeComponent();
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Detail;
            dtgDViewS.ItemsSource = obj.Series;
            dtgOrders.ItemsSource = obj.Orders;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "IC";
                def.EventTypeID = 2;
                def.StockID = 1;
                //def.WareHID = 1;
                def.DocDate = DateTime.Now;
                def.Priority = 3;
                def.RemLet = "R";
                def.InvLet = bcApplication.IvaID == 1 ? "A" : "C";
                _oNewContext = def;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            btnSearch.IsEnabled = false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            SuppPayID.IsEnabled = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    obj.SuppPayID = oSupplier.SupplierID;
                    btnSearch.IsEnabled = true;
                }
                FacTipoID.IsEnabled = obj.SupplierID == 0 ? false : true;
                LaboratoryID.IsEnabled = obj.SupplierID == 0 ? false : true;
                LogAgentID.IsEnabled = obj.SupplierID == 0 ? false : true;
            }
            if (obj.SupplierID == 0)
            {
                obj.SuppPayID = 0;
                obj.FacTypeID = 0;
                obj.InvTypeID = 0;
                obj.LaboratoryID = 0;
                obj.LogAgentID = 0;
            }
            FacTipoID.UpdList(obj.SupplierID, true, true);
            LaboratoryID.UpdList(obj.SupplierID, true);
            LogAgentID.UpdList(obj.SupplierID, true);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (FacTipoID.oEntity.AccAcrID != null)
                {
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                }
            }
            else
            {
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            obj.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & obj.SupplierID != 0 ? obj.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetOrders(obj.Orders, obj.DocID, Wpf256.bcApplication._UserLog);
                    BGW.RunWorkerAsync();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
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
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (View == "S")
            {
                if (obj.DocID != 0 & obj.Series.Count == 0)
                {
                    obj.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region GetPenOrd
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            int x= obj.EventTypeID;
            //GetPenOrd();
        }
        public void GetPenOrd()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetPenOrd(obj.Orders, obj.SupplierID, obj.FacTypeID, obj.StockID);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        private void dtgDetail_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            //EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            //if(obj.ProductID!=0 & obj.AddNewBatch)
            //{
            //    dtgDetail.Columns[3].Visibility = Visibility.Collapsed;
            //    dtgDetail.Columns[4].Visibility = Visibility.Visible;
            //    dtgDetail.Columns[4].IsReadOnly = false;
            //    dtgDetail.Columns[5].IsReadOnly = false;
            //}
            //else
            //{
            //    dtgDetail.Columns[3].Visibility = Visibility.Visible;
            //    dtgDetail.Columns[4].Visibility = Visibility.Collapsed;
            //    dtgDetail.Columns[4].IsReadOnly = true;
            //    dtgDetail.Columns[5].IsReadOnly = true;
            //}
        }

        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            //if (obj.ProductID != 0 & obj.AddNewBatch)
            //{
            //    dtgDetail.Columns[3].Visibility = Visibility.Collapsed;
            //    dtgDetail.Columns[4].Visibility = Visibility.Visible;
            //    dtgDetail.Columns[4].IsReadOnly = false;
            //    dtgDetail.Columns[5].IsReadOnly = false;
            //}
            //else
            //{
            //    dtgDetail.Columns[3].Visibility = Visibility.Visible;
            //    dtgDetail.Columns[4].Visibility = Visibility.Collapsed;
            //    dtgDetail.Columns[4].IsReadOnly = true;
            //    dtgDetail.Columns[5].IsReadOnly = true;
            //}
        }

        private void DtgDetail_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    if (dtgDetail.CurrentCell.Column.DisplayIndex == 4 & dtgDetail.Columns[4].IsReadOnly == true)
            //    {
            //        Wpf256.ControlsHelper.SendKey(Key.Tab);
            //        //dtgDetail.MoveFocusNavigation(e);
            //    }
            //}
            //catch { }
        }

        private void DtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            try
            {
                dtgDetail.Columns[4].IsReadOnly = false;
                dtgDetail.Columns[5].IsReadOnly = false;
                EdlDRO.Compras.dgReceivingDetail obj = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
                if (obj.BatchID != 0)
                {
                    dtgDetail.Columns[4].IsReadOnly = true;
                    dtgDetail.Columns[5].IsReadOnly = true;
                    if (dtgDetail.CurrentCell.Column.DisplayIndex == 4)
                    {
                        //Wpf256.ControlsHelper.SendKey(Key.Enter);

                        //Wpf256.ControlsHelper.SendKey(Key.Tab);
                        
                        //DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);

                        //TextBox txt = ((ContentPresenter)(dtgDetail.Columns[6].GetCellContent(row))).Content as TextBox;
                        //txt.Focus();

                        //DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 6);
                        //foreach (Wpf256.CustomControls.dgTextBoxInteger txt in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.dgTextBoxInteger>(cell))
                        //{
                        //    txt.Focus();
                        //}

                        //                        cell.Focus();
                    }
                }
            }
            catch { }
        }
    }
}


