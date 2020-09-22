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
    public partial class cnDocsSPayments : Wpf256.cnDocs
    {
        private bool IsExistNCFinc = false;
        private int SubDiaID = 2;
        public cnDocsSPayments()
        {
            _IsCnDocs = true;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocPayments();
            _oBrl = new BrlERP.Deudores.brDocsPayments();
            InitializeComponent();
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            dtgInvoices.ItemsSource = obj.Invoices;
        }

        #region GetParameters
        public override void GetParameters()
        {
            IsExistNCFinc = false;
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1RERE");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "RE";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.DateIni = new DateTime(2001, 01, 01);
                obj.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmCustomer)obj.Entity);
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                    BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(obj.CashsBook.Count);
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
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            obj.Entity = oCustomer;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (oCustomer.Name != null)
            {
                obj.AccDeuID = oCustomer.AccDeuID;
                obj.AccDeuName = oCustomer.AccDeuName;
                obj.AccAcrID = oCustomer.AccAcrID;
                obj.AccAcrName = oCustomer.AccAcrName;
                obj.OwnChecks = (bool)oCustomer.OwnChecks;
                _CustIvaID = oCustomer.IvaID;
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    ParEntity(oCustomer);
                }
            }
            else
            {
                obj.TaxesBook.Clear();
                obj.SetRetencionesOtrosConceptos();
            }
            CustPayID.UpdList(obj.CustomerID, true, true);
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {

            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            obj.CustomerID = oEntity.CustomerID;
            obj.CustomerName = oEntity.Name;
            obj.Cuit = oEntity.Cuit;
            obj.IvaID = oEntity.IvaID;
            obj.Address = oEntity.Address;
            obj.CityName = oEntity.CityName;
            obj.PostalCode = oEntity.PostalCode;
            obj.ProvinceName = oEntity.ProvinceName;
            obj.IvaName = oEntity.IvaName;
            obj.PayTypeID = oEntity.PayTypeID;
            obj.PayTypeName = oEntity.PayTypeName;
            //REVISAR
            //obj.PayMethID = oEntity.PayMethID;
            //obj.PayMethName = oEntity.PayMethName;
            if (FormAction != Wpf256.Forms.Action.Update)
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                oBrl.GetTaxes(obj.TaxesBook, obj.CustomerID, obj.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetRetenciones(obj.Retenciones, obj.DocID, Wpf256.bcApplication._UserLog);
                obj.SetRetencionesOtrosConceptos();
            }
        }
        #endregion

        #region CustPayID_ValueChanged
        private void CustPayID_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (CustPayID.IsEnabled)
            {
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                obj.CustPayName = "";
                if (!string.IsNullOrEmpty(CustPayID.DisplayValue))
                {
                    obj.CustPayName = CustPayID.DisplayValue;
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                try
                {
                    oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranT(obj.TranTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetTaxes(obj.TaxesBook, obj.CustomerID, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetRetenciones(obj.Retenciones, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(obj.CashsBook.Count);
                    oBrl.GetAccountsDoc(obj.Invoices, obj.DocID, Wpf256.bcApplication._UserLog);
                    obj.SetRetencionesOtrosConceptos();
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

                List<EdlERP.Deudores.cmDocPayments> objDocs = new List<EdlERP.Deudores.cmDocPayments>();
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                if (obj.TaxesBook.Count==0)
                {
                    oBrl.GetTaxes(obj.TaxesBook, obj.CustomerID, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                if (IsExistNCFinc)
                {
                    obj.Invoices.Clear();
                    oBrl.GetAccountsDoc(obj.Invoices, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                objDocs.Add(obj);
                BrlERP.Deudores.brDocRecibo oBiz = new BrlERP.Deudores.brDocRecibo();
                List<EdlERP.Deudores.enDocRecibo> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Deudores.enDocRecibo item in Comprobantes)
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
                        item.TotalRetGanancias,
                        item.TotalRetIngBrutos,
                        item.TotalOtrosValores,
                        item.TotalPagado,
                        item.TotalCancelado,
                        item.CajaEfectivo,
                        item.Anulado);
                    foreach (EdlERP.Deudores.enReciboFacturas fac in item.Facturas)
                    {
                        dtFacturas.AdddtFacturasRow(
                            fac.DocID,
                            fac.Item,
                            fac.Comprobante,
                            fac.Fecha,
                            fac.Importe);
                    }
                    foreach (EdlERP.Deudores.enReciboValores val in item.Valores)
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
                    foreach (EdlERP.Deudores.enReciboRetIngBrutos val in item.RetIngBrutos)
                    {
                        dtRetIngBrutos.AdddtRetIngBrutosRow(
                            val.DocID,
                            val.Descripcion,
                            val.Importe);
                    }
                    foreach (EdlERP.Deudores.enReciboOtrosValores val in item.OtrosValores)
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
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                obj.SetTotal();
                obj.InvoicesRaise();
                if (obj.Amount == 0 & obj.SumAmountDeb == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR, NI CANCELADO NINGUN COMPROBANTE";
                else
                {
                    if (obj.SumAmountPag > obj.Amount + obj.SumAmountDto)
                        RetVal = "LA SUMA DE LOS COMPROBANTES A CANCELAR SUPERAN LOS VALORES INGRESADOS";
                    else
                    {
                        if (obj.Amount == 0 & obj.SumAmountDeb != obj.SumAmountCre + obj.SumAmountDto)
                        {
                            RetVal = "NO COINCIDE LA SUMA DE DEBITOS CON LA DE CREDITOS";
                        }
                        else
                        {
                            foreach (EdlERP.Finanzas.dgInvoices item in obj.Invoices)
                            {
                                if (item.ApplyDisc & item.Flag.ToLower() == "yellow")
                                {
                                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                                        "EXISTEN FACTURAS A LAS QUE SE LE ESTA APLICANDO EL DESCUENTO FINANCIERO QUE TIENEN CANCELACION PARCIAL, DESEA CONTINUAR") == MessageBoxResult.No)
                                    {
                                        RetVal = "NODIALOG";
                                    }
                                    break;
                                }
                            }
                            if (RetVal == "")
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
                                    if (obj.Amount + obj.SumAmountDto > obj.SumAmountPag)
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
                if (obj.SumAmountDto > 0 & String.IsNullOrEmpty(RetVal))
                {
                    RetVal = NCSetFinc();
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
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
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
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            if (obj.CustPayID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UNA CUENTA");
            }
            else
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                try
                {
                    oBrl.GetAccountsPen(obj.Invoices, obj.CustPayID, obj.DocID,
                        obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                    if (obj.Invoices.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES IMPAGOS EN ESTE PERIODO");
                    else
                    {
                        EntityID.SetCtrEnabled(false);
                        CustPayID.IsEnabled = false;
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
            //IndexCol=6 aplica descuento financiero y paga parcialmente la factura
            //IndexCol=7 aplica descuento financiero y paga totalmente la factura
            //IndexCol=8 no aplica descuento financiero y paga totalmente la factura
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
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
                bool ApplyDisc = IndexCol == 6 || IndexCol == 7 ? true : false;
                if (IndexCol == 6 || IndexCol == 7 || IndexCol == 8)
                {
                    obj.Invoices.Update(x => x.ApplyDisc = false);
                    obj.Invoices.Update(x => x.AmountPag = 0);
                    if (Enabled)
                    {
                        decimal amountdeb = obj.Invoices.Where(x => x.AmountSal > 0).Sum(x => x.AmountSal);
                        decimal amountcre = obj.Invoices.Where(x => x.AmountSal < 0).Sum(x => x.AmountSal * -1);
                        // solo se aplica el descuento financiero si la factura esta totalmente impaga (AmountDoc=AmountSal)
                        decimal amountdto = 0;
                        if (ApplyDisc)
                        {
                            amountdto = obj.Invoices.Where(x => x.AmountDoc == x.AmountSal).Sum(x => x.AmountDto);
                            obj.Invoices.Where(x => x.AmountDoc == x.AmountSal).Update(x => x.AmountPag = x.AmountDto);
                            obj.Invoices.Where(x => x.AmountPag > 0).Update(x => x.ApplyDisc = true);
                        }
                        decimal amountpag = obj.Amount;
                        if (amountdeb >= amountpag + amountcre + amountdto)
                            amountpag = amountpag + amountcre;
                        else
                        {
                            decimal amountpac = 0;
                            if (amountdeb - amountdto > amountpag)
                            {
                                amountpac = amountdeb - amountdto - amountpag > amountcre ? amountcre : amountdeb - amountdto - amountpag;
                            }
                            amountpag = amountpag + amountpac;
                        }
                        int index = 0;
                        decimal amountpax = amountpag;
                        foreach (EdlERP.Finanzas.dgInvoices item in obj.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal - item.AmountPag > 0)
                            {
                                if (amountpax >= item.AmountSal - item.AmountPag)
                                    amountitem = item.AmountSal - item.AmountPag;
                                else
                                    amountitem = amountpax;
                                amountpax = amountpax - amountitem;
                                obj.Invoices[index].AmountPag += amountitem;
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
                }
            }
            else
            {
                if (dep is DataGridCell)
                {
                    DataGridCell cell = dep as DataGridCell;
                    if (dtgInvoices.CurrentColumn != null)
                    {
                        int IndexCol = dtgInvoices.CurrentColumn.DisplayIndex;
                        bool ApplyParcFinc = IndexCol == 6 ? true : false;
                        bool ApplyDiscFinc = IndexCol == 6 || IndexCol == 7 ? true : false;
                        int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                        int DocID = obj.Invoices[IndexRow].DocID;
                        decimal AmountDto = obj.Invoices[IndexRow].AmountDto;
                        if (Enabled)
                        {
                            if (ApplyDiscFinc & AmountDto > 0)
                                obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = true);
                            if (ApplyParcFinc & AmountDto > 0)
                                obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountDto);
                            else
                                obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountSal);
                        }
                        else
                        {
                            obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = false);
                            obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = 0);
                        }
                    }
                }
            }
            obj.InvoicesRaise();
            obj.SetTotal();
            InitCtrls();
        }
        #endregion

        #region dtgInvoices_DataGridCellValue
        private void dtgInvoices_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            obj.InvoicesRaise();
            obj.SetTotal();
        }
        #endregion

        #region InitCtrls
        public override void InitCtrls()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            string BarTitle = "NOTA DE CREDITO FINANCIERA";
            if (obj.SumAmountDto > 0)
                BarTitle = "NOTA DE CREDITO FINANCIERA:      " + obj.SumAmountDto.ToString("0.##");
            foreach (Wpf256.CustomControls.ccLblTextBlock txt in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccLblTextBlock>(NCFinc))
            {
                txt.Key = BarTitle;
            }
        }
        #endregion


        #region NCGetParameters
        private bool _NCPrintPreview = false;
        private bool _wsAfipFElect = false;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _NCIvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _NCTaxes = new List<EdlERP.enTaxes>();
        private EdlERP.enParameters _NCParameters = new EdlERP.enParameters();
        private string NCGetParameters(EdlERP.Deudores.cmDocInvDes objNC)
        {
            string RetVal = "";
            try
            {
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _NCParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
                _wsAfipFElect = _NCParameters.wsAfipFElect;
                _IvaTasaID = bcApplication.IvaID == 1 ? _NCParameters.IvaTasaID : 0;
                _NCIvaTasas = _NCParameters.IvaTasas;
                _NCTaxes = _NCParameters.Taxes;
                objNC.IvaTaxID = _NCParameters.IvaTaxIDSal;
                objNC.Doc = "NC";
                objNC.DocTyp = "FV";
                objNC.DocDate = DateTime.Now;
                objNC.DueDate = DateTime.Now;
                objNC.PerSerIni = DateTime.Now;
                objNC.PerSerEnd = DateTime.Now;
                objNC.DocTypeID = 4;
                objNC.InvTypeID = 1;
                objNC.FacTypeID = 1;
                objNC.Concepto = 1;
                objNC.StdID = "";
                string[] CopList = BaseHelper.GetDocCopiesNames(_NCParameters.MaxCopies, _NCParameters.DifCopies, _NCParameters.PosCopies);
                objNC.PrnDocCopie = CopList[1].ToString();
                NCGetDocNum(objNC, objNC.IvaID);
                objNC.IvaTaxID = _NCParameters.IvaTaxIDSal;
                objNC.Taxes = _NCTaxes;
                BrlERP.brPercepcionesIBCust oBip = new BrlERP.brPercepcionesIBCust();
                List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBip.GetList(objNC.FacTypeID == 0 ? 0 : objNC.CustomerID, Wpf256.bcApplication._UserLog);
                for (int i = 0; i < objNC.Taxes.Count; i++)
                {
                    if (objNC.Taxes[i].TaxTypeID == 3)
                    {
                        decimal tasa = oPerIBCust.Where(x => x.TaxID == objNC.Taxes[i].TaxID).Select(x => x.Tasa).Single();
                        objNC.Taxes[i].Tasa = tasa;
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

        #region NCGetDocNum
        private void NCGetDocNum(EdlERP.Deudores.cmDocInvDes obj, int IvaID)
        {
            if (bcApplication.IvaID == 1)
            {
                if (IvaID == 1 || IvaID == 2)
                {
                    for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                    {
                        if (_NCParameters.DocNums[i].DocLet == "A" & _NCParameters.DocNums[i].Doc == obj.Doc)
                        {
                            obj.DocLet = _NCParameters.DocNums[i].DocLet;
                            obj.Doc = _NCParameters.DocNums[i].Doc;
                            obj.DocPto = _NCParameters.DocNums[i].DocPto;
                            obj.DocNum = _NCParameters.DocNums[i].DocNum;
                            obj.Cai = _NCParameters.DocNums[i].Cai;
                            obj.CaiExp = _NCParameters.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                    {
                        if (_NCParameters.DocNums[i].DocLet == "B" & _NCParameters.DocNums[i].Doc == obj.Doc)
                        {
                            obj.DocLet = _NCParameters.DocNums[i].DocLet;
                            obj.Doc = _NCParameters.DocNums[i].Doc;
                            obj.DocPto = _NCParameters.DocNums[i].DocPto;
                            obj.DocNum = _NCParameters.DocNums[i].DocNum;
                            obj.Cai = _NCParameters.DocNums[i].Cai;
                            obj.CaiExp = _NCParameters.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                {
                    if (_NCParameters.DocNums[i].DocLet == "C" & _NCParameters.DocNums[i].Doc == obj.Doc)
                    {
                        obj.DocLet = _NCParameters.DocNums[i].DocLet;
                        obj.Doc = _NCParameters.DocNums[i].Doc;
                        obj.DocPto = _NCParameters.DocNums[i].DocPto;
                        obj.DocNum = _NCParameters.DocNums[i].DocNum;
                        obj.Cai = _NCParameters.DocNums[i].Cai;
                        obj.CaiExp = _NCParameters.DocNums[i].CaiExp;
                        break;
                    }
                }
            }
            BrlERP.Deudores.brAfipFElect oBiz = new BrlERP.Deudores.brAfipFElect();
            obj.CbteTipo = oBiz.GetCbteTipo(false, obj.DocLet, obj.Doc);
        }
        #endregion

        #region NCSetFinc
        private string NCSetFinc()
        {
            IsExistNCFinc = true;
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            EdlERP.cmCustomer oEntity = (EdlERP.cmCustomer)obj.Entity;
            EdlERP.Deudores.cmDocInvDes objNC = obj.NCFinc;
            objNC.CustomerID = obj.CustomerID;
            objNC.IvaID = oEntity.IvaID;
            objNC.PayTypeName = oEntity.PayTypeName;
            objNC.PayMethName = "";
            objNC.SPersonID = oEntity.SPersonID;
            objNC.PerSale = oEntity.PerSale;
            objNC.PerPaid = oEntity.PerPaid;
            objNC.PrnTrayName = obj.PrnTrayName;
            string RetVal = NCGetParameters(objNC);
            if (String.IsNullOrEmpty(RetVal))
            {
                obj.SetNCFinc();
                if (String.IsNullOrEmpty(RetVal))
                {
                    if (_wsAfipFElect)
                    {
                        try
                        {
                            if (String.IsNullOrEmpty(objNC.Cai))
                            {
                                BrlERP.Deudores.brAfipFElect oBiz = new BrlERP.Deudores.brAfipFElect();
                                RetVal = oBiz.GetCae(objNC, Wpf256.bcApplication._UserLog);
                            }
                        }
                        catch (Exception ex)
                        {
                            RetVal = ex.Message;
                        }
                    }
                    if (String.IsNullOrEmpty(RetVal))
                    {
                        try
                        {
                            BrlERP.Deudores.brDocsInvDes oBiz = new BrlERP.Deudores.brDocsInvDes();
                            string RetSql = oBiz.AddData(objNC, Wpf256.bcApplication._UserLog);
                            if (!String.IsNullOrEmpty(RetSql))
                            {
                                if (RetSql.Length == 20)
                                {
                                    objNC.DocID = Convert.ToInt32(RetSql.Substring(0, 12));
                                    if (objNC.DocNum == 0)
                                    {
                                        objNC.DocNum = Convert.ToInt32(RetSql.Substring(12, 8));
                                    }
                                    NCItemPrint(_NCPrintPreview);
                                    obj.SetNCFincAccRel();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            RetVal = ex.Message; ;
                        }
                    }
                }
            }
            return RetVal;
        }
        #endregion

        #region NCSetReport
        private void NCSetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtDetalleDataTable dtDetail = new Reports.Deudores.dsComFactura.dtDetalleDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                List<EdlERP.Deudores.cmDocInvDes> objDocs = new List<EdlERP.Deudores.cmDocInvDes>();
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                EdlERP.Deudores.cmDocInvDes objNC = obj.NCFinc;
                objDocs.Add(objNC);
                BrlERP.Deudores.brDocFactura oBiz = new BrlERP.Deudores.brDocFactura();
                List<EdlERP.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Deudores.enDocFactura item in Comprobantes)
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
                        item.ComprobanteConcepto,
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.ComprobanteCodigo,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.FechaEmision,
                        item.FechaVencimiento,
                        item.CondicionVenta,
                        item.PlazoVencimiento,
                        item.FormaPago,
                        item.PlazoValores,
                        item.FechaPeriodoDesde,
                        item.FechaPeriodoHasta,
                        item.ClienteCodigo,
                        item.ClienteCondicionIva,
                        item.ClienteCuit,
                        item.ClienteGln,
                        item.ClienteRazonSocial,
                        item.ClienteDomicilio,
                        item.ClienteLocalidad,
                        item.ClienteProvincia,
                        item.ClienteCodigoPostal,
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.SubTotalDetalle,
                        item.DescuentoFinanciero,
                        item.DescuentoFinancieroImporte,
                        item.DescuentoFinancieroLeyenda,
                        item.DescuentoImporte1,
                        item.DescuentoImporte2,
                        item.DescuentoGeneral,
                        item.DescuentoGeneralImporte,
                        item.SubTotal,
                        item.IvaTasa1,
                        item.IvaImporte1,
                        item.IvaTasa2,
                        item.IvaImporte2,
                        item.PercepcionIva,
                        item.PercepcionIngresosBrutos,
                        item.PercepcionMunicipal,
                        item.OtrosTributos,
                        item.Total,
                        item.CAE,
                        item.CAEFechaVencimiento,
                        item.CAECodificado,
                        item.CAECodigoBarras,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.ObsAdicionales4,
                        item.ObsAdicionales5,
                        item.ObsAdicionales6,
                        item.Anulado,
                        item.Remito);
                    foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos.Where(x=>x.Importe>0))
                    {
                        dtTributos.AdddtTributosRow(
                            det.DocID,
                            det.Descripcion,
                            det.Observaciones,
                            det.BaseImponible,
                            det.Alicuota,
                            det.Importe);
                    }
                    foreach (EdlERP.Deudores.enFacturaDetalle det in item.Detalle)
                    {
                        dtDetail.AdddtDetalleRow(
                            det.DocID,
                            det.Item,
                            det.Descripcion,
                            det.Observaciones,
                            det.Precio,
                            det.Cantidad,
                            det.Total);
                    }
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtDetail);

                string ReporteFactura = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, objNC.DocNum, dsSource,
                    dsSort, objNC.PrnDocCopie.ToString(), true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region NCItemPrint
        private void NCItemPrint(bool Preview)
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            EdlERP.Deudores.cmDocInvDes objNC = obj.NCFinc;
            try
            {
                NCSetReport(this);
                if (oDT != null)
                {
                    if (oDT.Rows.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("NO EXISTEN DATOS PARA LA IMPRESION DE LA NOTA DE CREDITO");
                    }
                    else
                    {
                        if (oCR == null)
                        {
                            throw new Exception("NO SE PUDO GENERAR LA IMPRESION DE LA NOTA DE CREDITO");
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
                            oCR.PrintOptions.PrinterName = objNC.PrnTrayName;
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

        public override void Debug()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;

        }
    }
}

