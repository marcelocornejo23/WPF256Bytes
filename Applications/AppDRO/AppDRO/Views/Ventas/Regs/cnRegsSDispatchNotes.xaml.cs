using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnRegsSDispatchNotes : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegDispatchNote objReg;
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        public cnRegsSDispatchNotes()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegDispatchNote();
            EdlDRO.Ventas.cmRegDispatchNote def = new EdlDRO.Ventas.cmRegDispatchNote();
            Edl256.InpcHelper.ResetProperties(def);
            def.DateEnd = DateTime.Now;
            def.EmpresaIvaID = bcApplication.IvaID;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegDispatchNote)_oEntContext;
            dtgParent.ItemsSource = objReg.DispatchNotes;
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
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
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
            if (String.IsNullOrEmpty(objReg.PrinterDoc))
                PrinterDoc.UpdList(PrinterDoc.cboParameter);
            BrlDRO.brRegSDispacthNotes oBrl = new BrlDRO.brRegSDispacthNotes();
            try
            {
                pgbBegin(10);
                pgbUpdate(2);
                oBrl.GetDispatchNotes(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(4);
                if (objReg.DispatchNotes.Count != 0)
                {
                    BrlERP.brParameters oBip = new BrlERP.brParameters();
                    objReg.Parameters = (EdlERP.enParameters)oBip.GetParameters("1FVFC");
                    EdlERP.enParameters par = (EdlERP.enParameters)objReg.Parameters;
                    objReg.wsAfipFElect = par.wsAfipFElect;
                    objReg.IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                    objReg.IvaTasas = par.IvaTasas;
                    objReg.Taxes = par.Taxes;
                    oBip = null;
                    pgbUpdate(6);
                    BrlERP.brPerIngBrutos oBiz = new BrlERP.brPerIngBrutos();
                    List<Edl256.enKey> oKeyCollection = new List<Edl256.enKey>();
                    oKeyCollection.AddRange(objReg.DispatchNotes.GroupBy(x => x.CustInvID).Select(y => new Edl256.enKey { KeyID = y.First().CustInvID }).ToList());
                    objReg.PerIBCust = oBiz.GetData(oKeyCollection, Wpf256.bcApplication._UserLog);
                    oBiz = null;
                    pgbUpdate(8);
                    objReg.SetDispatchNotes();
                }
                pgbUpdate(9);
                pgbEnd();
                if (objReg.DispatchNotes.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON REMITOS PENDIENTES PARA FACTURAR");
                }
                else
                {
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    InvTypeID.IsEnabled = false;
                    CustomerID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    BeginWorkOrder();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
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
                if (columnHeader.Content.ToString() == "SEL")
                {
                    objReg.IsSelected = !objReg.IsSelected;
                    objReg.DispatchNotes.Update(x => x.IsSelected = objReg.IsSelected);
                }
            }
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgParent.SelectedIndex;
            if (i > -1)
            {
                objReg.DispatchNotes[i].IsSelected = !objReg.DispatchNotes[i].IsSelected;
            }
        }
        #endregion

        #region BeginWorkOrder
        public void BeginWorkOrder()
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (objReg.DispatchNotes.Where(x => x.IsSelected).ToList().Count == 0)
            {
                RetVal = "NO SE HA SELECCIONADO NINGUN REMITO PARA FACTURAR";
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                objReg.SetInvoices();
                AfipAutorizar();
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                oBrl.UpdWorkOrdersInv(objReg.Invoices.Where(x => !String.IsNullOrEmpty(x.Cai)).ToList(), 
                    Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        #region AfipAutorizar
        private void AfipAutorizar()
        {
            foreach (EdlDRO.Ventas.rgDocInvoice item in objReg.Invoices.Where(x => x.DocNum == 0))
            {
                item.AfipError = GetAutorizacion(item);
            }
        }
        private string GetAutorizacion(EdlDRO.Ventas.rgDocInvoice objDoc)
        {
            string RetVal = "";
            if (objReg.wsAfipFElect)
            {
                try
                {
                    if (objDoc.AsocDocNum == 0) objDoc.ResetAsocDoc();
                    BrlERP.Afip.brFacElect oBrl = new BrlERP.Afip.brFacElect();
                    objDoc.CbteTipo = oBrl.GetCbteTipo(objDoc.FCE == null ? false : (bool)objDoc.FCE, objDoc.DocLet, objDoc.Doc);
                    if (String.IsNullOrEmpty(objDoc.Cai))
                    {
                        RetVal = oBrl.Autorizar(objDoc, _wsAfipParams, Wpf256.bcApplication.Service,
                            Wpf256.bcApplication.AfipTesting, Wpf256.bcApplication._UserLog);
                    }
                    oBrl = null;
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

