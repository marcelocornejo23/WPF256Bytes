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

namespace AppERP
{
    public partial class cnDocsCashTransfers : Wpf256.cnDocs
    {
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        private int SubDiaID = 2;
        public cnDocsCashTransfers()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Finanzas.cmDocCashTransfer def = new EdlERP.Finanzas.cmDocCashTransfer();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocCashTransfer();
            _oBrl = new BrlERP.Finanzas.brDocsCashTransfers();
            InitializeComponent();
            EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1TCTC");
            EdlERP.Finanzas.cmDocCashTransfer def = new EdlERP.Finanzas.cmDocCashTransfer();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "TC";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
                    BrlERP.Finanzas.brFincBase oBrl = new BrlERP.Finanzas.brFincBase();
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmCash oCash = (EdlERP.cmCash)oEntity;
            EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
            obj.Entity = oCash;
            if (oCash.Name != null)
            {
                obj.AccDeuID = oCash.AccountID;
                obj.AccDeuName = oCash.AccountName;
                obj.CashName = oCash.Name;
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCash oEntity)
        {

            EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
            obj.CashID = oEntity.CashID;
            obj.CashName = oEntity.Name;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsCashTransfers oBrl = new BrlERP.Finanzas.brDocsCashTransfers();
                try
                {
                    oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsChecP(obj.ChecPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranP(obj.TranPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    obj.SetTotal();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.DocTyp);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally
                {
                    oBrE = null;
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
                Reports.Deudores.dsComRecibo.dtValoresDataTable dtValores = new Reports.Deudores.dsComRecibo.dtValoresDataTable();
                Reports.Deudores.dsComRecibo.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComRecibo.dtComprobanteDataTable();

                List<EdlERP.Finanzas.cmDocCashTransfer> objDocs = new List<EdlERP.Finanzas.cmDocCashTransfer>();
                EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
                objDocs.Add(obj);
                BrlERP.Finanzas.brDocTransfCaja oBiz = new BrlERP.Finanzas.brDocTransfCaja();
                List<EdlERP.Finanzas.enDocDeposito> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Finanzas.enDocDeposito item in Comprobantes)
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
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.ProvisorioNumero,
                        item.ProvisorioFecha,
                        item.FechaEmision,
                        item.EntidadCodigo,
                        item.EntidadCondicionIva,
                        item.EntidadCuit,
                        item.EntidadRazonSocial,
                        item.EntidadDomicilio,
                        item.EntidadLocalidad,
                        item.EntidadProvincia,
                        item.EntidadCodigoPostal,
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.TotalValores,
                        0,
                        item.TotalEfectivo,
                        0,
                        0,
                        0,
                        item.TotalDepositado,
                        0,
                        item.Anulado);
                    foreach (EdlERP.Finanzas.enDepositoValores val in item.Valores)
                    {
                        dtValores.AdddtValoresRow(
                            val.DocID,
                            val.Tipo,
                            val.Descripcion,
                            val.Numero,
                            val.Fecha,
                            val.Importe);
                    }
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtValores);

                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteDeposito"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, obj.DocNum, dsSource,
                    dsSort, obj.PrnDocCopie.ToString(), true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
                obj.SetTotal();
                if (obj.Amount == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        public override void Debug()
        {
            EdlERP.Finanzas.cmDocCashTransfer obj = (EdlERP.Finanzas.cmDocCashTransfer)_oEntContext;
        }
    }
}

