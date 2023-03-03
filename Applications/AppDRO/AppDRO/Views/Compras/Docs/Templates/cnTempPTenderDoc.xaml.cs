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
    public partial class cnTempPTenderDoc : Wpf256.cnDocTemplate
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
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                ucParent = Wpf256.ControlsHelper.FindParentcnINPC(this);
                objDoc = (Edl256.cmDocs)ucp.DataContext;
                if (objDoc != null)
                {
                    switch (objDoc.DocTyp)
                    {
                        case "OC":
                            EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucParent.DataContext;
                            if (objDocOC.DesID != 0 && objDocOC.Tender.DocID == 0)
                                UpdTemplate(objDocOC.DesID);
                            SerachEnabled = objDocOC.DesID == 0 ? true : false;
                            objDat = objDocOC.Tender;
                            break;
                        case "PC":
                            EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucParent.DataContext;
                            if (objDocPC.DesID != 0 && objDocPC.Tender.DocID == 0)
                                UpdTemplate(objDocPC.DesID);
                            objDat = objDocPC.Tender;
                            break;
                    }
                    SetSearch(SerachEnabled);
                    SetCtrEnabled(SerachEnabled);
                }
            }
        }
        #endregion

        #region btnSearch_Click
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string Condition = "StdID=''";
                if (objDat.CustomerID != 0) Condition += " and CustomerID=" + objDat.CustomerID.ToString();
                if (objDat.TenderTypeID != 0) Condition += " and TenderTypeID=" + objDat.TenderTypeID.ToString();
                if (!string.IsNullOrEmpty(objDat.TenderNum)) Condition += " and TenderNum='" + objDat.TenderNum.ToString().Trim() + "'";
                oBiz = new BrlDRO.Ventas.brDocsTenders();
                Search(Condition);
                btnSearch.IsEnabled = _oEntCollection.Count != 0 ? false : true;
                SetCtrEnabled(btnSearch.IsEnabled);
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
            if (Enabled)
            {
                SetDataGrid();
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

        #region ItemShow
        public override void ItemShow(int ItemIndex)
        {
            objDat = (EdlDRO.Ventas.cmTender)_oEntCollection[ItemIndex];
            this.DataContext = objDat;
            switch (objDoc.DocTyp)
            {
                case "OC":
                    EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucParent.DataContext;
                    objDocOC.Tender = objDat;
                    objDocOC.DesTyp = objDat.DocTyp;
                    objDocOC.DesID = objDat.DocID;
                    objDocOC.DecPrice = objDat.DecPrice;
                    objDocOC.StockID = objDat.StockID;
                    break;
                case "PC":
                    EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucParent.DataContext;
                    objDocPC.Tender = objDat;
                    objDocPC.DesTyp = objDat.DocTyp;
                    objDocPC.DesID = objDat.DocID;
                    objDocPC.DecPrice = objDat.DecPrice;
                    objDocPC.StockID = objDat.StockID;
                    break;
            }
        }
        #endregion

        #region UpdTemplate
        public override void UpdTemplate(int DocID)
        {
            try
            {
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    ucParent = Wpf256.ControlsHelper.FindParentcnINPC(this);
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        objDat = new EdlDRO.Ventas.cmTender();
                        oBiz = new BrlDRO.Ventas.brDocsTenders();
                        string Condition = "DocID=" + DocID.ToString();
                        List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                        int ItemCount = oBiz.GetData(oCollection, Condition, bcApplication._UserLog);
                        if (ItemCount > 0)
                            objDat = (EdlDRO.Ventas.cmTender)oCollection[0];
                        switch (objDoc.DocTyp)
                        {
                            case "OC":
                                EdlDRO.Compras.cmDocOrder objDocOC = (EdlDRO.Compras.cmDocOrder)ucParent.DataContext;
                                objDocOC.Tender = objDat;
                                break;
                            case "PC":
                                EdlDRO.Compras.cmDocQuoteRequest objDocPC = (EdlDRO.Compras.cmDocQuoteRequest)ucParent.DataContext;
                                objDocPC.Tender = objDat;
                                break;
                        }
                        this.DataContext = objDat;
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