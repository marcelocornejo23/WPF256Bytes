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
        private int SubDiaID = 2;
        public cnDocsPaymentsVarE()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocPaymentsVar def = new EdlERP.Finanzas.cmDocPaymentsVar();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocPaymentsVar();
            _oBrl = new BrlERP.Finanzas.brDocsPaymentsVarE();
            InitializeComponent();
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            dtgExpenses.ItemsSource = obj.Expenses;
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
                Wpf256.InpcHelper.ResetProperties(def);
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
            }
        }
        public override void SetParameters()
        {
            try
            {
                EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    BrlERP.Finanzas.brFincBase oBrl = new BrlERP.Finanzas.brFincBase();
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(obj.CashsBook.Count);
                }
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                obj.ValDateMin = par.ValDateMin;
                obj.ValDateMax = par.ValDateMax;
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
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsPaymentsVarE oBrl = new BrlERP.Finanzas.brDocsPaymentsVarE();
                try
                {
                    oBrl.GetDocsChecP(obj.ChecPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    if (obj.ChecPBook.Count > 0)
                    {
                        obj.ChecPBook.Update(x => x.DocTyp = obj.DocTyp);
                    }
                    oBrl.GetDocsTranP(obj.TranPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(obj.CashsBook.Count);
                    oBrl.GetExpensesDoc(obj.Expenses, obj.DocID, Wpf256.bcApplication._UserLog);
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
                EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
                objDocs.Add(obj);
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
                EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
                obj.SetTotal();
                obj.ExpensesRaise();
                if (obj.Amount == 0)
                {
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                        "NO HA INGRESADO NINGUN VALOR, DESEA CONTINUAR") == MessageBoxResult.No)
                    {
                        RetVal = "NODIALOG";
                    }
                }
                else
                {
                    if (obj.Amount != obj.SumAmountExp)
                        RetVal = "LA SUMA DE LOS VALORES INGRESADOS DEBE SER IGUAL A LA SUMA DE LOS CONCEPTOS IMPUTADOS";
                    else
                    {
                        bool errordate = false;
                        foreach (EdlERP.Finanzas.dgChecPBook item in obj.ChecPBook)
                        {
                            if (item.CheckDate.Year > obj.ValDateMax.Year)
                            {
                                RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (AÑO " + item.CheckDate.Year.ToString() + ")";
                                errordate = true;
                                break;
                            }
                        }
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
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        #region dtgExpenses_DataGridCellValue
        private void dtgExpenses_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            obj.ExpensesRaise();
        }
        #endregion

        #region btnSetDate
        private void btnSetDate_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            foreach (EdlERP.Finanzas.dgChecPBook item in obj.ChecPBook)
            {
                if (item.CheckDate.Year > obj.ValDateMax.Year)
                {
                    item.CheckDate = new DateTime(obj.ValDateMax.Year, item.CheckDate.Month, item.CheckDate.Day);
                }
            }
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
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
        }
    }
}

