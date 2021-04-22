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
    public partial class cnDocsDestructions : Wpf256.cnDocs
    {
        private EdlDRO.cmDocDestruction objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private bool SelItem;
        public cnDocsDestructions()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocDestruction def = new EdlDRO.cmDocDestruction();
            Edl256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocDestruction();
            _oBrl = new BrlDRO.brDocsDestructions();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocDestruction)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DE");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.cmDocDestruction def = new EdlDRO.cmDocDestruction();
                Edl256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true, SelItem);
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, SelItem);
                BrlDRO.brDocsDestructions oBrl = new BrlDRO.brDocsDestructions();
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

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Ventas.dsComRemito.dtProductoDataTable dtProducts = new Reports.Ventas.dsComRemito.dtProductoDataTable();
                Reports.Ventas.dsComRemito.dtComprobanteDataTable dtParent = new Reports.Ventas.dsComRemito.dtComprobanteDataTable();
                List<EdlDRO.cmDocDestruction> objDocs = new List<EdlDRO.cmDocDestruction>();
                objDocs.Add(objDoc);
                BrlDRO.brDocDestruccion oBiz = new BrlDRO.brDocDestruccion();
                List<EdlDRO.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlDRO.enDocRemito item in Comprobantes)
                {
                    dtParent.AdddtComprobanteRow(
                        item.DocID, "",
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

                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteRemito"];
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
        public override void Debug()
        {
        }
    }
}

