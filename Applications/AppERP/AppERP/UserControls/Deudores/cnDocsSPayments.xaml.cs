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
        private int SubDiaID = 2;
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        public cnDocsSPayments()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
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
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1RERE");
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "RE";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
                obj.DateIni = new DateTime(2001, 01, 01);
                obj.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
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
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query)
            {
                btnSearch.IsEnabled = true;
                if (oCustomer.Name != null)
                {
                    obj.AccDeuID = oCustomer.AccDeuID;
                    obj.AccDeuName = oCustomer.AccDeuName;
                    obj.AccAcrID = oCustomer.AccAcrID;
                    obj.AccAcrName = oCustomer.AccAcrName;
                    obj.Cuit = oCustomer.Cuit;
                    obj.IvaID = oCustomer.IvaID;
                    obj.Address = oCustomer.Address;
                    obj.CityName = oCustomer.CityName;
                    obj.PostalCode = oCustomer.PostalCode;
                    obj.ProvinceName = oCustomer.ProvinceName;
                    obj.IvaName = oCustomer.IvaName;
                    obj.PayTypeID = oCustomer.PayTypeID;
                    obj.PayTypeName = oCustomer.PayTypeName;
                    _CustIvaID = oCustomer.IvaID;
                    if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                    {
                        obj.CustomerID = oCustomer.CustomerID;
                        obj.CustomerName = oCustomer.Name;
                        BrlERP.Deudores.brDocsPayments oBrl = new BrlERP.Deudores.brDocsPayments();
                        oBrl.GetTaxes(obj.TaxesBook, obj.CustomerID, obj.DocID, Wpf256.bcApplication._UserLog);
                    }
                }
            }
            CustPayID.UpdList(obj.CustomerID, true, true);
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
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetAccountsDoc(obj.Invoices, obj.DocID, Wpf256.bcApplication._UserLog);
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
                                    RetVal = "EXISTEN FACTURAS A LAS QUE SE LE ESTA APLICANDO EL DESCUENTO FINANCIERO QUE TIENEN CANCELACION PARCIAL";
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
                    RetVal = SetNCFinc();
                }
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
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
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
        #endregion

        #region dtgInvoices_MouseClick
        private void dtgInvoices_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, false);
        }

        private void dtgInvoices_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgInvoices_MouseClick(e, true);
        }

        private void dtgInvoices_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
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
                bool ApplyDisc = IndexCol == 5 ? true : false;
                if (IndexCol == 5 || IndexCol == 6)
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
                    int IndexCol = dtgInvoices.CurrentColumn.DisplayIndex;
                    bool ApplyDiscFinc = IndexCol == 5 ? true : false;
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    int DocID = obj.Invoices[IndexRow].DocID;
                    decimal DiscFinc = obj.Invoices[IndexRow].DiscFinc;
                    if (Enabled)
                    {
                        if (ApplyDiscFinc & DiscFinc > 0)
                            obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = true);
                        obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = x.AmountSal);
                    }
                    else
                    {
                        obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.ApplyDisc = false);
                        obj.Invoices.Where(x => x.DocID == DocID).Update(x => x.AmountPag = 0);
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


        #region GetNCParams
        private bool _wsAfipFElect = false;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _NCIvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _NCTaxes = new List<EdlERP.enTaxes>();
        private EdlERP.enParameters _NCParameters = new EdlERP.enParameters();
        private string GetNCParam(EdlERP.Deudores.cmDocInvDes objNC)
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
                objNC.ExpDate = DateTime.Now;
                objNC.FinDate = DateTime.Now;
                objNC.DocTypeID = 3;
                objNC.InvTypeID = 1;
                objNC.FacTypeID = 1;
                objNC.Concepto = 1;
                GetDocNum(objNC, objNC.IvaID);
                BrlERP.brPercepcionesIBCust oBip = new BrlERP.brPercepcionesIBCust();
                List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBip.GetList(objNC.FacTypeID == 0 ? 0 : objNC.CustomerID, Wpf256.bcApplication._UserLog);
                for (int i = 0; i < _NCTaxes.Count; i++)
                {
                    if (_NCTaxes[i].TaxTypeID == 3)
                        _NCTaxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _NCTaxes[i].TaxID).Select(x => x.Tasa).Single();
                }
                objNC.IvaTaxID = _NCParameters.IvaTaxIDSal;
                objNC.Taxes = _NCTaxes;
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region GetDocNum
        private void GetDocNum(EdlERP.Deudores.cmDocInvDes obj, int IvaID)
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
        }
        #endregion

        #region SetNCFinc
        private string SetNCFinc()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            EdlERP.Deudores.cmDocInvDes objNC = obj.NCFinc;
            objNC.IvaID = obj.IvaID;
            string RetVal = GetNCParam(objNC);
            obj.SetNCFinc();
            if (String.IsNullOrEmpty(RetVal))
            {
                RetVal = "TESTING";
                _wsAfipFElect = false;
                if (_wsAfipFElect)
                {
                    try
                    {
                        BrlERP.Deudores.brAfipFElect oBiz = new BrlERP.Deudores.brAfipFElect();
                        RetVal = oBiz.GetCae(objNC, Wpf256.bcApplication._UserLog);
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
                        RetVal = oBiz.AddData(objNC, Wpf256.bcApplication._UserLog);
                    }
                    catch (Exception ex)
                    {
                        RetVal = ex.Message; ;
                    }
                }
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
        }
    }
}

