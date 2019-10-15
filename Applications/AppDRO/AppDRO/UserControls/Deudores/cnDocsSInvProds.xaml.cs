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
    public partial class cnDocsSInvProds : Wpf256.cnDocs
    {
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        public cnDocsSInvProds()
        {
            _IsCnDocs = true;
            EdlDRO.Deudores.cmDocInvProd def = new EdlDRO.Deudores.cmDocInvProd();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Deudores.cmDocInvProd();
            _oBrl = new BrlDRO.Ventas.brDocsInvProds();
            InitializeComponent();
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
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
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            obj.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                ParEntity(oCustomer);
            }
            else
            {
                FacTipoID.UpdList(obj.CustomerID, true, false);
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            if (oEntity.Name != null)
            {
                obj.CustomerID = oEntity.CustomerID;
                obj.CustomerName = oEntity.Name;
                obj.CustPayID = oEntity.CustomerID;
                obj.AccDeuID = oEntity.AccDeuID;
                obj.AccDeuName = oEntity.AccDeuName;
                obj.AccAcrID = oEntity.AccAcrID;
                obj.AccAcrName = oEntity.AccAcrName;
                obj.Note = oEntity.NoteInv;
                obj.Cuit = oEntity.Cuit;
                obj.IvaID = oEntity.IvaID;
                obj.Address = oEntity.Address;
                obj.CityName = oEntity.CityName;
                obj.PostalCode = oEntity.PostalCode;
                obj.ProvinceName = oEntity.ProvinceName;
                obj.IvaName = oEntity.IvaName;

                //REVISAR
                //obj.PayTypeID = oEntity.PayTypeID;
                //obj.PayMethID = oEntity.PayMethID;
                //obj.DaysVal = oEntity.DaysVal;
                //obj.DaysExp = oEntity.DaysExp;
                //obj.DiscExp = oEntity.DiscExp;
                //obj.DaysFin = oEntity.DaysFin;
                //obj.DiscFin = oEntity.DiscFin;
                //obj.ExpDate = obj.DocDate.AddDays(oEntity.DaysExp);
                //obj.FinDate = obj.DocDate.AddDays(oEntity.DaysFin == 0 ? oEntity.DaysExp : oEntity.DaysFin);
                //obj.DiscountG = oEntity.DiscountG;
                //obj.PayTypeName = oEntity.PayTypeName;
                //obj.PayMethName = oEntity.PayMethName;
                //obj.FDiscount = (bool)oEntity.FDiscount;
                _CustIvaID = oEntity.IvaID;
            }
            else
            {
                obj.InvTypeID = 0;
                obj.FacTypeID = 0;
                obj.PayTypeID = 0;
            }
            FacTipoID.UpdList(obj.CustomerID, true, true);
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
                if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                {
                    //InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    //PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    //PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                }
                else
                {
                    if (String.IsNullOrEmpty(obj.FacTipoID))
                    {
                        obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                    }
                }
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.ItemsList();
            }
            if (_IvaTasas.Count > 0)
            {
                obj.IvaTaxID = par.IvaTaxIDSal;
                obj.Taxes = _Taxes;
                int Item = 0;
                for (int i = 0; i < obj.Detail.Count; i++)
                {
                    Item++;
                    obj.Detail[i].Item = Item;
                    if (_IvaTasaID != 0)
                    {
                        if (obj.Detail[i].IvaTasaID == 0)
                            obj.Detail[i].IvaTasaID = _IvaTasaID;
                        obj.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
                        obj.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
                        obj.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Name).Single();
                    }
                }
            }
        }
        #endregion

        #region dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Deudores.cmDocInvProd objDoc = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            objDoc.Detail.RemoveAt(dtgParent.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            if (obj.DocID != 0)
            {
                obj.IvaTaxID = par.IvaTaxIDPur;
                BrlDRO.Ventas.brDocsInvProds oBrl = new BrlDRO.Ventas.brDocsInvProds();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                    string Remito = "";
                    if (obj.Detail.Count > 0)
                    {
                        if (obj.Detail[0].RemNum != 0)
                        {
                            Remito = Wpf256.BaseHelper.StrZero(obj.Detail[0].RemPto, 2) + "-" +
                                Wpf256.BaseHelper.StrZero(obj.Detail[0].RemNum, 8) + " " +
                                obj.Detail[0].RemDate.ToShortDateString();
                        }
                    }
                    obj.Remito = Remito;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.Doc);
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
                EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
                objDocs.Add(obj);
                BrlDRO.Deudores.brFactProd oBiz = new BrlDRO.Deudores.brFactProd();
                List<EdlDRO.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlDRO.Deudores.enDocFactura item in Comprobantes)
                {
                    dtParent.AdddtComprobanteRow(
                        item.DocID,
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

                string ReporteFactura = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, obj.DocNum, dsSource,
                    dsSort, obj.PrnDocCopie, true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
        }

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EdlDRO.Deudores.cmDocInvProd obj = (EdlDRO.Deudores.cmDocInvProd)_oEntContext;
            string Remito = "";
            if (dtgParent.SelectedIndex > -1)
            {
                if (obj.Detail[dtgParent.SelectedIndex].RemNum != 0)
                {
                    Remito = Wpf256.BaseHelper.StrZero(obj.Detail[dtgParent.SelectedIndex].RemPto, 2) + "-" +
                        Wpf256.BaseHelper.StrZero(obj.Detail[dtgParent.SelectedIndex].RemNum, 8) + " " +
                        obj.Detail[dtgParent.SelectedIndex].RemDate.ToShortDateString();
                }
            }
            obj.Remito = Remito;
        }
        #endregion
    }
}

