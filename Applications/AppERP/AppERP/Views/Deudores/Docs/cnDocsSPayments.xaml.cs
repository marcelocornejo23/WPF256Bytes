using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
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
        private EdlERP.Deudores.cmDocPayments objDoc;
        private bool IsExistNCFinc = false;
        private int SubDiaID = 2;
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        public cnDocsSPayments()
        {
            _IsCnDocs = true;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocPayments();
            _oBrl = new BrlERP.Deudores.brDocsPayments();
            InitializeComponent();
            objDoc = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            dtgInvoices.ItemsSource = objDoc.Invoices;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brVarParams oPar = new BrlERP.brVarParams();
            _wsAfipParams = oPar.GetVarParams("WsAfip", Wpf256.bcApplication._UserLog);
            IsExistNCFinc = false;
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1RERE");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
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
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.DateIni = new DateTime(2001, 01, 01);
                objDoc.DateEnd = DateTime.Now;
                objDoc.ValDateMin = par.ValDateMin;
                objDoc.ValDateMax = par.ValDateMax;
                if (FormAction == Wpf256.Forms.Action.Update & objDoc.DocDate < par.ValDateMin)
                {
                    objDoc.ValDateMin = objDoc.DocDate;
                }
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmCustomer)objDoc.Entity);
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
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
            objDoc.Entity = oCustomer;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (oCustomer.Name != null)
            {
                objDoc.AccDeuID = oCustomer.AccDeuID;
                objDoc.AccDeuName = oCustomer.AccDeuName;
                objDoc.AccAcrID = oCustomer.AccAcrID;
                objDoc.AccAcrName = oCustomer.AccAcrName;
                objDoc.OwnChecks = (bool)oCustomer.OwnChecks;
                _CustIvaID = oCustomer.IvaID;
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    ParEntity(oCustomer);
                }
            }
            else
            {
                objDoc.TaxesBook.Clear();
                objDoc.SetRetencionesOtrosConceptos();
            }
            CustPayID.UpdList(objDoc.CustomerID, true, true);
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            objDoc.CustomerID = oEntity.CustomerID;
            objDoc.CustomerName = oEntity.Name;
            objDoc.Cuit = oEntity.Cuit;
            objDoc.IvaID = oEntity.IvaID;
            objDoc.Address = oEntity.Address;
            objDoc.CityName = oEntity.CityName;
            objDoc.PostalCode = oEntity.PostalCode;
            objDoc.ProvinceName = oEntity.ProvinceName;
            objDoc.IvaName = oEntity.IvaName;
            objDoc.PayTypeID = oEntity.PayTypeID;
            objDoc.PayTypeName = oEntity.PayTypeName;
            //REVISAR
            //objDoc.PayMethID = oEntity.PayMethID;
            //objDoc.PayMethName = oEntity.PayMethName;
            if (FormAction != Wpf256.Forms.Action.Update)
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                oBrl.GetTaxes(objDoc.TaxesBook, objDoc.CustomerID, objDoc.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetRetenciones(objDoc.Retenciones, objDoc.DocID, Wpf256.bcApplication._UserLog);
                objDoc.SetRetencionesOtrosConceptos();
            }
        }
        #endregion

        #region CustPayID_ValueChanged
        private void CustPayID_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (CustPayID.IsEnabled)
            {
                objDoc.CustPayName = "";
                if (!string.IsNullOrEmpty(CustPayID.DisplayValue))
                {
                    objDoc.CustPayName = CustPayID.DisplayValue;
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                try
                {
                    oBrl.GetDocsChecT(objDoc.ChecTBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranT(objDoc.TranTBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetTaxes(objDoc.TaxesBook, objDoc.CustomerID, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetRetenciones(objDoc.Retenciones, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(objDoc.CashsBook, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    PopCash.SetParam2(objDoc.CashsBook.Count);
                    oBrl.GetAccountsDoc(objDoc.Invoices, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.SetRetencionesOtrosConceptos();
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

                List<EdlERP.Deudores.cmDocPayments> objDocs = new List<EdlERP.Deudores.cmDocPayments>();
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                if (objDoc.TaxesBook.Count == 0)
                {
                    oBrl.GetTaxes(objDoc.TaxesBook, objDoc.CustomerID, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                if (IsExistNCFinc)
                {
                    objDoc.Invoices.Clear();
                    oBrl.GetAccountsDoc(objDoc.Invoices, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                objDocs.Add(objDoc);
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
                if (objDoc.Amount == 0 & objDoc.SumAmountDeb == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR, NI CANCELADO NINGUN COMPROBANTE";
                else
                {
                    bool errordate = false;
                    foreach (EdlERP.Finanzas.dgChecTBook item in objDoc.ChecTBook)
                    {
                        if (item.CheckDate > objDoc.ValDateMax || item.CheckDate < objDoc.ValDateMin)
                        {
                            RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (" + item.CheckDate.ToShortDateString() + ")";
                            errordate = true;
                            break;
                        }
                    }
                    foreach (EdlERP.Finanzas.dgTranTBook item in objDoc.TranTBook)
                    {
                        if (item.BankDate > objDoc.ValDateMax || item.BankDate < objDoc.ValDateMin)
                        {
                            RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (" + item.BankDate.ToShortDateString() + ")";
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
                    if (RetVal == "")
                    {
                        if (objDoc.SumAmountPag > objDoc.Amount + objDoc.SumAmountDto)
                            RetVal = "LA SUMA DE LOS COMPROBANTES A CANCELAR SUPERAN LOS VALORES INGRESADOS";
                        else
                        {
                            if (objDoc.Amount == 0 & objDoc.SumAmountDeb != objDoc.SumAmountCre + objDoc.SumAmountDto)
                            {
                                RetVal = "NO COINCIDE LA SUMA DE DEBITOS CON LA DE CREDITOS";
                            }
                            else
                            {
                                foreach (EdlERP.Finanzas.dgInvoices item in objDoc.Invoices)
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
                                        if (objDoc.Amount + objDoc.SumAmountDto > objDoc.SumAmountPag)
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
                if (objDoc.SumAmountDto > 0 & String.IsNullOrEmpty(RetVal))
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
            if (objDoc.CustPayID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UNA CUENTA");
            }
            else
            {
                BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                try
                {
                    oBrl.GetAccountsPen(objDoc.Invoices, objDoc.CustPayID, objDoc.DocID,
                        objDoc.DateIni, objDoc.DateEnd, Wpf256.bcApplication._UserLog);
                    if (objDoc.Invoices.Count == 0)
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
                bool ApplyDisc = IndexCol == 6 || IndexCol == 7 ? true : false;
                if (IndexCol == 6 || IndexCol == 7 || IndexCol == 8)
                {
                    objDoc.Invoices.Update(x => x.ApplyDisc = false);
                    objDoc.Invoices.Update(x => x.AmountPag = 0);
                    if (Enabled)
                    {
                        decimal amountdeb = objDoc.Invoices.Where(x => x.AmountSal > 0).Sum(x => x.AmountSal);
                        decimal amountcre = objDoc.Invoices.Where(x => x.AmountSal < 0).Sum(x => x.AmountSal * -1);
                        // solo se aplica el descuento financiero si la factura esta totalmente impaga (AmountDoc=AmountSal)
                        decimal amountdto = 0;
                        if (ApplyDisc)
                        {
                            amountdto = objDoc.Invoices.Where(x => x.AmountDoc == x.AmountSal).Sum(x => x.AmountDto);
                            objDoc.Invoices.Where(x => x.AmountDoc == x.AmountSal).Update(x => x.AmountPag = x.AmountDto);
                            objDoc.Invoices.Where(x => x.AmountPag > 0).Update(x => x.ApplyDisc = true);
                        }
                        decimal amountpag = objDoc.Amount;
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
                        foreach (EdlERP.Finanzas.dgInvoices item in objDoc.Invoices)
                        {
                            decimal amountitem = 0;
                            if (item.AmountSal - item.AmountPag > 0)
                            {
                                if (amountpax >= item.AmountSal - item.AmountPag)
                                    amountitem = item.AmountSal - item.AmountPag;
                                else
                                    amountitem = amountpax;
                                amountpax = amountpax - amountitem;
                                objDoc.Invoices[index].AmountPag += amountitem;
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
                        int DocID = objDoc.Invoices[IndexRow].DocID;
                        decimal AmountDto = objDoc.Invoices[IndexRow].AmountDto;
                        if (Enabled)
                        {
                            if (ApplyDiscFinc & AmountDto > 0)
                                objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = true);
                            if (ApplyParcFinc & AmountDto > 0)
                                objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountDto);
                            else
                                objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountSal);
                        }
                        else
                        {
                            objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = false);
                            objDoc.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = 0);
                        }
                    }
                }
            }
            objDoc.InvoicesRaise();
            objDoc.SetTotal();
            InitCtrls();
        }
        #endregion

        #region dtgInvoices_DataGridCellValue
        private void dtgInvoices_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            objDoc.InvoicesRaise();
            objDoc.SetTotal();
        }
        #endregion

        #region InitCtrls
        public override void InitCtrls()
        {
            string BarTitle = "NOTA DE CREDITO FINANCIERA";
            if (objDoc.SumAmountDto > 0)
                BarTitle = "NOTA DE CREDITO FINANCIERA:      " + objDoc.SumAmountDto.ToString("0.##");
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
                string[] CopList = Edl256.Helper.GetDocCopiesNames(_NCParameters.MaxCopies, _NCParameters.DifCopies, _NCParameters.PosCopies);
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
        private void NCGetDocNum(EdlERP.Deudores.cmDocInvDes objDoc, int IvaID)
        {
            if (bcApplication.IvaID == 1)
            {
                if (IvaID == 1 || IvaID == 2)
                {
                    for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                    {
                        if (_NCParameters.DocNums[i].DocLet == "A" & _NCParameters.DocNums[i].Doc == objDoc.Doc)
                        {
                            objDoc.DocLet = _NCParameters.DocNums[i].DocLet;
                            objDoc.Doc = _NCParameters.DocNums[i].Doc;
                            objDoc.DocPto = _NCParameters.DocNums[i].DocPto;
                            objDoc.DocNum = _NCParameters.DocNums[i].DocNum;
                            objDoc.Cai = _NCParameters.DocNums[i].Cai;
                            objDoc.CaiExp = _NCParameters.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                    {
                        if (_NCParameters.DocNums[i].DocLet == "B" & _NCParameters.DocNums[i].Doc == objDoc.Doc)
                        {
                            objDoc.DocLet = _NCParameters.DocNums[i].DocLet;
                            objDoc.Doc = _NCParameters.DocNums[i].Doc;
                            objDoc.DocPto = _NCParameters.DocNums[i].DocPto;
                            objDoc.DocNum = _NCParameters.DocNums[i].DocNum;
                            objDoc.Cai = _NCParameters.DocNums[i].Cai;
                            objDoc.CaiExp = _NCParameters.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < _NCParameters.DocNums.Count; i++)
                {
                    if (_NCParameters.DocNums[i].DocLet == "C" & _NCParameters.DocNums[i].Doc == objDoc.Doc)
                    {
                        objDoc.DocLet = _NCParameters.DocNums[i].DocLet;
                        objDoc.Doc = _NCParameters.DocNums[i].Doc;
                        objDoc.DocPto = _NCParameters.DocNums[i].DocPto;
                        objDoc.DocNum = _NCParameters.DocNums[i].DocNum;
                        objDoc.Cai = _NCParameters.DocNums[i].Cai;
                        objDoc.CaiExp = _NCParameters.DocNums[i].CaiExp;
                        break;
                    }
                }
            }
            BrlERP.Afip.brFacElect oBiz = new BrlERP.Afip.brFacElect();
            objDoc.CbteTipo = oBiz.GetCbteTipo(false, objDoc.DocLet, objDoc.Doc);
        }
        #endregion

        #region NCSetFinc
        private string NCSetFinc()
        {
            IsExistNCFinc = true;
            EdlERP.cmCustomer oEntity = (EdlERP.cmCustomer)objDoc.Entity;
            EdlERP.Deudores.cmDocInvDes objNC = objDoc.NCFinc;
            objNC.CustomerID = objDoc.CustomerID;
            objNC.IvaID = oEntity.IvaID;
            objNC.PayTypeName = oEntity.PayTypeName;
            objNC.PayMethName = "";
            objNC.SPersonID = oEntity.SPersonID;
            objNC.PerSale = oEntity.PerSale;
            objNC.PerPaid = oEntity.PerPaid;
            objNC.PrnTrayName = objDoc.PrnTrayName;
            string RetVal = NCGetParameters(objNC);
            if (String.IsNullOrEmpty(RetVal))
            {
                objDoc.SetNCFinc();
                if (String.IsNullOrEmpty(RetVal))
                {
                    if (_wsAfipFElect)
                    {
                        try
                        {
                            if (String.IsNullOrEmpty(objNC.Cai))
                            {
                                BrlERP.Afip.brFacElect oBiz = new BrlERP.Afip.brFacElect();
                                RetVal = oBiz.Autorizar(objNC, _wsAfipParams, Wpf256.bcApplication.Service,
                                    Wpf256.bcApplication.AfipTesting, Wpf256.bcApplication._UserLog);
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
                                    objDoc.SetNCFincAccRel();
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
                EdlERP.Deudores.cmDocInvDes objNC = objDoc.NCFinc;
                objDocs.Add(objNC);
                BrlERP.Deudores.brDocFactura oBiz = new BrlERP.Deudores.brDocFactura();
                List<EdlERP.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Deudores.enDocFactura item in Comprobantes)
                {
                    System.Drawing.Bitmap qrBitmap = Wpf256.ControlsHelper.GenQRBitmap(item.CAECodigoQR);
                    MemoryStream stream = new MemoryStream();
                    qrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                    Byte[] QRCodigo = stream.ToArray();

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
                        QRCodigo,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.ObsAdicionales4,
                        item.ObsAdicionales5,
                        item.ObsAdicionales6,
                        item.Anulado,
                        item.Remito);
                    foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos.Where(x => x.Importe > 0))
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
            EdlERP.Deudores.cmDocInvDes objNC = objDoc.NCFinc;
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
        }
    }
}

