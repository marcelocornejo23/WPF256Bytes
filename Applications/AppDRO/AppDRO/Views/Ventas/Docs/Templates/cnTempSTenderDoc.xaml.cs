using Brl256;
using BrlDRO.Compras;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography;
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
    public partial class cnTempSTenderDoc : Wpf256.cnDocEnt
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
            bool SerachEnabled = false;
            ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                objDoc = (Edl256.cmDocs)ucp.DataContext;
                if (objDoc != null)
                {
                    switch (objDoc.DocTyp)
                    {
                        case "PV":
                            EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                            DesID = objDocPV.DesID;
                            if (objDocPV.DesID != 0 && objDocPV.Tender.DocID == 0)
                                UpdTemplate(objDocPV.DesID);
                            else
                            {
                                objDat = objDocPV.Tender;
                                DataContext = objDat;
                            }
                            break;
                        case "RV":
                            EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                            DesID = objDocRV.DesID;
                            if (objDocRV.DesID != 0 && objDocRV.Tender.DocID == 0)
                                UpdTemplate(objDocRV.DesID);
                            else
                            {
                                objDat = objDocRV.Tender;
                                DataContext = objDat;
                            }
                            break;
                        case "FV":
                            EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                            DesID = objDocFV.DesID;
                            if (objDocFV.DesID != 0 && objDocFV.Tender.DocID == 0)
                                UpdTemplate(objDocFV.DesID);
                            else
                            {
                                objDat = objDocFV.Tender;
                                DataContext = objDat;
                            }
                            break;
                    }
                    SerachEnabled = DesID == 0 || objDat.DocID == 0 ? true : false;
                    _oEntContext = objDat;
                    SetSearch(SerachEnabled);
                    SetCtrEnabled(SerachEnabled, SerachEnabled);
                }
            }
        }
        #endregion

        #region btnSearch_Click
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int CustomerID = 0;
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
                    if (CustomerID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL CLIENTE");
                    }
                    else
                    {
                        string Condition = "StdID=''";
                        if (CustomerID != 0) Condition += " and CustomerID=" + CustomerID.ToString();
                        if (objDat.TenderTypeID != 0) Condition += " and TenderTypeID=" + objDat.TenderTypeID.ToString();
                        if (!string.IsNullOrEmpty(objDat.TenderNum)) Condition += " and TenderNum='" + objDat.TenderNum.ToString().Trim() + "'";
                        oBiz = new BrlDRO.Ventas.brDocsTenders();
                        Search(Condition);
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SetSearch
        public override void SetSearch(bool Enabled)
        {
            SetDataGrid();
            if (Enabled)
            {
                btnSearch.Visibility = Visibility.Visible;
                TenderTypeID.Visibility = Visibility.Visible;
                x_TenderTypeID.Visibility = Visibility.Collapsed;
                TenderNum.Margin = new Thickness(190, 0, 10, 0);
            }
            else
            {
                btnSearch.Visibility = Visibility.Collapsed;
                TenderTypeID.Visibility = Visibility.Collapsed;
                x_TenderTypeID.Visibility = Visibility.Visible;
                TenderNum.Margin = new Thickness(220, 0, 10, 0);
            }
        }
        #endregion

        #region btnSearch_MouseRightButtonDown
        private void btnSearch_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                DataContext = new EdlDRO.Ventas.cmTender();
                objDat = (EdlDRO.Ventas.cmTender)DataContext;
                if (ucp != null)
                {
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "PV":
                                EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                                objDocPV.Tender = objDat;
                                break;
                            case "RV":
                                EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                                objDocRV.Tender = objDat;
                                break;
                            case "FV":
                                EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                                objDocFV.Tender = objDat;
                                break;
                        }
                    }
                }
                SetCtrEnabled(true, true);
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
            if (ucp != null)
            {
                objDat = (EdlDRO.Ventas.cmTender)_oEntCollection[ItemIndex];
                DataContext = objDat;
                switch (objDoc.DocTyp)
                {
                    case "PV":
                        EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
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
                        break;
                }
                _oEntContext = objDat;
            }
        }
        #endregion

        #region UpdTemplate
        public override void UpdTemplate(int DocID)
        {
            try
            {
                if (ucp != null)
                {
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        objDat = new EdlDRO.Ventas.cmTender();
                        oBiz = new BrlDRO.Ventas.brDocsTenders();
                        string Condition = "DocID=" + DocID.ToString();
                        List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                        int ItemCount = oBiz.GetData(oCollection, Condition, bcApplication._UserLog, 0);
                        if (ItemCount > 0)
                            objDat = (EdlDRO.Ventas.cmTender)oCollection[0];
                        switch (objDoc.DocTyp)
                        {
                            case "PV":
                                EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)objDoc;
                                objDocPV.Tender = objDat;
                                break;
                            case "RV":
                                EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)objDoc;
                                objDocRV.Tender = objDat;
                                break;
                            case "FV":
                                EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)objDoc;
                                objDocFV.Tender = objDat; ;
                                break;
                        }
                        DataContext = objDat;
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}
