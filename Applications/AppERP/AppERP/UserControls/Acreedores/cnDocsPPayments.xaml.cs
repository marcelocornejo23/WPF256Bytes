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
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        private int SubDiaID = 2;
        public cnDocsPPayments()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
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
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1OPOP");
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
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
                            obj.RetDocNums.Add(new EdlERP.enRetDocNum() { TaxID=0, DocNum=item.DocNum});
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
                if (IndexCol == 6)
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
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
        }
    }
}

