using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class cnDocsPPayments : Wpf256.cnDocs
    {
        private EdlERP.Acreedores.cmDocPayments objDoc;
        private int SubDiaID = 2;
        public cnDocsPPayments()
        {
            _IsCnDocs = true;
            _IsPrintOtherDocs = true;
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocPayments();
            _oBrl = new BrlERP.Acreedores.brDocsPayments();
            InitializeComponent();
            objDoc = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            dtgInvoices.ItemsSource = objDoc.Invoices;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1OPOP");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Edl256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            _oDefContext = def;
            _oNewContext = def;
            objDoc.EnabledRetGanancias = System.Configuration.ConfigurationManager.AppSettings["RetGanancias"] == "true";
            objDoc.EnabledRetIngBrutos = System.Configuration.ConfigurationManager.AppSettings["RetIngBrutos"] == "true";
            objDoc.DocPtoRetGcia = 1;
            objDoc.DocPtoRetIngB = 1;
            objDoc.DateIni = new DateTime(2001, 01, 01);
            objDoc.DateEnd = new DateTime(2001, 01, 01);
            RetManual.SetCtrEnabled(false);
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.DateIni = new DateTime(2001, 01, 01);
                objDoc.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmSupplier)objDoc.Entity);
                RetManual.SetCtrEnabled(true);
                btnSetDate.IsEnabled = true;
                objDoc.ValDateMin = par.ValDateMin;
                objDoc.ValDateMax = par.ValDateMax;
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
                    BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                }
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                objDoc.ValDateMin = par.ValDateMin;
                objDoc.ValDateMax = par.ValDateMax;
                btnSetDate.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
                objDoc.RetManual = false;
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
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            objDoc.Entity = oSupplier;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (oSupplier.Name != null)
            {
                objDoc.AccDeuID = oSupplier.AccDeuID;
                objDoc.AccDeuName = oSupplier.AccDeuName;
                objDoc.AccAcrID = oSupplier.AccAcrID;
                objDoc.AccAcrName = oSupplier.AccAcrName;
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    ParEntity(oSupplier);
                }
            }
            else
            {

            }
            SuppPayID.UpdList(objDoc.SupplierID, true, true);
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmSupplier oEntity)
        {
            objDoc.SupplierID = oEntity.SupplierID;
            objDoc.SupplierName = oEntity.Name;
            objDoc.Cuit = oEntity.Cuit;
            objDoc.IvaID = oEntity.IvaID;
            objDoc.Address = oEntity.Address;
            objDoc.CityName = oEntity.CityName;
            objDoc.PostalCode = oEntity.PostalCode;
            objDoc.ProvinceName = oEntity.ProvinceName;
            objDoc.IvaName = oEntity.IvaName;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                if (objDoc.EnabledRetGanancias)
                {
                    oBrl.GetParGanancias(objDoc.ParGanancias, objDoc.SuppPayID, objDoc.DocID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                }
                if (objDoc.EnabledRetIngBrutos)
                {
                    oBrl.GetParIngBrutos(objDoc.ParIngBrutos, objDoc.SuppPayID, Wpf256.bcApplication._UserLog);
                }
            }
        }
        #endregion

        #region SuppPayID_ValueChanged
        private void SuppPayID_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (SuppPayID.IsEnabled)
            {
                objDoc.SuppPayName = "";
                if (!string.IsNullOrEmpty(SuppPayID.DisplayValue))
                {
                    objDoc.SuppPayName = SuppPayID.DisplayValue;
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                try
                {
                    oBrl.GetDocsChecP(objDoc.ChecPBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranP(objDoc.TranPBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsChecT(objDoc.ChecTBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetTaxes(objDoc.TaxesBook, objDoc.SupplierID, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                    oBrl.GetAccountsDoc(objDoc.Invoices, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    GetRetenciones(objDoc);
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
                Reports.Deudores.dsComRecibo.dtFacturasDataTable dtFacturas = new Reports.Deudores.dsComRecibo.dtFacturasDataTable();
                Reports.Deudores.dsComRecibo.dtValoresDataTable dtValores = new Reports.Deudores.dsComRecibo.dtValoresDataTable();
                Reports.Deudores.dsComRecibo.dtRetIngBrutosDataTable dtRetIngBrutos = new Reports.Deudores.dsComRecibo.dtRetIngBrutosDataTable();
                Reports.Deudores.dsComRecibo.dtOtrosValoresDataTable dtOtrosValores = new Reports.Deudores.dsComRecibo.dtOtrosValoresDataTable();
                Reports.Deudores.dsComRecibo.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComRecibo.dtComprobanteDataTable();

                List<EdlERP.Acreedores.cmDocPayments> objDocs = new List<EdlERP.Acreedores.cmDocPayments>();
                objDocs.Add(objDoc);
                BrlERP.Acreedores.brDocOPago oBiz = new BrlERP.Acreedores.brDocOPago();
                List<EdlERP.Acreedores.enDocOPago> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Acreedores.enDocOPago item in Comprobantes)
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
                        item.ComprobanteCodigoBarras, 0, item.FechaEmision,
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
                        item.TotalRetGanancias,
                        item.TotalRetIngBrutos,
                        item.TotalOtrosValores,
                        item.TotalPagado,
                        item.TotalCancelado,
                        "Efectivo:",
                        item.Anulado);
                    foreach (EdlERP.Acreedores.enOPagoFacturas fac in item.Facturas)
                    {
                        dtFacturas.AdddtFacturasRow(
                            fac.DocID,
                            fac.Item,
                            fac.Comprobante,
                            fac.Fecha,
                            fac.Importe);
                    }
                    foreach (EdlERP.Acreedores.enOPagoValores val in item.Valores)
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
                    foreach (EdlERP.Acreedores.enOPagoRetIngBrutos val in item.RetIngBrutos)
                    {
                        dtRetIngBrutos.AdddtRetIngBrutosRow(
                            val.DocID,
                            val.Descripcion,
                            val.Importe);
                    }
                    foreach (EdlERP.Acreedores.enOPagoOtrosValores val in item.OtrosValores)
                    {
                        dtOtrosValores.AdddtOtrosValoresRow(
                            val.DocID,
                            val.Descripcion,
                            val.Importe);
                    }
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtFacturas);
                dsSource.Tables.Add(dtValores);
                dsSource.Tables.Add(dtRetIngBrutos);
                dsSource.Tables.Add(dtOtrosValores);

                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteRecibo"];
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
                objDoc.InvoicesRaise();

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

                if (string.IsNullOrWhiteSpace(RetVal))
                {
                    if (objDoc.Amount == 0 & objDoc.SumAmountDeb == 0)
                        RetVal = "NO HA INGRESADO NINGUN VALOR, NI CANCELADO NINGUN COMPROBANTE";
                    else
                    {
                        if (objDoc.SumAmountPag > objDoc.Amount)
                            RetVal = "LA SUMA DE LOS COMPROBANTES A CANCELAR SUPERAN LOS VALORES INGRESADOS";
                        else
                        {
                            if (objDoc.Amount == 0 & objDoc.SumAmountDeb != objDoc.SumAmountCre)
                            {
                                RetVal = "NO COINCIDE LA SUMA DE DEBITOS CON LA DE CREDITOS";
                            }
                            else
                            {
                                if (objDoc.Amount == 0)
                                {
                                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                                        "ESTE COMPROBANTE SOLO REGISTRARA LA APLICACION DE LAS NOTAS DE CREDITO, DESEA CONTINUAR") == MessageBoxResult.No)
                                    {
                                        RetVal = "NODIALOG";
                                    }
                                }
                                else
                                {
                                    if (objDoc.Amount > objDoc.SumAmountPag)
                                    {
                                        string saldo = objDoc.AmountDif.ToString("0.00").Trim();
                                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                                            "DESEA REGISTRAR ESTE COMPROBANTE CON EL SIGUIENTE IMPORTE SIN IMPUTAR: " +
                                            saldo) == MessageBoxResult.No)
                                        {
                                            RetVal = "NODIALOG";
                                        }
                                    }
                                }
                            }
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
                GetRetenciones(objDoc);
            }
            RetManual.SetCtrEnabled(false);
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objDoc.SuppPayID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UNA CUENTA");
            }
            else
            {
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                try
                {
                    if (FormAction == Wpf256.Forms.Action.Insert)
                    {
                        oBrl.GetTaxes(objDoc.TaxesBook, objDoc.SuppPayID, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    }
                    if (objDoc.EnabledRetGanancias)
                    {
                        oBrl.GetParGanancias(objDoc.ParGanancias, objDoc.SuppPayID, objDoc.DocID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                    }
                    if (objDoc.EnabledRetIngBrutos)
                    {
                        oBrl.GetParIngBrutos(objDoc.ParIngBrutos, objDoc.SuppPayID, Wpf256.bcApplication._UserLog);
                    }
                    oBrl.GetAccountsPen(objDoc.Invoices, objDoc.SuppPayID, objDoc.DocID,
                        objDoc.DateIni, objDoc.DateEnd, Wpf256.bcApplication._UserLog);
                    if (objDoc.Invoices.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES IMPAGOS EN ESTE PERIODO");
                    else
                    {
                        EntityID.SetCtrEnabled(false);
                        SuppPayID.IsEnabled = false;
                        DateIni.IsEnabled = false;
                        DateEnd.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        dtgInvoices.IsEnabled = true;
                        dtgInvoices.SelectedIndex = 0;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgInvoices_MouseClick
        private void dtgInvoices_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, true);
        }

        private void dtgInvoices_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, false);
        }

        private void dtgInvoices_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            objDoc.SetTotal();
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 8)
                {
                    if (Enabled)
                    {
                        decimal amountdeb = objDoc.Invoices.Where(x => x.AmountSal > 0).Sum(x => x.AmountSal);
                        decimal amountcre = objDoc.Invoices.Where(x => x.AmountSal < 0).Sum(x => x.AmountSal * -1);
                        decimal amountpag = objDoc.Amount;
                        if (amountdeb >= amountpag + amountcre)
                            amountpag = amountpag + amountcre;
                        else
                        {
                            decimal amountpac = 0;
                            if (amountdeb > amountpag)
                            {
                                amountpac = amountdeb - amountpag > amountcre ? amountcre : amountdeb - amountpag;
                            }
                            amountpag = amountpag + amountpac;
                        }
                        int index = 0;
                        decimal amountpax = amountpag;
                        foreach (EdlERP.Finanzas.dgInvoices item in objDoc.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal > 0)
                            {
                                if (amountpax >= item.AmountSal)
                                    amountitem = item.AmountSal;
                                else
                                    amountitem = amountpax;
                                amountpax = amountpax - amountitem;
                                objDoc.Invoices[index].AmountPag = amountitem;
                            }
                            if (amountpax == 0)
                                break;
                            index++;
                        }
                        index = 0;
                        amountpax = amountpag - objDoc.Amount;
                        foreach (EdlERP.Finanzas.dgInvoices item in objDoc.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal < 0)
                            {
                                if (amountpax >= item.AmountSal * -1)
                                    amountitem = item.AmountSal;
                                else
                                    amountitem = amountpax * -1;
                                amountpax = amountpax - (amountitem * -1);
                                objDoc.Invoices[index].AmountPag = amountitem;
                            }
                            if (amountpax == 0)
                                break;
                            index++;
                        }
                    }
                    else
                        objDoc.Invoices.Update(x => x.AmountPag = 0);
                }
            }
            else
            {
                if (dep is DataGridCell)
                {
                    DataGridCell cell = dep as DataGridCell;
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    if (dtgInvoices.CurrentColumn != null)
                    {
                        int DocID = objDoc.Invoices[IndexRow].DocID;
                        if (Enabled)
                            objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountSal);
                        else
                            objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = 0);
                    }
                }
            }
            objDoc.InvoicesRaise();
            objDoc.SetTotal();
        }
        #endregion

        #region dtgInvoices_DataGridCellValue
        private void dtgInvoices_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            objDoc.InvoicesRaise();
            objDoc.SetTotal();
        }
        #endregion

        #region GetRetenciones
        private void GetRetenciones(EdlERP.Acreedores.cmDocPayments objDoc)
        {
            BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
            if (objDoc.EnabledRetGanancias)
            {
                oBrl.GetRetGanancias(objDoc.RetGanancias, objDoc.DocID, Wpf256.bcApplication._UserLog);
                foreach (EdlERP.cmRetPasGanancias item in objDoc.RetGanancias)
                {
                    objDoc.RetDocNums.Add(new EdlERP.enRetDocNum() { TaxID = 0, DocNum = item.DocNum });
                }
            }
            if (objDoc.EnabledRetIngBrutos)
            {
                oBrl.GetRetIngBrutos(objDoc.RetIngBrutos, objDoc.DocID, Wpf256.bcApplication._UserLog);
                foreach (EdlERP.cmRetPasIngBrutos item in objDoc.RetIngBrutos)
                {
                    objDoc.RetDocNums.Add(new EdlERP.enRetDocNum() { TaxID = item.TaxID, DocNum = item.DocNum });
                }
            }
            _IsExistPrintOtherDocs = false;
            if (objDoc.RetGanancias.Count > 0 || objDoc.RetIngBrutos.Count > 0)
                _IsExistPrintOtherDocs = true;
        }
        #endregion

        #region SetReportOther
        public override void SetReportOther(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Contabilidad.dsComRetencion.dtComprobanteDataTable dtParent = new Reports.Contabilidad.dsComRetencion.dtComprobanteDataTable();
                EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                List<EdlERP.Acreedores.cmDocPayments> objDocs = new List<EdlERP.Acreedores.cmDocPayments>();
                objDocs.Add(obj);
                BrlERP.Contabilidad.brDocRetencion oBiz = new BrlERP.Contabilidad.brDocRetencion();
                List<EdlERP.Contabilidad.enDocRetencion> Comprobantes = oBiz.GetComprobantes(objDocs);
                foreach (EdlERP.Contabilidad.enDocRetencion item in Comprobantes)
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
                        item.EmpresaAgenteRetencionGcia,
                        item.EmpresaAgenteRetencionIB,
                        item.EmpresaCondicionIngresosBrutos,
                        item.EmpresaInscripcionIngresosBrutos,
                        item.EmpresaFechaInicioActividades,
                        item.ComprobanteCopia,
                        item.ComprobantePunto,
                        item.ComprobanteNumero,
                        item.Comprobante,
                        item.ComprobanteDescripcion,
                        item.ComprobanteFecha,
                        item.OrdenPagoPunto,
                        item.OrdenPagoNumero,
                        item.BeneficiarioCodigo,
                        item.BeneficiarioCondicionIva,
                        item.BeneficiarioCuit,
                        item.BeneficiarioRazonSocial,
                        item.BeneficiarioDomicilio,
                        item.BeneficiarioLocalidad,
                        item.BeneficiarioProvincia,
                        item.ConceptoPago,
                        item.MinimoImponible,
                        item.TasAplicada,
                        item.Coeficiente,
                        item.PagosAcumulados,
                        item.PagoActual,
                        item.SujetoRetencion,
                        item.RetencionesAplicadas,
                        item.Retencion,
                        item.AutoRetencion);
                }
                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteRetencion"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                string PrnDocCopie = objDoc.PrnDocCopie;
                FormRep.BuildReport(Report, objDoc.RetDocNums[0].DocNum, dsSource,
                    dsSort, String.IsNullOrEmpty(PrnDocCopie) ? "" : PrnDocCopie, true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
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

