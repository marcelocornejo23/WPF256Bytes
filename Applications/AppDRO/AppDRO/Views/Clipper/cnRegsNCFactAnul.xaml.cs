using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppDRO
{
    public partial class cnRegsNCFactAnul : Wpf256.cnRegs
    {
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        public cnRegsNCFactAnul()
        {
            _oEntContext = new EdlDRO.Deudores.cmRegsNCClipper();
            EdlDRO.Deudores.cmRegsNCClipper def = new EdlDRO.Deudores.cmRegsNCClipper();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.ProcID = 1;
            def.DateIni = DateTime.ParseExact("20181101", "yyyyMMdd", null);
            def.DateEnd = DateTime.Now;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
            dtgParent.ItemsSource = obj.Invoices;
            ShowPass = true;
            OkMsg = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            BrlERP.brVarParams oPar = new BrlERP.brVarParams();
            _wsAfipParams = oPar.GetVarParams("WsAfip", Wpf256.bcApplication._UserLog);
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            btnSearch.IsEnabled = false;
            EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
            BrlDRO.Deudores.brRegsNCClipper oBrl = new BrlDRO.Deudores.brRegsNCClipper();
            try
            {
                pgbBegin(4);
                pgbUpdate(2);
                oBrl.GetInvoices(obj.Invoices, obj.ProcID, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                if (obj.Invoices.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES PENDIENTES DE CREDITO");
                    btnSearch.IsEnabled = true;
                }
                else
                {
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string AfipMsg = "";
            string RetVal = "";
            try
            {
                BrlERP.Deudores.brDocsInvDes oBrl = new BrlERP.Deudores.brDocsInvDes();
                BrlERP.Afip.brFacElect oBiz = new BrlERP.Afip.brFacElect();
                EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
                pgbBegin(obj.Invoices.Count);
                int Counter = 0;
                foreach (EdlDRO.Deudores.enDocNCClipper item in obj.Invoices)
                {
                    EdlERP.Deudores.cmDocInvDes Invoice = new EdlERP.Deudores.cmDocInvDes();
                    Invoice.TaxBook = new List<EdlERP.enTaxBook>();
                    Invoice.Amount = item.Amount;
                    Invoice.AmountPIBr = item.AmountPIBr;
                    Invoice.CreDate = DateTime.Now;
                    Invoice.CreUser = Wpf256.bcApplication._UserLog;
                    Invoice.Cuit = item.Cuit;
                    Invoice.IvaID = item.IvaID; 
                    Invoice.CustomerID = item.CustomerID;
                    Invoice.CustPayID = item.CustomerID;
                    Invoice.DaysDue = item.DaysDue;
                    Invoice.FCE = item.FCE;
                    Invoice.Doc = item.NCDoc;
                    Invoice.DocLet = item.DocLet;
                    Invoice.DocPto = item.DocPto;
                    Invoice.DocDate = DateTime.Now;
                    Invoice.DueDate = DateTime.Now;
                    Invoice.FinDate = DateTime.Now;
                    //Invoice.Concepto = item.Concepto;
                    //Invoice.PerSerIni = item.PerSerIni;
                    //Invoice.PerSerEnd = item.PerSerEnd;
                    Invoice.Concepto = 3;
                    Invoice.PerSerIni = DateTime.Now;
                    Invoice.PerSerEnd = DateTime.Now;
                    Invoice.InvTypeID = item.InvTypeID;
                    Invoice.FacTypeID = item.FacTypeID;
                    Invoice.FacItemID = item.FacItemID;
                    Invoice.PayTypeID = item.PayTypeID;
                    Invoice.PayMethID = item.PayMethID;
                    Invoice.DocTypeID = 1;
                    Invoice.StdDocID = item.DocID;
                    Invoice.AsocDocID = item.DocID;
                    Invoice.AsocCbteTipo = item.CbteTipo;
                    Invoice.AsocDocPto = item.DocPto;
                    Invoice.AsocDocNum = item.DocNum;
                    Invoice.AsocCbteFch = item.DocDate;
                    Invoice.Note = "";
                    if (Invoice.AmountPIBr > 0)
                    {
                        EdlERP.enTaxBook Tax = new EdlERP.enTaxBook();
                        Tax.TaxTypeID = 3;
                        Tax.TaxID = 5;
                        Tax.AmountGrav = item.Amount - item.AmountPIBr;
                        Tax.AmountTax = item.AmountPIBr;
                        Tax.Tasa = Math.Round(Tax.AmountTax * 100 / Tax.AmountGrav, 2);
                        Tax.TaxName = "PERCEPCION INGRESOS BRUTOS";
                        Tax.ShortName = "";
                        Tax.AccountID = "";
                        Tax.AccountName = "";
                        Invoice.TaxBook.Add(Tax);
                    }
                    Invoice.Detail = new Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesDetail>();
                    EdlERP.Deudores.dgInvDesDetail Detail = new EdlERP.Deudores.dgInvDesDetail()
                    {
                        Item = 1,
                        Quantity=1,
                        Description = "CANCELACION COMPROBANTE " + item.DocFull,
                        Price = Invoice.Amount - Invoice.AmountPIBr,
                    };
                    Invoice.Detail.Add(Detail);
                    AfipMsg = oBiz.Autorizar(Invoice, _wsAfipParams, Wpf256.bcApplication.Service,
                        Wpf256.bcApplication.AfipTesting, Wpf256.bcApplication._UserLog);
                    obj.Invoices[Counter].NCDocNum = Invoice.DocNum;
                    obj.Invoices[Counter].NCCai = Invoice.Cai;
                    obj.Invoices[Counter].NCCaiExp = Invoice.CaiExp;
                    obj.Invoices[Counter].NCCbteTipo = Invoice.CbteTipo;
                    if (String.IsNullOrEmpty(Invoice.Cai))
                    {
                        RetVal += item.DocFull + (String.IsNullOrEmpty(AfipMsg) ? " " : " " + AfipMsg + Environment.NewLine);
                    }
                    else
                    {
                        if(Invoice.CbteTipo>200)
                        {
                            Invoice.PayTypeID = 1;
                            Invoice.PayTypeName = "CUENTA CORRIENTE";
                            Invoice.PayMethID = 98;
                            Invoice.PayMethName = "TRANSFERENCIAS FCE/CNV";
                        }
                        oBrl.AddData(Invoice, Wpf256.bcApplication._UserLog);
                    }
                    Dispatcher.Invoke(() =>
                    {
                        obj.Invoices[Counter].Flag2 = String.IsNullOrEmpty(Invoice.Cai) ? "red" : "green";
                        dtgParent.SelectedIndex = Counter;
                        if (dtgParent.SelectedItem != null)
                            dtgParent.ScrollIntoView(dtgParent.SelectedItem);
                    });
                    Counter++;
                    pgbUpdate(Counter);
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            if (!String.IsNullOrEmpty(RetVal))
            {
                RetValHeader = "LOS SIGUIENTES COMPROBANTES QUEDARON PENDIENTES";
            }
            return RetVal;
        }
        #endregion
    }
}
