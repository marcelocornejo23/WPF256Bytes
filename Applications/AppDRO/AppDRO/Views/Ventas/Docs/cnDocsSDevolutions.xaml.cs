using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class cnDocsSDevolutions : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocDevolution objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private bool SelItem;
        private string _revlet = "R";
        private int _revpto = 0;
        private string _favlet = "C";
        private int _favpto = 0;
        public cnDocsSDevolutions()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevolution ndf = new EdlDRO.Ventas.cmDocDevolution();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.DevLet = "R";
            ndf.DevPto = 2;
            ndf.DevDoc = "RV";
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocDevolution def = new EdlDRO.Ventas.cmDocDevolution();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DevLet = "R";
            def.DevPto = 2;
            def.DevDoc = "RV";
            _oEntContext = new EdlDRO.Ventas.cmDocDevolution();
            _oBrl = new BrlDRO.Ventas.brDocsDevolutions();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevolution)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DV");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            _revlet = par.RevLet;
            _revpto = par.RevPto;
            _favlet = par.FavLet;
            _favpto = par.FavPto;
            objDoc.DevLet = _revlet;
            objDoc.DevPto = _revpto;
        }
        #endregion

        #region SetSearch   /*por defecto busca pendiente*/
        public override void SetSearch()
        {
            objDoc.StdID = " ";
        }
        #endregion

        #region SetQuery    /*si la busqueda tiene id resetea el estado*/
        public override void SetQuery()
        {
            objDoc.DevLet = objDoc.DocID != 0 || objDoc.DevNum == 0 ? "" : objDoc.DevLet;
            objDoc.DevPto = objDoc.DocID != 0 || objDoc.DevNum == 0 ? 0 : objDoc.DevPto;
            objDoc.StdID = objDoc.DocID != 0 ||
                objDoc.CreDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.DevNum != 0 ? objDoc.StdID = "" : objDoc.StdID;
            objDoc.DevDoc = "";
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if ((FormAction != Wpf256.Forms.Action.Insert & FormAction != Wpf256.Forms.Action.Update) || objDoc.CustomerID == 0)
            {
                objDoc.AgentID = 0;
            }
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlDRO.Ventas.brDocsDevOrders oBrl = new BrlDRO.Ventas.brDocsDevOrders();
            try
            {
                //oBrl.GetDevOrdersDoc(objDoc, SerialID, Wpf256.bcApplication._UserLog);
                //if (objDoc.DevID == 0)
                //{
                //    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUN COMPROBANTE");
                //}
                //else
                //{
                //    foreach (AppERP.ccCboDocCustomers ctrl in Wpf256.ControlsHelper.FindLogicalChildren<AppERP.ccCboDocCustomers>(EntityID))
                //    {
                //        ctrl.UpdList(objDoc.CustomerID);
                //    }
                //    AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
                //    CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, true);
                //    EntityID.SetCtrEnabled(objDoc.DevLet == "X" ? true : false);
                //    AgentID.IsEnabled = objDoc.DevLet == "X" ? true : false;
                //    CarrierID.IsEnabled = objDoc.DevLet == "X" ? true : false;
                //    StockID.IsEnabled = false;
                //    DevLet.IsEnabled = false;
                //    DevDoc.IsEnabled = false;
                //    DevFCE.IsEnabled = false;
                //    DevPto.IsEnabled = false;
                //    DevNum.IsEnabled = false;
                //    dtgPGroup.CanUserAddRows = false;
                //    dtgPGroup.CanUserDeleteRows = false;
                //    dtgPGroup.Columns[0].IsReadOnly = true;
                //    dtgPGroup.Columns[7].IsReadOnly = false;
                //    btnSearch.IsEnabled = false;
                //}
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region DevDoc_HandlerValueChanged
        private void DevDoc_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.DevLet = objDoc.DevDoc == "AN" ? "X" : objDoc.DevDoc == "RV" ? _revlet : _favlet;
            objDoc.DevPto = objDoc.DevDoc == "AN" ? 0 : objDoc.DevDoc == "RV" ? _revpto : _favpto;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                BrlDRO.Ventas.brDocsDevolutions oBrl = new BrlDRO.Ventas.brDocsDevolutions();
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
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevolutionDetail objDet = (EdlDRO.Ventas.dgDevolutionDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDet.StockID = objDoc.StockID;
            //objDet.Quantity = objDet.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevolutionDetail objDet = (EdlDRO.Ventas.dgDevolutionDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.BatchID == 0)
            {
                objDet.WarehID = 0;
                objDet.WarehName = "";
                //objDet.Quantity = 0;
            }
        }
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevolutionDetail objDet = (EdlDRO.Ventas.dgDevolutionDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.WarehID == 0)
            {
                //objDet.Quantity = 0;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (dtgDetail.CurrentColumn != null & objDoc.Detail.Count > dtgDetail.SelectedIndex)
                objDoc.Detail[dtgDetail.SelectedIndex].Validate = dtgDetail.CurrentColumn.DisplayIndex == 1 || dtgDetail.CurrentColumn.DisplayIndex == 7 ? true : false;
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevolutionDetail objDet;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                objDet = new EdlDRO.Ventas.dgDevolutionDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                objDet = (EdlDRO.Ventas.dgDevolutionDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(objDet);
        }

        private void SetDataGridColumnEdit(EdlDRO.Ventas.dgDevolutionDetail objDet)
        {
            dtgDetail.Columns[4].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[6].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[7].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            if (cell != null)
            {
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 6);
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 7);
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

