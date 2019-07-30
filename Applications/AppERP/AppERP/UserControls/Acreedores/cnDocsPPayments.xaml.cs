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
        private int SubDiaID = 2;
        public cnDocsPPayments()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocPayments();
            _oBrl = new BrlERP.Acreedores.brDocsPayments();
            InitializeComponent();
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            dtgInvoices.ItemsSource = obj.Invoices;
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
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "OP";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            obj.EnabledRetGanancias = System.Configuration.ConfigurationManager.AppSettings["RetGanancias"] == "true";
            obj.EnabledRetIngBrutos = System.Configuration.ConfigurationManager.AppSettings["RetIngBrutos"] == "true";
            obj.DocPtoRetGcia = 1;
            obj.DocPtoRetIngB = 1;
            obj.DateIni = new DateTime(2001, 01, 01);
            obj.DateEnd = new DateTime(2001, 01, 01);
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.DateIni = new DateTime(2001, 01, 01);
                obj.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmSupplier)obj.Entity);
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                    BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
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
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            obj.Entity = oSupplier;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (oSupplier.Name != null)
            {
                obj.AccDeuID = oSupplier.AccDeuID;
                obj.AccDeuName = oSupplier.AccDeuName;
                obj.AccAcrID = oSupplier.AccAcrID;
                obj.AccAcrName = oSupplier.AccAcrName;
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    ParEntity(oSupplier);
                }
            }
            SuppPayID.UpdList(obj.SupplierID, true, true);
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmSupplier oEntity)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            obj.SupplierID = oEntity.SupplierID;
            obj.SupplierName = oEntity.Name;
            obj.Cuit = oEntity.Cuit;
            obj.IvaID = oEntity.IvaID;
            obj.Address = oEntity.Address;
            obj.CityName = oEntity.CityName;
            obj.PostalCode = oEntity.PostalCode;
            obj.ProvinceName = oEntity.ProvinceName;
            obj.IvaName = oEntity.IvaName;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                if (obj.EnabledRetGanancias)
                {
                    oBrl.GetParGanancias(obj.ParGanancias, obj.SupplierID, obj.DocID, obj.DocDate, Wpf256.bcApplication._UserLog);
                }
                if (obj.EnabledRetIngBrutos)
                {
                    oBrl.GetParIngBrutos(obj.ParIngBrutos, obj.SupplierID, Wpf256.bcApplication._UserLog);
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                try
                {
                    oBrl.GetDocsChecP(obj.ChecPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranP(obj.TranPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetTaxes(obj.TaxesBook, obj.SupplierID, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetAccountsDoc(obj.Invoices, obj.DocID, Wpf256.bcApplication._UserLog);
                    if (obj.EnabledRetGanancias)
                    {
                        oBrl.GetRetGanancias(obj.RetGanancias, obj.DocID, Wpf256.bcApplication._UserLog);
                        foreach (EdlERP.cmRetGanancias item in obj.RetGanancias)
                        {
                            obj.RetDocNums.Add(new EdlERP.enRetDocNum() { TaxID = 0, DocNum = item.DocNum });
                        }
                    }
                    if (obj.EnabledRetIngBrutos)
                    {
                        oBrl.GetRetIngBrutos(obj.RetIngBrutos, obj.DocID, Wpf256.bcApplication._UserLog);
                        foreach (EdlERP.cmRetIngBrutos item in obj.RetIngBrutos)
                        {
                            obj.RetDocNums.Add(new EdlERP.enRetDocNum() { TaxID = item.TaxID, DocNum = item.DocNum });
                        }
                    }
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
                Reports.Deudores.dsComRecibo.dtFacturasDataTable dtFacturas = new Reports.Deudores.dsComRecibo.dtFacturasDataTable();
                Reports.Deudores.dsComRecibo.dtValoresDataTable dtValores = new Reports.Deudores.dsComRecibo.dtValoresDataTable();
                Reports.Deudores.dsComRecibo.dtRetIngBrutosDataTable dtRetIngBrutos = new Reports.Deudores.dsComRecibo.dtRetIngBrutosDataTable();
                Reports.Deudores.dsComRecibo.dtOtrosValoresDataTable dtOtrosValores = new Reports.Deudores.dsComRecibo.dtOtrosValoresDataTable();
                Reports.Deudores.dsComRecibo.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComRecibo.dtComprobanteDataTable();

                List<EdlERP.Acreedores.cmDocPayments> objDocs = new List<EdlERP.Acreedores.cmDocPayments>();
                EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                objDocs.Add(obj);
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
                            val.Importe);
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
                EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                obj.SetTotal();
                obj.InvoicesRaise();
                if (obj.Amount == 0 & obj.SumAmountDeb == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR, NI CANCELADO NINGUN COMPROBANTE";
                else
                {
                    if (obj.SumAmountPag > obj.Amount)
                        RetVal = "LA SUMA DE LOS COMPROBANTES A CANCELAR SUPERAN LOS VALORES INGRESADOS";
                    else
                    {
                        if (obj.Amount == 0 & obj.SumAmountDeb != obj.SumAmountCre)
                        {
                            RetVal = "NO COINCIDE LA SUMA DE DEBITOS CON LA DE CREDITOS";
                        }
                        else
                        {
                            if (obj.Amount == 0)
                            {
                                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                                    "ESTE COMPROBANTE SOLO REGISTRARA LA APLICACION DE LAS NOTAS DE CREDITO, DESEA CONTINUAR") == MessageBoxResult.No)
                                {
                                    RetVal = "NODIALOG";
                                }
                            }
                            else
                            {
                                if (obj.Amount > obj.SumAmountPag)
                                {
                                    string saldo = obj.AmountDif.ToString("0.00").Trim();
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
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    oBrl.GetTaxes(obj.TaxesBook, obj.SuppPayID, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                if (obj.EnabledRetGanancias)
                {
                    oBrl.GetParGanancias(obj.ParGanancias, obj.SuppPayID, obj.DocID, obj.DocDate, Wpf256.bcApplication._UserLog);
                }
                if (obj.EnabledRetIngBrutos)
                {
                    oBrl.GetParIngBrutos(obj.ParIngBrutos, obj.SuppPayID, Wpf256.bcApplication._UserLog);
                }
                oBrl.GetAccountsPen(obj.Invoices, obj.SuppPayID, obj.DocID,
                    obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                if (obj.Invoices.Count == 0)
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
        #endregion

        #region dtgInvoices_MouseClick
        private void dtgInvoices_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, true);
        }

        private void dtgInvoices_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, false);
        }

        private void dtgInvoices_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            obj.SetTotal();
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
                        decimal amountdeb = obj.Invoices.Where(x => x.AmountSal > 0).Sum(x => x.AmountSal);
                        decimal amountcre = obj.Invoices.Where(x => x.AmountSal < 0).Sum(x => x.AmountSal * -1);
                        decimal amountpag = obj.Amount;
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
                        foreach (EdlERP.Finanzas.dgInvoices item in obj.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal > 0)
                            {
                                if (amountpax >= item.AmountSal)
                                    amountitem = item.AmountSal;
                                else
                                    amountitem = amountpax;
                                amountpax = amountpax - amountitem;
                                obj.Invoices[index].AmountPag = amountitem;
                            }
                            if (amountpax == 0)
                                break;
                            index++;
                        }
                        index = 0;
                        amountpax = amountpag - obj.Amount;
                        foreach (EdlERP.Finanzas.dgInvoices item in obj.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal < 0)
                            {
                                if (amountpax >= item.AmountSal * -1)
                                    amountitem = item.AmountSal;
                                else
                                    amountitem = amountpax * -1;
                                amountpax = amountpax - (amountitem * -1);
                                obj.Invoices[index].AmountPag = amountitem;
                            }
                            if (amountpax == 0)
                                break;
                            index++;
                        }
                    }
                    else
                        obj.Invoices.Update(x => x.AmountPag = 0);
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
                        int DocID = obj.Invoices[IndexRow].DocID;
                        if (Enabled)
                            obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountSal);
                        else
                            obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = 0);
                    }
                }
            }
            obj.InvoicesRaise();
            obj.SetTotal();
        }
        #endregion

        #region dtgInvoices_DataGridCellValue
        private void dtgInvoices_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            obj.InvoicesRaise();
            obj.SetTotal();
        }
        #endregion

        #region ItemPrintOtherDocs
        public override void ItemPrintOtherDocs(bool Preview)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            if (obj.SumTaxesTot == 0)
            {
                return;
            }
            try
            {
                RetencionSetReport(this);
                if (oDT != null)
                {
                    if (oDT.Rows.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("NO EXISTEN DATOS PARA LA IMPRESION DEL COMPROBANTE DE RETENCION");
                    }
                    else
                    {
                        if (oCR == null)
                        {
                            throw new Exception("NO SE PUDO GENERAR LA IMPRESION DEL COMPROBANTE DE RETENCION");
                        }
                        if (Preview)
                        {
                            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                            #region Genera y Abre la Ventana Visor del Reporte
                            if (!_ReportVisible)
                            {
                                if (Win != null)
                                {
                                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                                    if (Men != null)
                                    {
                                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                                        if (Con != null)
                                        {
                                            for (int i = 0; i < Con.Children.Count; i++)
                                            {
                                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                                if (mdiChild is MdiForm)
                                                {
                                                    if (mdiChild.FormID == this.FormID)
                                                    {
                                                        mdiChild.QueryFormVisible = true;
                                                        break;
                                                    }
                                                }
                                            }
                                            int ReportZoomFactor = 100;
                                            double ReportWinWidth = 0;
                                            double ReportWinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHeight;
                                            if (objRep.VerticalOrientation == true)
                                            {
                                                ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVWidth;
                                                ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVZoomFactor;
                                            }
                                            else
                                            {
                                                ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHWidth;
                                                ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHZoomFactor;
                                            }
                                            _ReportVisible = true;
                                            ucReportForm oReportWin = new ucReportForm();
                                            oReportWin.Report = false;
                                            oReportWin.WinWidth = ReportWinWidth;
                                            oReportWin.WinHeight = ReportWinHeight;
                                            oReportWin.ZoomFactor = ReportZoomFactor;
                                            oReportWin.ParentFormID = this.FormID;
                                            Con.Children.Add(new Wpf256.MdiReport
                                            {
                                                Orientation = objRep.VerticalOrientation == true ? "VERTICAL" : "HORIZONTAL",
                                                ParentFormID = this.FormID,
                                                FormID = "Report" + this.FormID,
                                                Title = "Reporte",
                                                Content = oReportWin,
                                                Width = oReportWin.Width,
                                                Height = oReportWin.Height,
                                                Resizable = false,
                                                MaximizeBox = false,
                                            });
                                        }
                                    }
                                }
                            }
                            #endregion
                            #region Carga el Reporte en la Ventana Visor
                            if (Win != null)
                            {
                                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                                if (Men != null)
                                {
                                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                                    if (Con != null)
                                    {
                                        for (int i = 0; i < Con.Children.Count; i++)
                                        {
                                            Wpf256.MdiChild mdiChild = Con.Children[i];
                                            if (mdiChild is MdiReport)
                                            {
                                                foreach (ucReportForm rep in ControlsHelper.FindVisualChildren<ucReportForm>(mdiChild))
                                                {
                                                    PreviewReport(rep);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region Impresion Directa
                            oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                            oCR.PrintToPrinter(objRep.PrnCopies, false, 0, 0);
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region RetencionSetReport
        private void RetencionSetReport(Wpf256.cnDocs FormRep)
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
                        item.Retencion);
                }

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);

                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteRetencion"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, obj.RetDocNums[0].DocNum, dsSource,
                    dsSort, String.IsNullOrEmpty(obj.PrnDocCopie) ? "" : obj.PrnDocCopie, true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
        }
    }
}

