using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using CrystalDecisions.CrystalReports.Engine;
using Edl256;
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsSInvProds : Wpf256.cnDocs
    {
        private EdlDRO.Deudores.cmDocInvProd objDoc;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        public cnDocsSInvProds()
        {
            _IsCnDocs = true;
            EdlDRO.Deudores.cmDocInvProd def = new EdlDRO.Deudores.cmDocInvProd();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Deudores.cmDocInvProd();
            _oBrl = new BrlDRO.Ventas.brDocsInvProds();
            InitializeComponent();
            objDoc = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            dtgParent.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                ParEntity(oCustomer);
            }
            else
            {
                FacTipoID.UpdList(objDoc.CustomerID, true, false);
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            if (oEntity.Name != null)
            {
                objDoc.CustomerID = oEntity.CustomerID;
                objDoc.CustomerName = oEntity.Name;
                objDoc.CustPayID = oEntity.CustPayID == 0 ? oEntity.CustomerID : oEntity.CustPayID;
                objDoc.AccDeuID = oEntity.AccDeuID;
                objDoc.AccDeuName = oEntity.AccDeuName;
                objDoc.AccAcrID = oEntity.AccAcrID;
                objDoc.AccAcrName = oEntity.AccAcrName;
                objDoc.Note = oEntity.NoteInv;
                objDoc.Cuit = oEntity.Cuit;
                objDoc.IvaID = oEntity.IvaID;
                objDoc.Address = oEntity.Address;
                objDoc.CityName = oEntity.CityName;
                objDoc.PostalCode = oEntity.PostalCode;
                objDoc.ProvinceName = oEntity.ProvinceName;
                objDoc.IvaName = oEntity.IvaName;

                //REVISAR
                //objDoc.PayTypeID = oEntity.PayTypeID;
                //objDoc.PayMethID = oEntity.PayMethID;
                //objDoc.DaysVal = oEntity.DaysVal;
                //objDoc.DaysDue = oEntity.DaysDue;
                //objDoc.DiscDue = oEntity.DiscDue;
                //objDoc.DaysFin = oEntity.DaysFin;
                //objDoc.DiscFin = oEntity.DiscFin;
                //objDoc.DueDate = objDoc.DocDate.AddDays(oEntity.DaysDue);
                //objDoc.FinDate = objDoc.DocDate.AddDays(oEntity.DaysFin == 0 ? oEntity.DaysDue : oEntity.DaysFin);
                //objDoc.DiscountG = oEntity.DiscountG;
                //objDoc.PayTypeName = oEntity.PayTypeName;
                //objDoc.PayMethName = oEntity.PayMethName;
                //objDoc.FDiscount = (bool)oEntity.FDiscount;
                _CustIvaID = oEntity.IvaID;
            }
            else
            {
                objDoc.InvTypeID = 0;
                objDoc.FacTypeID = 0;
                objDoc.PayTypeID = 0;
            }
            FacTipoID.UpdList(objDoc.CustomerID, true, true);
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
            }
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            objDoc.IvaTaxID = par.IvaTaxIDSal;
            objDoc.Taxes = _Taxes;
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.AccAcrID = FacTipoID.oEntity.AccAcrID;
                objDoc.AccAcrName = FacTipoID.oEntity.AccAcrName;
                objDoc.AccDeuID = FacTipoID.oEntity.AccDeuID;
                objDoc.AccDeuName = FacTipoID.oEntity.AccDeuName;
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (_IvaTasas.Count > 0)
            {
                //objDoc.IvaTaxID = par.IvaTaxIDSal;
                //objDoc.Taxes = _Taxes;
                for (int i = 0; i < objDoc.Detail.Count; i++)
                {
                    if (_IvaTasaID != 0)
                    {
                        if (objDoc.Detail[i].IvaTasaID == 0)
                            objDoc.Detail[i].IvaTasaID = _IvaTasaID;
                        objDoc.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
                        objDoc.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
                        objDoc.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.Name).Single();
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                objDoc.IvaTaxID = par.IvaTaxIDPur;
                BrlDRO.Ventas.brDocsInvProds oBrl = new BrlDRO.Ventas.brDocsInvProds();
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

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                List<EdlDRO.Deudores.cmDocInvProd> objDocs = new List<EdlDRO.Deudores.cmDocInvProd>();
                objDocs.Add(objDoc);
                BrlDRO.Deudores.brFactProd oBiz = new BrlDRO.Deudores.brFactProd();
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
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string Remito = "";
            if (dtgParent.SelectedIndex > -1)
            {
                if (objDoc.Detail.Count>0 && objDoc.Detail[dtgParent.SelectedIndex].RemNum != 0)
                {
                    Remito = Wpf256.BaseHelper.StrZero(objDoc.Detail[dtgParent.SelectedIndex].RemPto, 2) + "-" +
                        Wpf256.BaseHelper.StrZero(objDoc.Detail[dtgParent.SelectedIndex].RemNum, 8) + " " +
                        objDoc.Detail[dtgParent.SelectedIndex].RemDate.ToShortDateString();
                }
            }
            objDoc.Remito = Remito;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

