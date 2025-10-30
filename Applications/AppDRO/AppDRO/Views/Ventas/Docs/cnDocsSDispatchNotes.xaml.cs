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
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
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
            try
            {
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1RV");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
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
            bool SelItem = false;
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
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true, true);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, SelItem);
                BrlDRO.Ventas.brDocsDispatchNotes oBrl = new BrlDRO.Ventas.brDocsDispatchNotes();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    if (String.IsNullOrEmpty(objDoc.StdID.Trim()))
                    {
                        UpdateTaxes();
                        objDoc.GetTotal();
                    }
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

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            if (objDoc.Detail.Count > 1)
            {
                if (objDoc.Detail[0].Item == 0)
                {
                    objDoc.ItemsList();
                }
            }
            string dsSort = "ComprobanteNumero ASC";
            Reports.Ventas.dsComRemito.dtProductoDataTable dtProducts = new Reports.Ventas.dsComRemito.dtProductoDataTable();
            Reports.Ventas.dsComRemito.dtComprobanteDataTable dtParent = new Reports.Ventas.dsComRemito.dtComprobanteDataTable();
            List<EdlDRO.Ventas.rgDocDispatchNote> objDocs = new List<EdlDRO.Ventas.rgDocDispatchNote>();
            objDocs.Add(objDoc);
            BrlDRO.Ventas.brDocRemito oBiz = new BrlDRO.Ventas.brDocRemito();
            //SE DEBERIA HACER DOS REPORTES, EL REMITO CON LAS SERIES Y PACK Y UNA HOJA CON LAS SERIES (MAS DE UNA POR RENGLON//
            //List<EdlDRO.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs);  //imprime pack sin detallar series
            List<EdlDRO.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs, Wpf256.bcApplication._UserLog); //imprime series sin detallar pack

            #region DataTables
            foreach (EdlDRO.enDocRemito item in Comprobantes)
            {
                string copies = "";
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
                    item.ComprobanteCopia,
                    item.ComprobanteLetra,
                    item.ComprobanteCodigo,
                    item.Comprobante,
                    item.ComprobantePuntoVenta,
                    item.ComprobanteNumero,
                    item.ComprobanteCodigoBarras,
                    item.FechaEmision,
                    item.AgenteCodigo,
                    item.Agente,
                    item.AgenteGln,
                    item.AgenteDomicilio,
                    item.AgenteLocalidad,
                    item.AgenteProvincia,
                    item.AgenteCodigoPostal,
                    item.EntidadCodigo,
                    item.EntidadCuit,
                    item.Entidad,
                    item.EntidadLocalidad,
                    item.EntidadProvincia,
                    item.EntidadTipo,
                    item.Transporte,
                    item.Productos.Sum(x => x.Cantidad),
                    item.ObservacionesCabecera,
                    item.ObservacionesPie,
                    item.CAE,
                    item.CAEFechaVencimiento,
                    item.CAECodificado,
                    item.CAECodigoBarras,
                    item.DetalleTipo,
                    item.ObsAdicionales1,
                    item.ObsAdicionales2,
                    item.ObsAdicionales3,
                    item.Anulado);
                foreach (EdlDRO.enRemitoDesProd det in item.Productos.OrderBy(x => x.Item))
                {
                    dtProducts.AdddtProductoRow(
                        det.DocID,
                        det.Item,
                        det.ProductID,
                        det.Producto,
                        det.Laboratorio,
                        det.Obs,
                        det.Lote,
                        det.Vto,
                        det.Cantidad,
                        det.Serie);
                }
            }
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
        #endregion

        #region ValidDelete
        public override string ValidDelete()
        {
            string RetVal = "";
            if (objDoc.StdID != "A")
                return "PARA ELIMINAR EL REMITO PREVIAMENTE TIENE QUE ESTAR ANULADO";
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

