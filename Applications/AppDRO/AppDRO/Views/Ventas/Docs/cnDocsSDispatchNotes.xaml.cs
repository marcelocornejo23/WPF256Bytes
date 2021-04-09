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
    public partial class cnDocsSDispatchNotes : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocDispatchNote objDoc;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private bool SelItem;
        public cnDocsSDispatchNotes()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDispatchNote def = new EdlDRO.Ventas.cmDocDispatchNote();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocDispatchNote();
            _oBrl = new BrlDRO.Ventas.brDocsDispatchNotes();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDispatchNote)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1RV");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            bool SelItem = false;
            FacTipoID.UpdList(objDoc.CustomerID, true, SelItem);
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FacTipoID.oEntity.AccAcrID != null)
            {
                objDoc.TemplateID = FacTipoID.oEntity.TemplateID;
                switch (objDoc.FacTypeID)
                {
                    case 1:
                        Template.BarTitle = "    G E N E R A L";
                        Template.CntMain = "AppDRO.cnTemISGeneral,AppDRO";
                        Template.CntChild = "AppDRO.cnTemESGeneral,AppDRO";
                        break;
                    case 2:
                        Template.BarTitle = "    P R E S U P U E S T O";
                        Template.CntMain = "AppDRO.cnTemISBudgets,AppDRO";
                        Template.CntChild = "AppDRO.cnTemESBudgets,AppDRO";
                        break;
                    case 3:
                        Template.BarTitle = "    L I C I T A C I O N";
                        Template.CntMain = "AppDRO.cnTemISTenders,AppDRO";
                        Template.CntChild = "AppDRO.cnTemOSTenders,AppDRO";
                        break;
                }
                Template.Setup();
            }
            if (String.IsNullOrEmpty(objDoc.FacTipoID))
            {
                objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
            }
        }
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, SelItem);
                BrlDRO.Ventas.brDocsDispatchNotes oBrl = new BrlDRO.Ventas.brDocsDispatchNotes();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    if (String.IsNullOrEmpty(objDoc.StdID))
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
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
            }
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            objDoc.IvaTaxID = par.IvaTaxIDSal;
            objDoc.Taxes = _Taxes;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Ventas.dsComRemito.dtProductoDataTable dtProducts = new Reports.Ventas.dsComRemito.dtProductoDataTable();
                Reports.Ventas.dsComRemito.dtComprobanteDataTable dtParent = new Reports.Ventas.dsComRemito.dtComprobanteDataTable();

                List<EdlDRO.Ventas.cmDocDispatchNote> objDocs = new List<EdlDRO.Ventas.cmDocDispatchNote>();
                objDocs.Add(objDoc);
                BrlDRO.Ventas.brDocRemito oBiz = new BrlDRO.Ventas.brDocRemito();
                List<EdlDRO.Ventas.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                //foreach (EdlDRO.Ventas.enDocRemito item in Comprobantes)
                //{
                //    dtParent.AdddtComprobanteRow(
                //        item.DocID,
                //        item.EmpresaRazonSocial,
                //        item.EmpresaNombreFantasia,
                //        item.EmpresaDomicilio,
                //        item.EmpresaLocalidad,
                //        item.EmpresaProvincia,
                //        item.EmpresaCodigoPostal,
                //        item.EmpresaCondicionIva,
                //        item.EmpresaCUIT,
                //        item.EmpresaGLN,
                //        item.EmpresaCondicionIngresosBrutos,
                //        item.EmpresaInscripcionIngresosBrutos,
                //        item.EmpresaFechaInicioActividades,
                //        item.EmpresaLogoCabecera,
                //        item.EmpresaLogoDetalle,
                //        item.ComprobanteConcepto,
                //        item.ComprobanteCopia,
                //        item.ComprobanteLetra,
                //        item.ComprobanteCodigo,
                //        item.Comprobante,
                //        item.ComprobantePuntoVenta,
                //        item.ComprobanteNumero,
                //        item.ComprobanteCodigoBarras,
                //        item.FechaEmision,
                //        item.FechaVencimiento,
                //        item.CondicionVenta,
                //        item.PlazoVencimiento,
                //        item.FormaPago,
                //        item.PlazoValores,
                //        item.FechaPeriodoDesde,
                //        item.FechaPeriodoHasta,
                //        item.ClienteCodigo,
                //        item.ClienteCondicionIva,
                //        item.ClienteCuit,
                //        item.ClienteGln,
                //        item.ClienteRazonSocial,
                //        item.ClienteDomicilio,
                //        item.ClienteLocalidad,
                //        item.ClienteProvincia,
                //        item.ClienteCodigoPostal,
                //        item.ObservacionesCabecera,
                //        item.ObservacionesPie,
                //        item.SubTotalDetalle,
                //        item.DescuentoFinanciero,
                //        item.DescuentoFinancieroImporte,
                //        item.DescuentoFinancieroLeyenda,
                //        item.DescuentoImporte1,
                //        item.DescuentoImporte2,
                //        item.DescuentoGeneral,
                //        item.DescuentoGeneralImporte,
                //        item.SubTotal,
                //        item.IvaTasa1,
                //        item.IvaImporte1,
                //        item.IvaTasa2,
                //        item.IvaImporte2,
                //        item.PercepcionIva,
                //        item.PercepcionIngresosBrutos,
                //        item.PercepcionMunicipal,
                //        item.OtrosTributos,
                //        item.Total,
                //        item.CAE,
                //        item.CAEFechaVencimiento,
                //        item.CAECodificado,
                //        item.CAECodigoBarras,
                //        item.DetalleTipo,
                //        item.ObsAdicionales1,
                //        item.ObsAdicionales2,
                //        item.ObsAdicionales3,
                //        item.ObsAdicionales4,
                //        item.ObsAdicionales5,
                //        item.ObsAdicionales6,
                //        item.Anulado,
                //        item.Remito);
                //    foreach (EdlDRO.Ventas.enRemitoDesProd det in item.Productos)
                //    {
                //        dtProducts.AdddtProductoRow(
                //            det.DocID,
                //            det.DisID,
                //            det.RemDate,
                //            det.RemPto,
                //            det.RemNum,
                //            det.Item,
                //            det.ProductID,
                //            det.Producto,
                //            det.Laboratorio,
                //            det.Obs,
                //            det.Lote,
                //            det.Vto,
                //            det.PrecioBase,
                //            det.Dto1,
                //            det.Dto2,
                //            det.PrecioUnitario,
                //            det.Cantidad,
                //            det.Total);
                //    }
                //}
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtProducts);

                string ReporteRemito = System.Configuration.ConfigurationManager.AppSettings["ReporteRemito"];
                Type type = Type.GetType(ReporteRemito);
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
        public override void Debug()
        {
        }
    }
}

