using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using CrystalDecisions.CrystalReports.Engine;
using Edl256;
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsSOrders : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocOrder objDoc;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        private bool SelItem;
        private bool _PriceCost;
        private bool _CtrlGln;
        public cnDocsSOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocOrder ndf = new EdlDRO.Ventas.cmDocOrder();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.EventTypeID = 1;
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.InvDate = DateTime.Now;
            ndf.CreDate = DateTime.Now;
            ndf.DisDate = DateTime.Now;
            ndf.Reservar = true;
            ndf.Facturar = true;
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocOrder def = new EdlDRO.Ventas.cmDocOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocOrder();
            _oBrl = new BrlDRO.Ventas.brDocsOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewD.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1PV");
                EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
                _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                _IvaTasas = par.IvaTasas;
                _Taxes = par.Taxes;
                _CtrlGln = par.CtrlGlnPedidos;
                BrlDRO.Ventas.brTemplates oBit = new BrlDRO.Ventas.brTemplates();
                _Templates = oBit.GetList(Wpf256.bcApplication._UserLog);
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    dtgDetail.IsEnabled = false;
                }
                if (FormAction == Wpf256.Forms.Action.Update)
                {
                    UpdatePrices();
                }
                Reservar.Visibility = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? Visibility.Visible : Visibility.Hidden;
                Facturar.Visibility = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? Visibility.Visible : Visibility.Hidden;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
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
            objDoc.StdID = objDoc.DocID != 0 || objDoc.WorkID != 0 ||
                objDoc.PackID != 0 || objDoc.ShipID != 0 || objDoc.DisNum != 0 ||
                objDoc.CreDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.ShipDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.FacDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.DisDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.FacNum != 0 ? objDoc.StdID = "" : objDoc.StdID;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity(oCustomer);
                dtgDetail.IsEnabled = objDoc.CustomerID == 0 ? false : true;
                UpdatePrices();
            }
            else
            {
                objDoc.AgentID = objDoc.CustomerID == 0 ? 0 : objDoc.AgentID;
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                FacTipoID.UpdList(objDoc.CustomerID, true, false);
            }
            UpdStages();
            GetEmail();
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            if (oEntity.Name != null)
            {
                objDoc.CustomerID = oEntity.CustomerID;
                objDoc.CustomerName = oEntity.Name;
                objDoc.CityName = oEntity.CityName;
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
            objDoc.AgentID = objDoc.CustomerID == 0 ? 0 : objDoc.AgentID;
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
            UpdateTaxes();
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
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
                objDoc.DocTypeID = FacTipoID.oEntity.DocTypeID;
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
            objDoc.TemplateID = FacTipoID.oEntity.TemplateID == 0 ? 1 : FacTipoID.oEntity.TemplateID;
            string BarTitle = Template.BarTitle;
            foreach (EdlDRO.enTemplate item in _Templates.Where(x => x.TemplateID == objDoc.TemplateID))
            {
                Template.BarTitle = "    " + item.BarTitle;
                Template.CntMain = item.CntMain;
                Template.CntChild = item.CntChild;
                switch(objDoc.TemplateID)
                {
                    case 2:
                        Template.CntMain = "AppDRO.cnTempSBudGetDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSBudGetDet,AppDRO";
                        break;
                    case 3:
                        Template.CntMain = "AppDRO.cnTempSTenderDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSTenderDet,AppDRO";
                        break;
                    default:
                        Template.CntMain = "AppDRO.cnTempSOrderDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSOrderDet,AppDRO";
                        break;
                }
            }
            if (BarTitle != Template.BarTitle)
            {
                Template.Setup();
            }
            objDoc.PListID = FacTipoID.oEntity.PListID;
            objDoc.DecPrice = FacTipoID.oEntity.DecPrice;
            objDoc.FixPrice = FacTipoID.oEntity.FixPrice;
            objDoc.PriceUnit = FacTipoID.oEntity.PriceUnit;
            objDoc.NoteDoc = FacTipoID.oEntity.NoteDoc;
            objDoc.RemCopies = FacTipoID.oEntity.RemCopies;
            objDoc.RemCopDif = FacTipoID.oEntity.RemCopDif;
            objDoc.InvCopies = FacTipoID.oEntity.InvCopies;
            objDoc.InvCopDif = FacTipoID.oEntity.InvCopDif;
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, objDoc.NotDispatch, true, SelItem);
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                x_Reservar.Visibility = Visibility.Visible;
                x_Facturar.Visibility = Visibility.Visible;
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, objDoc.NotDispatch, true, SelItem);
                BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    if (String.IsNullOrEmpty(objDoc.StdID.Trim()))
                    {
                        UpdateTaxes();
                        objDoc.GetTotal();
                    }
                    oBrl.GetStages(objDoc.Stages, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    UpdStages();
                    Template.UpdTemp(this.FormID, objDoc.DesID);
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
                try
                {
                    BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
                    Edl256.enDocParams oPar = (Edl256.enDocParams)_oParameters;
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, bcApplication._UserLog);
                        AfterAddItem();
                        if (_IsCnDocs && oPar.PrintAfterInsert)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
                        if (oPar != null && _IsCnDocs && oPar.EmailAfterInsert)
                        {
                            SendEmail(false);
                        }
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        _AddRetVal = oBrl.UpdData(_oEntContext, bcApplication._UserLog).ToString();
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                        if (_IsCnDocs && oPar.PrintAfterUpdate)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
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

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (!String.IsNullOrEmpty(_AddRetVal) && _AddRetVal.Length == 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            AfterUpdItem();
        }
        #endregion

        #region AfterUpdItem
        public override void AfterUpdItem()
        {
            BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
            try
            {
                string RetVal = oBrl.GetStages(objDoc.Stages, objDoc.DocID, Wpf256.bcApplication._UserLog);
                if (!String.IsNullOrEmpty(RetVal))
                {
                    objDoc.WorkID = Convert.ToInt32(RetVal.Substring(0, 10));
                    objDoc.SisCauseID = Convert.ToInt32(RetVal.Substring(10, 3));
                    string SisCauseName = RetVal.Substring(13, RetVal.Length - 13);
                    if (!String.IsNullOrEmpty(SisCauseName))
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning(SisCauseName);
                    }
                }
                UpdStages();
                UpdFilesAttachments(objDoc.DocID);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            UpdFilesAttachments(objDoc.DocID);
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
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
            UpdateTaxes();
            UpdatePrices();
            return "";
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            oDT = null;
            if (objDoc.WorkID != 0)
            {
                EdlDRO.Ventas.cmRegWorkOrderPrn objReg = new EdlDRO.Ventas.cmRegWorkOrderPrn();
                BrlDRO.Ventas.brSWorkOrders oBrl = new BrlDRO.Ventas.brSWorkOrders();
                oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
                oBrl.GetWorkOrdersPen(objDoc.WorkID, objReg, Wpf256.bcApplication._UserLog);
                if (objReg.Detail.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCUENTRA PENDIENTE LA ORDEN DE TRABAJO " + Edl256.Helper.StrZero(objDoc.WorkID, 10));
                else
                {
                    int ComprobanteCopia = 1;
                    Reports.Ventas.dsWorkOrders.dtComprobanteDataTable dtc = new Reports.Ventas.dsWorkOrders.dtComprobanteDataTable();
                    var SortedListC = objReg.Detail.OrderBy(x => x.WorkID);
                    foreach (EdlDRO.Ventas.dgWorkOrderPrn item in SortedListC)
                    {
                        item.PrnNum = objDoc.WorkID;
                        item.PrnDate = DateTime.Now;
                        dtc.AdddtComprobanteRow(item.WorkID, item.PrnNum, item.PrnDate,
                            item.InvTypeID, item.InvTypeName, item.StockName,
                            item.CustomerID, item.CustomerName, item.AgentName,
                            item.AgentGln, item.AgentAddress,
                            item.AgentProvCode, item.AgentCityName, item.CarrierName, ComprobanteCopia);
                    }

                    Reports.Ventas.dsWorkOrders.dtProductoDataTable dtp = new Reports.Ventas.dsWorkOrders.dtProductoDataTable();
                    var SortedListP = objReg.Products.OrderByDescending(x => x.Cold).ThenBy(x => x.Location)
                        .ThenBy(x => x.ProductName).ThenBy(x => x.Detail)
                        .ThenBy(x => x.ProductID).ThenBy(x => x.ExpDate);
                    foreach (EdlDRO.Ventas.enWorkOrderPrn item in SortedListP)
                    {
                        dtp.AdddtProductoRow(item.WorkID, item.Location, item.ProductID,
                            item.ProductName, item.Detail, item.LaboratoryName,
                            item.Cold ? "(F)" : "", item.ExpDate, item.Quantity);
                    }
                    DataSet dsSource = new DataSet();
                    dsSource.Tables.Add(dtc);
                    dsSource.Tables.Add(dtp);
                    string dsSort = "OrdenNumero ASC";
                    FormRep.BuildReport(new Reports.Ventas.rpWorkOrders(), objDoc.WorkID, dsSource,
                        dsSort, objDoc.PrnDocCopie, true);
                    oBrl.UpdWorkOrdersPen(objDoc.WorkID, Wpf256.bcApplication._UserLog);
                }
            }
        }
        #endregion

        #region Stages
        private void UpdStages()
        {
            Stages.Setup();
            //foreach (cnTempWOrdTit ctrl in ControlsHelper.FindVisualChildren<cnTempWOrdTit>(Stages))
            //{
            //    ctrl.Set();
            //}
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            if (objDoc.TemplateID < 2)
            {
                BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
                try
                {
                    RetVal = oBrl.GetDisNum(objDoc.DocID, objDoc.DisNum, objDoc.DisDate, Wpf256.bcApplication._UserLog);
                    if (String.IsNullOrEmpty(RetVal))
                    {
                        string ValidGln = "";
                        if (_CtrlGln)
                            ValidGln=ValidGLN();
                        if (!string.IsNullOrEmpty(ValidGln))
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(ValidGln, "DESEA GRABAR EL PEDIDO QUEDANDO RETENIDO") == MessageBoxResult.Yes)
                            {
                                objDoc.SisCauseID = 13;
                            }
                            else
                            {
                                RetVal = "NODIALOG";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        #region ValidGLN
        private string ValidGLN()
        {
            string RetVal = "";
            try
            {
                bool ExcepVentas = false;
                DateTime FechaBaja = new DateTime(2001, 01, 01);
                SntDRO.brWebService oBrl = new SntDRO.brWebService();
                if (string.IsNullOrEmpty(objDoc.AgentGln))
                {
                    if (AgentID.oEntity != null)
                    {
                        objDoc.AgentGln = AgentID.oEntity.AgentGln;
                        objDoc.AgentCuit = AgentID.oEntity.AgentCuit;
                        ExcepVentas = AgentID.oEntity.ExcepVentas;
                    }
                }
                string Gln = objDoc.AgentGln;
                string Cuit = objDoc.AgentCuit;
                string Descripcion = "";
                int LocalidadID = 0;
                int ProvinciaID = 0;
                int ATypeID = 0;
                if (!String.IsNullOrEmpty(Gln))
                {
                    List<SntDRO.agente> Agentes = oBrl.GetAnmatAgentes(Gln, Cuit, Wpf256.bcApplication._UserLog);
                    if (Agentes.Count == 1)
                    {
                        LocalidadID = Edl256.Helper.ConvertToInt32(Agentes[0].id_localidad);
                        ProvinciaID = Edl256.Helper.ConvertToInt32(Agentes[0].id_provincia);
                        ATypeID = Edl256.Helper.ConvertToInt32(Agentes[0].id_tipo_agente);
                    }
                    List<SntDRO.agente> Agents = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(Gln, Cuit, Descripcion,
                        ATypeID, ProvinciaID, LocalidadID, Wpf256.bcApplication._UserLog);
                    if (Agents.Count == 1)
                    {
                        FechaBaja = Edl256.Helper.ConvertToDateTime(Agents[0].fechabaja);
                        oBrl.UpdAnmatAgente(Agents, Wpf256.bcApplication._UserLog);
                    }
                }
                if (FechaBaja > new DateTime(2001, 01, 01) & FechaBaja < DateTime.Now & !ExcepVentas)
                {
                    RetVal = "EL GLN SE ENCUENTRA DADO DE BAJA DESDE EL " + Edl256.Helper.DateToDD_MM_YY(FechaBaja);
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE PUDO CONTROLAR EL GLN", ex);
            }
            return RetVal;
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
            //HABILITAR EN LA INSTALACION DEFINITIVA
            //try
            //{
            //    string MsgValid = "";
            //    EdlDRO.dgProdPreDetail objDet = (EdlDRO.dgProdPreDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            //    if (objDet.ProductID > 0 && objDet.PriceUnix < objDet.PriceMinUnix)
            //    {
            //        MsgValid = "EL PRECIO FINAL DE ESTE PRODUCTO ES INFERIOR AL MINIMO PERMITIDO" +
            //            Environment.NewLine + "PRECIO MINIMO: " + objDet.PriceMinUnix.ToString();
            //        Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
            //    }
            //}
            //catch (Exception exCmd)
            //{
            //    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            //}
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

