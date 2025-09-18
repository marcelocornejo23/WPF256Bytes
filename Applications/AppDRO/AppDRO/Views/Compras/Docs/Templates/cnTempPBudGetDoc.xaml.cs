using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial class cnTempPBudGetDoc : Wpf256.cnDocEnt
    {
        private EdlDRO.Ventas.cmBudGet objDat;
        public cnTempPBudGetDoc()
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
                            if (objDocOC.DesID != 0 && objDocOC.BudGet.DocID == 0)
                                UpdTemplate(objDocOC.DesID);
                            else
                            {
                                objDat = objDocOC.BudGet;
                                DataContext = objDat;
                            }
                            break;
                        case "PC":
                            EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                            DesID = objDocPC.DesID;
                            if (objDocPC.DesID != 0 && objDocPC.BudGet.DocID == 0)
                                UpdTemplate(objDocPC.DesID);
                            else
                            {
                                objDat = objDocPC.BudGet;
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
                                objDat = objDocOC.BudGet;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                                objDat = objDocPC.BudGet;
                                break;
                        }
                        string Condition = "StdID=''";
                        if (objDat.CustomerID != 0) Condition += " and CustomerID=" + objDat.CustomerID.ToString();
                        if (objDat.DocID != 0) Condition += " and DocID=" + objDat.DocID.ToString();
                        if (!string.IsNullOrEmpty(objDat.PurchaseOrder)) Condition += " and PurcharseOrder='" + objDat.PurchaseOrder.ToString().Trim() + "'";
                        oBiz = new BrlDRO.Ventas.brDocsBudGets();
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
                DataContext = new EdlDRO.Ventas.cmBudGet();
                objDat = (EdlDRO.Ventas.cmBudGet)DataContext;
                if (ucp != null)
                {
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)objDoc;
                                objDocOC.BudGet = objDat;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)objDoc;
                                objDocPC.BudGet = objDat;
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
                objDat = (EdlDRO.Ventas.cmBudGet)_oEntCollection[ItemIndex];
                DataContext = objDat;
                CustomerID.UpdList(objDat.CustomerID);
                switch (objDoc.DocTyp)
                {
                    case "OC":
                        EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucp.DataContext;
                        objDocOC.BudGet = objDat;
                        objDocOC.DesTyp = objDat.DocTyp;
                        objDocOC.DesID = objDat.DocID;
                        objDocOC.DecPrice = objDat.DecPrice;
                        objDocOC.StockID = objDat.StockID;
                        break;
                    case "PC":
                        EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucp.DataContext;
                        objDocPC.BudGet = objDat;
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
                        objDat = new EdlDRO.Ventas.cmBudGet();
                        oBiz = new BrlDRO.Ventas.brDocsBudGets();
                        string Condition = "DocID=" + DocID.ToString();
                        List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                        int ItemCount = oBiz.GetData(oCollection, Condition, bcApplication._UserLog, 0);
                        if (ItemCount > 0)
                            objDat = (EdlDRO.Ventas.cmBudGet)oCollection[0];
                        switch (objDoc.DocTyp)
                        {
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)objDoc;
                                objDocOC.BudGet = objDat;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)objDoc;
                                objDocPC.BudGet = objDat;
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
