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
    public partial class cnDocsSBudGets : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocBudGet objDoc;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private bool SelItem;
        private bool _PriceCost;
        public cnDocsSBudGets()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocBudGet ndf = new EdlDRO.Ventas.cmDocBudGet();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.QtyFracc = 1;
            ndf.CreDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocBudGet def = new EdlDRO.Ventas.cmDocBudGet();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocBudGet();
            _oBrl = new BrlDRO.Ventas.brDocsBudGets();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocBudGet)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PR");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                dtgDetail.IsEnabled = false;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                UpdatePrices();
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlDRO.cdCustomer oCustomer = (EdlDRO.cdCustomer)oEntity;
            objDoc.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity(oCustomer);
                dtgDetail.IsEnabled = objDoc.CustomerID == 0 ? false : true;
                UpdatePrices();
            }
            else
            {
                FacTipoID.UpdList(objDoc.CustomerID, true, false);
            }
            GetEmail();
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlDRO.cdCustomer oEntity)
        {
            objDoc.DaysBud = 0;
            if (oEntity.Name != null)
            {
                objDoc.CustomerID = oEntity.CustomerID;
                objDoc.CustomerName = oEntity.Name;
                objDoc.CityName = oEntity.CityName;
                objDoc.DaysBud = oEntity.DaysBud;
                _CustIvaID = oEntity.IvaID;
            }
            if (FormAction != Wpf256.Forms.Action.Update)
            {
                objDoc.InvTypeID = 0;
                objDoc.FacTypeID = 0;
                objDoc.FacItemID = 0;
                objDoc.PayTypeID = 0;
                objDoc.PayMethID = 0;
                objDoc.SPersonID = 0;
            }
            FacTipoID.UpdList(objDoc.CustomerID, true, SelItem);
            UpdateTaxes();
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.PriceUnit = FacTipoID.oEntity.PriceUnit;
                objDoc.InvTypeID = FacTipoID.oEntity.InvTypeID;
                objDoc.FacItemID = FacTipoID.oEntity.FacItemID;
                objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                objDoc.PayTypeName = FacTipoID.oEntity.PayTypeName;
                objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                objDoc.PayMethName = FacTipoID.oEntity.PayMethName;
                objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                objDoc.SPersonID = FacTipoID.oEntity.SPersonID;
                objDoc.PerSale = FacTipoID.oEntity.PerSale;
                objDoc.PerPaid = FacTipoID.oEntity.PerPaid;
                InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                objDoc.FDiscount = FacTipoID.oEntity.FDiscount;
                objDoc.DiscFinc = FacTipoID.oEntity.DiscFin;
                objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
                objDoc.CustInvID = FacTipoID.oEntity.CustInvID > 0 ? FacTipoID.oEntity.CustInvID : objDoc.CustomerID;
                objDoc.CustPayID = FacTipoID.oEntity.CustPayID > 0 ? FacTipoID.oEntity.CustPayID : objDoc.CustomerID;
                objDoc.PerUtiMin = FacTipoID.oEntity.PerUtiMin;
                objDoc.PerUtiSug = FacTipoID.oEntity.PerUtiSug;
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
            objDoc.DecPrice = FacTipoID.oEntity.DecPrice;
            objDoc.FixPrice = FacTipoID.oEntity.FixPrice;
        }
        #endregion

        #region UpdateTaxes
        private void UpdateTaxes()
        {
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).First();  //.Single();
            }
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            objDoc.IvaTaxID = par.IvaTaxIDSal;
            objDoc.Taxes = _Taxes;
        }
        #endregion

        #region UpdatePrices
        private void UpdatePrices()
        {
            if (objDoc.CustomerID > 0 & objDoc.Detail.Count > 0)
            {
                try
                {
                    List<EdlDRO.enProductInf> oCollection = new List<EdlDRO.enProductInf>();
                    foreach (EdlDRO.dgProdPreDetail item in objDoc.Detail)
                    {
                        oCollection.Add(new EdlDRO.enProductInf { ProductID = item.ProductID });
                    }
                    bool PBase = false;
                    BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
                    oBrl.GetProductsPro(oCollection, objDoc.DocTyp, objDoc.DocID,
                        objDoc.CustomerID, objDoc.FacTypeID, objDoc.FacItemID,
                        objDoc.DesTyp, objDoc.DesID, PBase, objDoc.PerUtiSug,
                        objDoc.StockID, Wpf256.bcApplication._UserLog);
                    foreach (EdlDRO.dgProdPreDetail item in objDoc.Detail)
                    {
                        item.QtySRes = oCollection.Where(x => x.ProductID == item.ProductID).First().QtySRes;
                        item.QtySSeg = oCollection.Where(x => x.ProductID == item.ProductID).First().QtySSeg;
                        item.QtyDisp = oCollection.Where(x => x.ProductID == item.ProductID).First().QtyDisp;
                        item.PriceType = oCollection.Where(x => x.ProductID == item.ProductID).First().PriceType;
                        item.UnitPrice = oCollection.Where(x => x.ProductID == item.ProductID).First().UnitPrice;
                        item.Disc1 = oCollection.Where(x => x.ProductID == item.ProductID).First().Disc1;
                        item.Disc2 = oCollection.Where(x => x.ProductID == item.ProductID).First().Disc2;
                        item.UnitPCost = oCollection.Where(x => x.ProductID == item.ProductID).First().UnitPCost;
                    }
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(ex);
                }
            }
        }
        #endregion

        #region ValidDuplicate
        public override string ValidDuplicate()
        {
            UpdateTaxes();
            UpdatePrices();
            return "";
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Ventas.brDocsBudGets oBrl = new BrlDRO.Ventas.brDocsBudGets();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    if (String.IsNullOrEmpty(objDoc.StdID.Trim()))
                    {
                        UpdateTaxes();
                        objDoc.GetTotal();
                    }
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
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
        }
        #endregion

        #region btnProdInfo
        private void btnProdInfo_RunClick(object sender, RoutedEventArgs e)
        {
            if (objDoc.Detail.Count > 0 && dtgDetail.SelectedIndex > -1 && dtgDetail.SelectedIndex < objDoc.Detail.Count)
            {
                EdlDRO.dgProdPreDetail objDet = (EdlDRO.dgProdPreDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
                if (objDet != null)
                {
                    if (objDet.ProductID != 0)
                    {
                        Wpf256.bcEditWindow oWin = new bcEditWindow(new cnTempSTenderPro(objDet), "Datos Adicionales del Producto", 627, 345, this);
                        oWin.ShowDialog();
                    }
                }
            }
        }
        #endregion

        #region SetQuantity
        private void Quantity_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            if (objDoc.QtyFracc != 3 || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetQuantity(dtgDetail);
            }
        }
        private void SetQuantity(Wpf256.CustomControls.bcDataGrid dtg)
        {
            if (dtg.SelectedIndex > -1)
            {
                EdlDRO.Ventas.dgBudGetDetail objDet = (EdlDRO.Ventas.dgBudGetDetail)dtg.Items[dtg.SelectedIndex];
                if (objDet.PriceUnit)
                {
                    int Quantity = Edl256.Helper.CalculateApproximate(objDet.Quantity, objDet.Units, objDoc.QtyFracc == 2 ? true : false, true);
                    if (objDet.Quantity != Quantity)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("SE AJUSTARA LA CANTIDAD PARA EVITAR EL FRACCIONAMIENTO DEL PRODUCTO");
                        objDet.Quantity = Quantity;
                    }
                }
            }
        }
        #endregion

        #region dtgDetail_DataGridBeginEdit
        private void dtgDetail_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgProdPreDetail objDet = (EdlDRO.dgProdPreDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
                objDet.UpdUtiMin(objDoc.PerUtiSug, objDoc.PerUtiMin);
            }
            catch { }
        }
        #endregion

        #region dtgDetail_DataGridCellValue
        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            try
            {
                string MsgValid = "";
                EdlDRO.dgProdPreDetail objDet = (EdlDRO.dgProdPreDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
                if (objDet.ProductID > 0 && objDet.PriceUnix < objDet.PriceMinUnix)
                {
                    MsgValid = "EL PRECIO FINAL DE ESTE PRODUCTO ES INFERIOR AL MINIMO PERMITIDO" +
                        Environment.NewLine + "PRECIO MINIMO: " + objDet.PriceMinUnix.ToString();
                    Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region ParametersValueChanged
        private void ParametersValueChanged(object sender, RoutedEventArgs e)
        {
            if (objDoc.PriceCost != _PriceCost)
            {
                _PriceCost = objDoc.PriceCost;
                foreach (DataGridColumn column in dtgDetail.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRODUCTO":
                            column.Width = objDoc.PriceCost ? 240 + 10 : 240;
                            break;
                        case "PRESENTACION":
                            column.Width = objDoc.PriceCost ? 225 + 45 : 225;
                            break;
                        case "PRECIO BASE":
                            column.Visibility = !objDoc.PriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = !objDoc.PriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO BASE":
                            column.Visibility = objDoc.PriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = objDoc.PriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }


    }
}

