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
    public partial class cnDocsDeposits : Wpf256.cnDocs
    {
        private EdlERP.Finanzas.cmDocDeposits objDoc;
        private int SubDiaID = 2;
        public cnDocsDeposits()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocDeposits def = new EdlERP.Finanzas.cmDocDeposits();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocDeposits();
            _oBrl = new BrlERP.Finanzas.brDocsDeposits();
            InitializeComponent();
            objDoc = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1DPDP");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Finanzas.cmDocDeposits def = new EdlERP.Finanzas.cmDocDeposits();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Edl256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.ValDateMin = par.ValDateMin;
            def.ValDateMax = par.ValDateMax;
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.DateIni = new DateTime(2001, 01, 01);
                objDoc.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
                if (objDoc.DocDate < par.ValDateMin)
                {
                    objDoc.ValDateMin = objDoc.DocDate;
                }
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    BrlERP.Finanzas.brFincBase oBrl = new BrlERP.Finanzas.brFincBase();
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                }
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                objDoc.ValDateMin = par.ValDateMin;
                objDoc.ValDateMax = par.ValDateMax;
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
            objDoc.Entity = oBankAccount;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (oBankAccount.Name != null)
            {
                objDoc.AccDeuID = oBankAccount.AccPCreID;
                objDoc.AccDeuName = oBankAccount.AccPCreName;
                objDoc.BankName = oBankAccount.Name;
                objDoc.CurrencyID = oBankAccount.CurrencyID;
                objDoc.BankAccount = oBankAccount.BankAccount;
                objDoc.BTypeName = oBankAccount.BTypeName;
                objDoc.CBU = oBankAccount.CBU;
                objDoc.Currency = oBankAccount.Currency;
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmBankAccount oEntity)
        {
            objDoc.BankID = oEntity.BankID;
            objDoc.BankName = oEntity.Name;
            objDoc.BankAccount = oEntity.BankAccount;
            objDoc.BankAccount = oEntity.BankAccount;
            objDoc.BTypeName = oEntity.BTypeName;
            objDoc.CBU = oEntity.CBU;
            objDoc.Currency = oEntity.Currency;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlERP.Finanzas.brDocsDeposits oBrl = new BrlERP.Finanzas.brDocsDeposits();
                try
                {
                    oBrl.GetDocsChecT(objDoc.ChecTBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsChecP(objDoc.ChecPBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                    objDoc.SetTotal();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.DocTyp);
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

                List<EdlERP.Finanzas.cmDocDeposits> objDocs = new List<EdlERP.Finanzas.cmDocDeposits>();
                objDocs.Add(objDoc);
                BrlERP.Finanzas.brDocDeposito oBiz = new BrlERP.Finanzas.brDocDeposito();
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
                        item.Valores.Count(),
                        item.TotalDepositado,
                        0,
                        "Efectivo:",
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
                FormRep.BuildReport(Report, objDoc.DocNum, dsSource,
                    dsSort, objDoc.PrnDocCopie, true);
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
                objDoc.SetTotal();
                if (objDoc.Amount == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 20)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                objDoc.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlERP.Finanzas.brDocsDeposits oBrl = new BrlERP.Finanzas.brDocsDeposits();
            try
            {
                oBrl.GetCheckTPen(objDoc.ChecTBook, objDoc.CurrencyID,
                    objDoc.DateIni, objDoc.DateEnd, Wpf256.bcApplication._UserLog);
                EntityID.SetCtrEnabled(false);
                DateIni.IsEnabled = false;
                DateEnd.IsEnabled = false;
                btnSearch.IsEnabled = false;
                foreach (Wpf256.CustomControls.ceDataGrid dtg in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcDataGrid>(CheckT))
                {
                    dtg.IsReadOnly = true;
                    dtg.IsCanUserDeleteRows = true;
                    dtg.SelectedIndex = 0;
                }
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

