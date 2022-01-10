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
    public partial class cnDocsPaymentsVarE : Wpf256.cnDocs
    {
        private EdlERP.Finanzas.cmDocPaymentsVar objDoc;
        private int SubDiaID = 2;
        public cnDocsPaymentsVarE()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocPaymentsVar def = new EdlERP.Finanzas.cmDocPaymentsVar();
            Edl256.InpcHelper.ResetProperties(def);
            def.DocTyp = "PG";
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocPaymentsVar();
            _oBrl = new BrlERP.Finanzas.brDocsPaymentsVarE();
            InitializeComponent();
            objDoc = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            dtgExpenses.ItemsSource = objDoc.Expenses;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1PGPG");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Finanzas.cmDocPaymentsVar def = new EdlERP.Finanzas.cmDocPaymentsVar();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Edl256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
            }
            def.DocTyp = "PG";
            def.DocLet = "X";
            def.ValDateMin = par.ValDateMin;
            def.ValDateMax = par.ValDateMax;
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                btnSetDate.IsEnabled = true;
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
                btnSetDate.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlERP.Finanzas.brDocsPaymentsVarE oBrl = new BrlERP.Finanzas.brDocsPaymentsVarE();
                try
                {
                    oBrl.GetDocsChecP(objDoc.ChecPBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    if (objDoc.ChecPBook.Count > 0)
                    {
                        objDoc.ChecPBook.Update(x => x.DocTyp = objDoc.DocTyp);
                    }
                    oBrl.GetDocsTranP(objDoc.TranPBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                    oBrl.GetExpensesDoc(objDoc.Expenses, objDoc.DocID, Wpf256.bcApplication._UserLog);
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
                Reports.Deudores.dsComRecibo.dtCuentasDataTable dtCuentas = new Reports.Deudores.dsComRecibo.dtCuentasDataTable();
                Reports.Deudores.dsComRecibo.dtValoresDataTable dtValores = new Reports.Deudores.dsComRecibo.dtValoresDataTable();
                Reports.Deudores.dsComRecibo.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComRecibo.dtComprobanteDataTable();

                List<EdlERP.Finanzas.cmDocPaymentsVar> objDocs = new List<EdlERP.Finanzas.cmDocPaymentsVar>();
                objDocs.Add(objDoc);
                BrlERP.Finanzas.brDocOrdPago oBiz = new BrlERP.Finanzas.brDocOrdPago();
                List<EdlERP.Finanzas.enDocOrdPago> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Finanzas.enDocOrdPago item in Comprobantes)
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
                        item.TotalAjuste,
                        item.TotalEfectivo,
                        0,
                        0,
                        0,
                        item.TotalPagado,
                        item.TotalCancelado,
                        item.CajaEfectivo,
                        item.Anulado);
                    foreach (EdlERP.Finanzas.enOrdPagoCuentas cta in item.Cuentas)
                    {
                        dtCuentas.AdddtCuentasRow(
                            cta.DocID,
                            cta.Descripcion,
                            cta.Importe);
                    }
                    foreach (EdlERP.Finanzas.enOrdPagoValores val in item.Valores)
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
                dsSource.Tables.Add(dtCuentas);
                dsSource.Tables.Add(dtValores);

                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteOrdPago"];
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
                objDoc.ExpensesRaise();
                if (objDoc.Amount == 0)
                {
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                        "NO HA INGRESADO NINGUN VALOR, DESEA CONTINUAR") == MessageBoxResult.No)
                    {
                        RetVal = "NODIALOG";
                    }
                }
                else
                {
                    if (objDoc.Amount != objDoc.SumAmountExp)
                        RetVal = "LA SUMA DE LOS VALORES INGRESADOS DEBE SER IGUAL A LA SUMA DE LOS CONCEPTOS IMPUTADOS";
                    else
                    {
                        bool errordate = false;
                        foreach (EdlERP.Finanzas.dgChecPBook item in objDoc.ChecPBook)
                        {
                            if (item.CheckDate > objDoc.ValDateMax || item.CheckDate < objDoc.ValDateMin)
                            {
                                RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (" + item.CheckDate.ToShortDateString() + ")";
                                errordate = true;
                                break;
                            }
                        }
                        foreach (EdlERP.Finanzas.dgTranPBook item in objDoc.TranPBook)
                        {
                            if (item.DocDate > objDoc.ValDateMax || item.DocDate < objDoc.ValDateMin)
                            {
                                RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (" + item.DocDate.ToShortDateString() + ")";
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

        #region dtgExpenses_DataGridCellValue
        private void dtgExpenses_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            objDoc.ExpensesRaise();
        }
        #endregion

        #region btnSetDate
        private void btnSetDate_Click(object sender, RoutedEventArgs e)
        {
            foreach (EdlERP.Finanzas.dgChecPBook item in objDoc.ChecPBook)
            {
                if (item.CheckDate > objDoc.ValDateMax)
                {
                    item.CheckDate = new DateTime(objDoc.ValDateMax.Year, item.CheckDate.Month, item.CheckDate.Day);
                }
                else
                {
                    if (item.CheckDate < objDoc.ValDateMin)
                    {
                        item.CheckDate = new DateTime(objDoc.ValDateMin.Year, item.CheckDate.Month, item.CheckDate.Day);
                    }
                }
            }
            foreach (EdlERP.Finanzas.dgTranPBook item in objDoc.TranPBook)
            {
                if (item.DocDate > objDoc.ValDateMax)
                {
                    item.DocDate = new DateTime(objDoc.ValDateMax.Year, item.DocDate.Month, item.DocDate.Day);
                }
                else
                {
                    if (item.DocDate < objDoc.ValDateMin)
                    {
                        item.DocDate = new DateTime(objDoc.ValDateMin.Year, item.DocDate.Month, item.DocDate.Day);
                    }
                }
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

