using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class cnRegsSDispatchNotes : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegDispatchNote objReg;
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        private string MsgError = "";
        public cnRegsSDispatchNotes()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegDispatchNote();
            EdlDRO.Ventas.cmRegDispatchNote def = new EdlDRO.Ventas.cmRegDispatchNote();
            Edl256.InpcHelper.ResetProperties(def);
            def.DateEnd = DateTime.Now;
            def.EmpresaIvaID = bcApplication.IvaID;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegDispatchNote)_oEntContext;
            dtgParent.ItemsSource = objReg.DispatchNotes;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            BrlERP.brVarParams oPar = new BrlERP.brVarParams();
            _wsAfipParams = oPar.GetVarParams("WsAfip", Wpf256.bcApplication._UserLog);
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                MsgError = "";
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ReInit
        public override void ReInit()
        {
            Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgError);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(objReg.PrinterDoc))
                PrinterDoc.UpdList(PrinterDoc.cboParameter);
            BrlDRO.brRegSDispacthNotes oBrl = new BrlDRO.brRegSDispacthNotes();
            try
            {
                pgbBegin(10);
                pgbUpdate(2);
                oBrl.GetDispatchNotes(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(4);
                if (objReg.DispatchNotes.Count != 0)
                {
                    BrlERP.brParameters oBip = new BrlERP.brParameters();
                    objReg.Parameters = (EdlERP.enParameters)oBip.GetParameters("1FVFC");
                    EdlERP.enParameters par = (EdlERP.enParameters)objReg.Parameters;
                    objReg.wsAfipFElect = par.wsAfipFElect;
                    objReg.IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                    objReg.IvaTasas = par.IvaTasas;
                    objReg.Taxes = par.Taxes;
                    oBip = null;
                    pgbUpdate(6);
                    BrlERP.brPerIngBrutos oBiz = new BrlERP.brPerIngBrutos();
                    List<Edl256.enKey> oKeyCollection = new List<Edl256.enKey>();
                    oKeyCollection.AddRange(objReg.DispatchNotes.GroupBy(x => x.CustInvID).Select(y => new Edl256.enKey { KeyID = y.First().CustInvID }).ToList());
                    objReg.PerIBCust = oBiz.GetData(oKeyCollection, Wpf256.bcApplication._UserLog);
                    oBiz = null;
                    pgbUpdate(8);
                    objReg.SetDispatchNotes();
                }
                pgbUpdate(9);
                pgbEnd();
                if (objReg.DispatchNotes.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON REMITOS PENDIENTES PARA FACTURAR");
                }
                else
                {
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    InvTypeID.IsEnabled = false;
                    CustomerID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    BeginWorkOrder();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.Content.ToString() == "SEL")
                {
                    objReg.IsSelected = !objReg.IsSelected;
                    objReg.DispatchNotes.Update(x => x.IsSelected = objReg.IsSelected);
                }
            }
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgParent.SelectedIndex;
            if (i > -1)
            {
                objReg.DispatchNotes[i].IsSelected = !objReg.DispatchNotes[i].IsSelected;
            }
        }
        #endregion

        #region BeginWorkOrder
        public void BeginWorkOrder()
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (objReg.DispatchNotes.Where(x => x.IsSelected).ToList().Count == 0)
            {
                RetVal = "NO SE HA SELECCIONADO NINGUN REMITO PARA FACTURAR";
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                pgbBegin(10);
                objReg.SetInvoices();
                AfipAutorizar();
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                oBrl.UpdWorkOrdersInv(objReg.Invoices.Where(x => !String.IsNullOrEmpty(x.Cai)).ToList(),
                    Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                foreach (EdlDRO.Ventas.rgDocInvoice item in objReg.Invoices)
                {
                    foreach (EdlDRO.Ventas.dgDispatchNote iter in objReg.DispatchNotes.Where(x => x.FacID == item.FacID))
                    {
                        iter.DocNum = item.DocNum;
                        iter.DocID = item.DocID;
                        break;
                    }
                }
                int qtysel = objReg.DispatchNotes.Where(x => x.IsSelected).Count();
                int qtyaut = objReg.DispatchNotes.Where(x => x.IsSelected & x.DocNum != 0).Count();
                int qtysav = objReg.DispatchNotes.Where(x => x.IsSelected & x.DocID != 0).Count();
                InitAfterProcess = qtysel == qtyaut & qtysel == qtysav ? true : false;
                if (!InitAfterProcess)
                {
                    MsgError = "REMITOS SELECCIONADOS: " + qtysel.ToString() + Environment.NewLine +
                                "REMITOS AUTORIZADOS  : " + qtyaut.ToString() + Environment.NewLine +
                                "REMITOS FACTURADOS   :" + qtysav.ToString() + Environment.NewLine;
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        #region AfipAutorizar
        private void AfipAutorizar()
        {
            foreach (EdlDRO.Ventas.rgDocInvoice item in objReg.Invoices.Where(x => x.DocNum == 0))
            {
                item.AfipError = GetAutorizacion(item);
            }
        }
        private string GetAutorizacion(EdlDRO.Ventas.rgDocInvoice objDoc)
        {
            string RetVal = "";
            if (objReg.wsAfipFElect)
            {
                try
                {
                    if (objDoc.AsocDocNum == 0) objDoc.ResetAsocDoc();
                    BrlERP.Afip.brFacElect oBrl = new BrlERP.Afip.brFacElect();
                    objDoc.CbteTipo = oBrl.GetCbteTipo(objDoc.FCE == null ? false : (bool)objDoc.FCE, objDoc.DocLet, objDoc.Doc);
                    if (String.IsNullOrEmpty(objDoc.Cai))
                    {
                        RetVal = oBrl.Autorizar(objDoc, _wsAfipParams, Wpf256.bcApplication.Service,
                            Wpf256.bcApplication.AfipTesting, Wpf256.bcApplication._UserLog);
                    }
                    oBrl = null;
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        #region PrintDoc
        public override void PrintDoc()
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                List<EdlDRO.Ventas.rgDocInvoice> objDocs = new List<EdlDRO.Ventas.rgDocInvoice>();
                objDocs.AddRange(objReg.Invoices.Where(x => x.DocID != 0 & !x.Printed));

                BrlDRO.Ventas.brDocFactura oBiz = new BrlDRO.Ventas.brDocFactura();
                List<EdlDRO.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlDRO.Deudores.enDocFactura item in Comprobantes)
                {
                    string[] CopList = Edl256.Helper.GetDocCopiesNames(item.Copies, item.CopDif, 0);
                    string copies = CopList[1].ToString();
                    System.Drawing.Bitmap qrBitmap = Wpf256.ControlsHelper.GenQRBitmap(item.CAECodigoQR);
                    MemoryStream stream = new MemoryStream();
                    qrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                    Byte[] QRCodigo = stream.ToArray();

                    dtParent.AdddtComprobanteRow(
                        item.DocID,
                        copies,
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
                bool GroupCopy = true;
                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtProducts);
                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                PrintReport(new Reports.Deudores.rpDocFactura(), dsSource, dsSort, GroupCopy,
                    objReg.PrinterDoc);
                foreach (EdlDRO.Ventas.rgDocInvoice item in objDocs)
                {
                    foreach (EdlDRO.Ventas.rgDocInvoice itex in objReg.Invoices.Where(x => x.DocID == item.DocID))
                    {
                        itex.Printed = true;
                        break;
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region EndProcess
        public override void EndProcess()
        {
            foreach (EdlDRO.Ventas.rgDocInvoice item in objReg.Invoices)
            {
                foreach (EdlDRO.Ventas.dgDispatchNote iter in objReg.DispatchNotes.Where(x => x.FacID == item.FacID))
                {
                    iter.DocNum = item.DocNum;
                    iter.DocID = item.DocID;
                    break;
                }
            }
            Wpf256.CustomControls.TaskDialog.Show("PROCESO FINALIZADO");
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

