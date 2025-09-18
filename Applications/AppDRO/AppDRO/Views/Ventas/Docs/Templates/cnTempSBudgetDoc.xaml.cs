using BrlDRO.Compras;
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
    public partial class cnTempSBudGetDoc : Wpf256.cnDocEnt
    {
        private EdlDRO.Ventas.cmBudGet objDat;
        public cnTempSBudGetDoc()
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
                            if (objDocPV.DesID != 0 && objDocPV.BudGet.DocID == 0)
                                UpdTemplate(objDocPV.DesID);
                            else
                            {
                                objDat = objDocPV.BudGet;
                                DataContext = objDat;
                            }
                            break;
                        case "RV":
                            EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                            DesID = objDocRV.DesID;
                            if (objDocRV.DesID != 0 && objDocRV.BudGet.DocID == 0)
                                UpdTemplate(objDocRV.DesID);
                            else
                            {
                                objDat = objDocRV.BudGet;
                                DataContext = objDat;
                            }
                            break;
                        case "FV":
                            EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                            DesID = objDocFV.DesID;
                            if (objDocFV.DesID != 0 && objDocFV.BudGet.DocID == 0)
                                UpdTemplate(objDocFV.DesID);
                            else
                            {
                                objDat = objDocFV.BudGet;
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
                    if (objDat.CustomerID != 0) CustomerID = objDat.CustomerID;
                    if (CustomerID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL CLIENTE");
                    }
                    else
                    {
                        string Condition = "StdID=''";
                        if (CustomerID != 0) Condition += " and CustomerID=" + CustomerID.ToString();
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
                            case "PV":
                                EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                                objDocPV.BudGet = objDat;
                                break;
                            case "RV":
                                EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                                objDocRV.BudGet = objDat;
                                break;
                            case "FV":
                                EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                                objDocFV.BudGet = objDat;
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
                switch (objDoc.DocTyp)
                {
                    case "PV":
                        EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                        objDocPV.BudGet = objDat;
                        objDocPV.DesTyp = objDat.DocTyp;
                        objDocPV.DesID = objDat.DocID;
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
                            case "PV":
                                EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)objDoc;
                                objDocPV.BudGet = objDat;
                                break;
                            case "RV":
                                EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)objDoc;
                                objDocRV.BudGet = objDat;
                                break;
                            case "FV":
                                EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)objDoc;
                                objDocFV.BudGet = objDat; ;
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
