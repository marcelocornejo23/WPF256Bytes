using BrlDRO.Compras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnTempPTenderDoc : Wpf256.cnDocEnt
    {
        private EdlDRO.Ventas.cmTender objDat;
        public cnTempPTenderDoc()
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
                        case "OC":
                            EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucp.DataContext;
                            DesID = objDocOC.DesID;
                            if (objDocOC.DesID != 0 && objDocOC.Tender.DocID == 0)
                                UpdTemplate(objDocOC.DesID);
                            else
                            {
                                objDat = objDocOC.Tender;
                                DataContext = objDat;
                            }
                            break;
                        case "PC":
                            EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                            DesID = objDocPC.DesID;
                            if (objDocPC.DesID != 0 && objDocPC.Tender.DocID == 0)
                                UpdTemplate(objDocPC.DesID);
                            else
                            {
                                objDat = objDocPC.Tender;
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
                if (ucp != null)
                {
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucp.DataContext;
                                objDat = objDocOC.Tender;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                                objDat = objDocPC.Tender;
                                break;
                        }
                        string Condition = "StdID=''";
                        if (objDat.CustomerID != 0) Condition += " and CustomerID=" + objDat.CustomerID.ToString();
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
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)objDoc;
                                objDocOC.Tender = objDat;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)objDoc;
                                objDocPC.Tender = objDat;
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

        #region SetSearch
        public override void SetSearch(bool Enabled)
        {
            SetDataGrid();
        }
        #endregion

        #region ItemShow
        public override void ItemShow(int ItemIndex)
        {
            if (ucp != null)
            {
                objDat = (EdlDRO.Ventas.cmTender)_oEntCollection[ItemIndex];
                DataContext = objDat;
                CustomerID.UpdList(objDat.CustomerID);
                switch (objDoc.DocTyp)
                {
                    case "OC":
                        EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucp.DataContext;
                        objDocOC.Tender = objDat;
                        objDocOC.DesTyp = objDat.DocTyp;
                        objDocOC.DesID = objDat.DocID;
                        objDocOC.DecPrice = objDat.DecPrice;
                        objDocOC.StockID = objDat.StockID;
                        break;
                    case "PC":
                        EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                        objDocPC.Tender = objDat;
                        objDocPC.DesTyp = objDat.DocTyp;
                        objDocPC.DesID = objDat.DocID;
                        objDocPC.DecPrice = objDat.DecPrice;
                        objDocPC.StockID = objDat.StockID;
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
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)objDoc;
                                objDocOC.Tender = objDat;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)objDoc;
                                objDocPC.Tender = objDat;
                                break;
                        }
                        DataContext = objDat;
                        CustomerID.UpdList(objDat.CustomerID);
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