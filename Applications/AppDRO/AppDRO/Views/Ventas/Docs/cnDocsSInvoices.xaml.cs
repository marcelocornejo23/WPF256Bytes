using CrystalDecisions.CrystalReports.Engine;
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
    public partial class cnDocsSInvoices : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocInvoice objDoc;
        private bool _wsAfipFElect = false;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        private bool SelItem;
        public cnDocsSInvoices()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocInvoice def = new EdlDRO.Ventas.cmDocInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocInvoice();
            _oBrl = new BrlDRO.Ventas.brDocsInvoices();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocInvoice)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                _wsAfipFElect = par.wsAfipFElect;
                _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                _IvaTasas = par.IvaTasas;
                _Taxes = par.Taxes;
                BrlDRO.Ventas.brTemplates oBit = new BrlDRO.Ventas.brTemplates();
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
            FacTipoID.UpdList(objDoc.CustomerID, true, SelItem);
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
            GetEmail();
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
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
                        Template.CntMain = "AppDRO.cnTempSBudGetDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSBudGetDet,AppDRO";
                        break;
                    case 3:
                        Template.CntMain = "AppDRO.cnTempSTenderDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSTenderDet,AppDRO";
                        break;
                    default:
                        Template.CntMain = "AppDRO.cnTempSGeneralDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempSGeneralDet,AppDRO";
                        break;
                }
            }
            if (BarTitle != Template.BarTitle)
            {
                Template.Setup();
            }
            if (String.IsNullOrEmpty(objDoc.FacTipoID))
            {
                objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
            }
        }
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true, true);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, SelItem);
                objDoc.IvaTaxID = par.IvaTaxIDPur;
                BrlDRO.Ventas.brDocsInvoices oBrl = new BrlDRO.Ventas.brDocsInvoices();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    string Remito = "";
                    if (objDoc.Detail.Count > 0)
                    {
                        if (objDoc.Detail[0].RemNum != 0)
                        {
                            Remito = Wpf256.BaseHelper.StrZero(objDoc.Detail[0].RemPto, 2) + "-" +
                                Wpf256.BaseHelper.StrZero(objDoc.Detail[0].RemNum, 8) + " " +
                                objDoc.Detail[0].RemDate.ToShortDateString();
                        }
                    }
                    objDoc.Remito = Remito;
                    Template.UpdTemp(this.FormID, objDoc.DesID);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.Doc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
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
            string dsSort = "ComprobanteNumero ASC";
            Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
            Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
            Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

            List<EdlDRO.Ventas.rgDocInvoice> objDocs = new List<EdlDRO.Ventas.rgDocInvoice>();
            objDocs.Add(objDoc);
            BrlDRO.Ventas.brDocFactura oBiz = new BrlDRO.Ventas.brDocFactura();
            List<EdlDRO.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

            #region DataTables
            foreach (EdlDRO.Deudores.enDocFactura item in Comprobantes)
            {
                System.Drawing.Bitmap qrBitmap = Wpf256.ControlsHelper.GenQRBitmap(item.CAECodigoQR);
                MemoryStream stream = new MemoryStream();
                qrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                Byte[] QRCodigo = stream.ToArray();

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
                    item.PlazoValores,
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
                foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos)
                {
                    dtTributos.AdddtTributosRow(
                        det.DocID,
                        det.Descripcion,
                        det.Observaciones,
                        det.BaseImponible,
                        det.Alicuota,
                        det.Importe);
                }
                foreach (EdlDRO.Deudores.enFacturaDesProd det in item.Productos)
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
            dsSource.Tables.Add(dtTributos);
            dsSource.Tables.Add(dtProducts);

            string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
            Type type = Type.GetType(Reporte);
            ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
            FormRep.BuildReport(Report, objDoc.DocNum, dsSource,
                dsSort, objDoc.PrnDocCopie, true);
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

