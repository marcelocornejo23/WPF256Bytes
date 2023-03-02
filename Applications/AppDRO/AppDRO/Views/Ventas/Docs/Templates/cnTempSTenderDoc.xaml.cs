using Brl256;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnTempSTenderDoc : Wpf256.cnDocTemplate
    {
        private EdlDRO.Ventas.cmTender objDat;
        public cnTempSTenderDoc()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                ucParent = Wpf256.ControlsHelper.FindParentcnINPC(this);
                objDoc = (Edl256.cmDocs)ucp.DataContext;
                if (objDoc != null)
                {
                    switch (objDoc.DocTyp)
                    {
                        case "PV":
                            EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                            objDat = objDocPV.Tender;
                            break;
                        case "RV":
                            EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                            objDat = objDocRV.Tender;
                            break;
                        case "FV":
                            EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                            objDat = objDocFV.Tender;
                            break;
                    }
                    this.DataContext = objDat;
                }
            }
        }
        #endregion

        #region BtnSearch_Click
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int CustomerID = 0;
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    switch (objDoc.DocTyp)
                    {
                        case "PV":
                            EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                            CustomerID = objDocPV.CustomerID;
                            break;
                        case "RV":
                            EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                            CustomerID = objDocRV.CustomerID;
                            break;
                        case "FV":
                            EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                            CustomerID = objDocFV.CustomerID;
                            break;
                    }
                    string Condition = "StdID=''";
                    if (CustomerID != 0) Condition += " and CustomerID=" + CustomerID.ToString();
                    if (objDat.TenderTypeID != 0) Condition += " and TenderTypeID=" + objDat.TenderTypeID.ToString();
                    if (!string.IsNullOrEmpty(objDat.TenderNum)) Condition += " and TenderNum='" + objDat.TenderNum.ToString().Trim() + "'";
                    oBiz = new BrlDRO.Ventas.brDocsTenders();
                    Search(Condition);
                    BtnSearch.IsEnabled = _oEntCollection.Count != 0 ? false : true;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ItemShow
        public override void ItemShow(int ItemIndex)
        {
            objDat = (EdlDRO.Ventas.cmTender)_oEntCollection[ItemIndex];
            this.DataContext = objDat;
            switch (objDoc.DocTyp)
            {
                case "PV":
                    EdlDRO.Ventas.cmDocOrder objDocPV = new EdlDRO.Ventas.cmDocOrder();
                    objDocPV.Tender = objDat;
                    objDocPV.DesTyp = objDat.DocTyp;
                    objDocPV.DesID = objDat.DocID;
                    objDocPV.CustomerID = objDat.CustomerID;
                    objDocPV.CustInvID = objDat.CustInvID;
                    objDocPV.CustPayID = objDat.CustPayID;
                    objDocPV.CustomerName = objDat.CustomerName;
                    objDocPV.InvTypeID = objDat.InvTypeID;
                    objDocPV.FacTypeID = objDat.FacTypeID;
                    objDocPV.FacItemID = objDat.FacItemID;
                    objDocPV.PayTypeID = objDat.PayTypeID;
                    objDocPV.PayMethID = objDat.PayMethID;
                    objDocPV.DaysDue = objDat.DaysDue;
                    objDocPV.DaysVal = objDat.DaysVal;
                    objDocPV.SPersonID = objDat.SPersonID;
                    objDocPV.DecPrice = objDat.DecPrice;
                    objDocPV.StockID = objDat.StockID;
                    //(EdlDRO.Ventas.cmDocOrder)ucParent.DataContext;
                    ucParent._oEntContext = new EdlDRO.Ventas.cmDocOrder();
                    ucParent._oEntCollection.Clear();
                    ucParent._oEntCollection.Add(objDocPV);
                    break;
                case "RV":
                    EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucParent.DataContext;
                    objDocRV.Tender = objDat;
                    break;
                case "FV":
                    EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucParent.DataContext;
                    objDocFV.Tender = objDat;
                    break;
            }
            //foreach (AppERP.ccCboCustomers ctrl in Wpf256.ControlsHelper.FindLogicalChildren<AppERP.ccCboCustomers>(ucParent))
            //{
            //    ctrl.UpdList(objDat.CustomerID);
            //    break;
            //}
        }
        #endregion
    }
}
