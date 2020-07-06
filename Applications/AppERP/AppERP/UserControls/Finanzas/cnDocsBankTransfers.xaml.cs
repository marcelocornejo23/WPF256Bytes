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
    public partial class cnDocsBankTransfers : Wpf256.cnDocs
    {
        private int SubDiaID = 2;
        public cnDocsBankTransfers()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocBankTransfer def = new EdlERP.Finanzas.cmDocBankTransfer();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocBankTransfer();
            _oBrl = new BrlERP.Finanzas.brDocsBankTransfers();
            InitializeComponent();
            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1TBTB");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Finanzas.cmDocBankTransfer def = new EdlERP.Finanzas.cmDocBankTransfer();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "TB";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                btnSetDate.IsEnabled = true;
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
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
            EdlERP.cmBankAccount oBankAccount = (EdlERP.cmBankAccount)oEntity;
            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
            obj.Entity = oBankAccount;
            if (oBankAccount.Name != null)
            {
                obj.AccDeuID = oBankAccount.AccPCreID;
                obj.AccDeuName = oBankAccount.AccPCreName;
                obj.BankName = oBankAccount.Name;
                obj.BankAccount = oBankAccount.BankAccount;
                obj.BTypeName = oBankAccount.BTypeName;
                obj.CBU = oBankAccount.CBU;
                obj.Currency = oBankAccount.Currency;
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                obj.ValDateMin = par.ValDateMin;
                obj.ValDateMax = par.ValDateMax;
                btnSetDate.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmBankAccount oEntity)
        {

            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
            obj.BankID = oEntity.BankID;
            obj.BankName = oEntity.Name;
            obj.BankAccount = oEntity.BankAccount;
            obj.BTypeName = oEntity.BTypeName;
            obj.CBU = oEntity.CBU;
            obj.Currency = oEntity.Currency;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsBankTransfers oBrl = new BrlERP.Finanzas.brDocsBankTransfers();
                try
                {
                    oBrl.GetDocsTranP(obj.TranPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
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

                List<EdlERP.Finanzas.cmDocBankTransfer> objDocs = new List<EdlERP.Finanzas.cmDocBankTransfer>();
                EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
                objDocs.Add(obj);
                BrlERP.Finanzas.brDocTransfBanco oBiz = new BrlERP.Finanzas.brDocTransfBanco();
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
                        item.CajaEfectivo,
                        item.Anulado);
                    foreach (EdlERP.Finanzas.enDepositoValores val in item.Valores)
                    {
                        dtValores.AdddtValoresRow(
                            val.DocID,
                            val.Item,
                            val.Tipo,
                            val.Descripcion,
                            val.Numero,
                            val.Fecha,
                            val.Importe,
                            val.Importe > 0 ? "" : "ANULADO");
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
                    dsSort, obj.PrnDocCopie, true);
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
                EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
                obj.SetTotal();
                if (obj.Amount == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
                else
                {
                    bool errordate = false;
                    foreach (EdlERP.Finanzas.dgTranPBook item in obj.TranPBook)
                    {
                        if (item.DocDate.Year > obj.ValDateMax.Year)
                        {
                            RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (AÑO " + item.DocDate.Year.ToString() + ")";
                            errordate = true;
                            break;
                        }
                    }
                    if (errordate)
                    {
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(RetVal + " , DESEA CONTINUAR") == MessageBoxResult.No)
                            RetVal = "NODIALOG";
                        else RetVal = "";
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region btnSetDate
        private void btnSetDate_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
            foreach (EdlERP.Finanzas.dgTranPBook item in obj.TranPBook)
            {
                if (item.DocDate.Year != obj.ValDateMax.Year)
                {
                    item.DocDate = new DateTime(obj.ValDateMax.Year, item.DocDate.Month, item.DocDate.Day);
                }
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Finanzas.cmDocBankTransfer obj = (EdlERP.Finanzas.cmDocBankTransfer)_oEntContext;
        }
    }
}

