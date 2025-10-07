using CrystalDecisions.CrystalReports.Engine;
using EdlERP.Afip;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
    public partial class cnDocsPOrders : Wpf256.cnDocs
    {
        //TESTING DOCDATE READONLY XML, UPDATEPRICES

        private EdlDRO.Compras.cmDocOrder objDoc;
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        public cnDocsPOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocOrder ndf = new EdlDRO.Compras.cmDocOrder();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.DocDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocOrder def = new EdlDRO.Compras.cmDocOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocOrder();
            _oBrl = new BrlDRO.Compras.brDocsOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewD.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
                _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("OC");
                EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
                //TESTING////////////////////////////////////////
                //if (FormAction == Wpf256.Forms.Action.Update)
                //{
                //    UpdatePrices();
                //}
                BrlDRO.Compras.brTemplates oBit = new BrlDRO.Compras.brTemplates();
                _Templates = oBit.GetList(Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SupplierID = oSupplier.SupplierID;
                    objDoc.SuppPayID = oSupplier.SuppPayID == 0 ? oSupplier.SupplierID : oSupplier.SuppPayID;
                    objDoc.PayTypeID = oSupplier.PayTypeID;
                    objDoc.DaysDue = oSupplier.DaysDue;
                }
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.FacItemID = 0;
                    objDoc.LaboratoryID = 0;    
                    objDoc.PayTypeID = 0;
                    objDoc.PayMethID = 0;
                    objDoc.Detail.Clear();
                }
                ParEntity(oSupplier);
                FacTipoID.UpdList(objDoc.SupplierID, true, true);
            }
            else
            {
                FacTipoID.UpdList(objDoc.SupplierID, true, false);
            }
            bool SelItem = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SelItem = true;
                UpdatePrices();
            }
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem);
            LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
            GetEmail();
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmSupplier oEntity)
        {
            if (oEntity.Name != null)
            {
                objDoc.SupplierID = oEntity.SupplierID;
                objDoc.SupplierName = oEntity.Name;
                objDoc.SuppPayID = oEntity.SuppPayID == 0 ? oEntity.SupplierID : oEntity.SuppPayID;
                objDoc.Note = oEntity.NoteInv;
                objDoc.Cuit = oEntity.Cuit;
                objDoc.IvaID = oEntity.IvaID;
                objDoc.Address = oEntity.Address;
                objDoc.CityName = oEntity.CityName;
                objDoc.PostalCode = oEntity.PostalCode;
                objDoc.ProvinceName = oEntity.ProvinceName;
                objDoc.IvaName = oEntity.IvaName;
            }
            else
            {
                objDoc.InvTypeID = 0;
                objDoc.FacTypeID = 0;
                objDoc.FacItemID = 0;
                objDoc.PayTypeID = 0;
                objDoc.PayMethID = 0;
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {

            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    objDoc.FacTypeID = FacTipoID.oEntity.FacTypeID;
                    objDoc.FacItemID = FacTipoID.oEntity.FacItemID;
                    objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    objDoc.PayTypeName = FacTipoID.oEntity.PayTypeName;
                    objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                    objDoc.PayMethName = FacTipoID.oEntity.PayMethName;
                    objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                    objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                    objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                }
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
                switch (objDoc.TemplateID)
                {
                    case 2:
                        Template.CntMain = "AppDRO.cnTempPBudGetDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPBudGetDet,AppDRO";
                        break;
                    case 3:
                        Template.CntMain = "AppDRO.cnTempPTenderDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPTenderDet,AppDRO";
                        break;
                    default:
                        Template.CntMain = "AppDRO.cnTempPGeneralDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPGeneralDet,AppDRO";
                        break;
                }
            }
            if (BarTitle != Template.BarTitle)
            {
                Template.Setup();
            }
        }
        #endregion

        #region LaboratoryID
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & objDoc.SupplierID != 0 ? objDoc.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsOrders oBrl = new BrlDRO.Compras.brDocsOrders();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    Template.UpdTemp(this.FormID, objDoc.DesID);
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

        #region UpdatePrices
        private void UpdatePrices()
        {
            if (objDoc.SupplierID > 0 & objDoc.Detail.Count > 0)
            {
                try
                {
                    List<EdlDRO.enProductInf> oCollection = new List<EdlDRO.enProductInf>();
                    foreach (EdlDRO.dgProdPreDetail item in objDoc.Detail)
                    {
                        oCollection.Add(new EdlDRO.enProductInf { ProductID = item.ProductID });
                    }
                    BrlDRO.Compras.brProducts oBrl = new BrlDRO.Compras.brProducts();
                    oBrl.GetProductsPro(oCollection, objDoc.SupplierID, objDoc.FacTypeID, objDoc.FacItemID,
                        objDoc.DesTyp, objDoc.DesID, objDoc.StockID, Wpf256.bcApplication._UserLog);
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
            objDoc.DocDate = DateTime.Now;
            UpdatePrices();
            return "";
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            string dsSort = "ComprobanteNumero ASC";
            Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
            Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

            List<EdlDRO.Compras.cmDocOrder> objDocs = new List<EdlDRO.Compras.cmDocOrder>();
            objDocs.Add(objDoc);
            BrlDRO.Compras.brDocOC oBiz = new BrlDRO.Compras.brDocOC();
            List<EdlDRO.Acreedores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

            #region DataTables
            foreach (EdlDRO.Acreedores.enDocFactura item in Comprobantes)
            {
                Byte[] QRCodigo =null;
                dtParent.AdddtComprobanteRow(
                    item.DocID,
                    "",
                    item.EmpresaRazonSocial,
                    item.EmpresaNombreFantasia,
                    item.EmpresaDomicilio,
                    item.EmpresaLocalidad,
                    item.EmpresaProvincia,
                    item.EmpresaCodigoPostal,
                    item.EmpresaCondicionIva,
                    item.EmpresaCUIT,
                    item.EmpresaGLN,
                    item.EmpresaCondicionIngresosBrutos,
                    item.EmpresaInscripcionIngresosBrutos,
                    item.EmpresaFechaInicioActividades,
                    item.EmpresaLogoCabecera,
                    item.EmpresaLogoDetalle,
                    item.ComprobanteConcepto,
                    item.ComprobanteCopia,
                    item.ComprobanteLetra,
                    item.ComprobanteCodigo,
                    item.Comprobante,
                    item.ComprobantePuntoVenta,
                    item.ComprobanteNumero,
                    item.ComprobanteCodigoBarras,
                    item.FechaEmision,
                    item.FechaVencimiento,
                    item.CondicionVenta,
                    item.PlazoVencimiento,
                    item.FormaPago,
                    item.PlazoEntrega,
                    item.FechaPeriodoDesde,
                    item.FechaPeriodoHasta,
                    item.ClienteCodigo,
                    item.ClienteCondicionIva,
                    item.ClienteCuit,
                    item.ClienteGln,
                    item.ClienteRazonSocial,
                    item.ClienteDomicilio,
                    item.ClienteLocalidad,
                    item.ClienteProvincia,
                    item.ClienteCodigoPostal,
                    item.ObservacionesCabecera,
                    item.ObservacionesPie,
                    item.SubTotalDetalle,
                    item.DescuentoFinanciero,
                    item.DescuentoFinancieroImporte,
                    item.DescuentoFinancieroLeyenda,
                    item.DescuentoImporte1,
                    item.DescuentoImporte2,
                    item.DescuentoGeneral,
                    item.DescuentoGeneralImporte,
                    item.SubTotal,
                    item.IvaTasa1,
                    item.IvaImporte1,
                    item.IvaTasa2,
                    item.IvaImporte2,
                    item.PercepcionIva,
                    item.PercepcionIngresosBrutos,
                    item.PercepcionMunicipal,
                    item.OtrosTributos,
                    item.Total,
                    item.CAE,
                    item.CAEFechaVencimiento,
                    item.CAECodificado,
                    item.CAECodigoBarras,
                    QRCodigo,
                    item.DetalleTipo,
                    item.ObsAdicionales1,
                    item.ObsAdicionales2,
                    item.ObsAdicionales3,
                    item.ObsAdicionales4,
                    item.ObsAdicionales5,
                    item.ObsAdicionales6,
                    item.Anulado,
                    item.Remito);
                foreach (EdlDRO.Acreedores.enFacturaDesProd det in item.Productos)
                {
                    dtProducts.AdddtProductoRow(
                        det.DocID,
                        det.DisID,
                        det.RemDate,
                        det.RemPto,
                        det.RemNum,
                        det.Item,
                        det.ProductID,
                        det.Producto,
                        det.Laboratorio,
                        det.Obs,
                        det.Lote,
                        det.Vto,
                        det.PrecioBase,
                        det.Dto1,
                        det.Dto2,
                        det.PrecioUnitario,
                        det.Cantidad,
                        det.Total);
                }
            }
            #endregion

            DataSet dsSource = new DataSet();
            dsSource.Tables.Add(dtParent);
            dsSource.Tables.Add(dtProducts);

            string Reporte = "AppDRO.Reports.Compras.rpDocVarios,AppDRO";
            Type type = Type.GetType(Reporte);
            ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
            FormRep.BuildReport(Report, objDoc.DocID, dsSource,
                dsSort, objDoc.PrnDocCopie, true);
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

