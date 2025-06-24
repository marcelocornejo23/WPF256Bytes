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
    public partial class cnTempPIncomeDoc : Wpf256.cnDocTemplate
    {
        private EdlDRO.Compras.cmIncome objDat;
        public cnTempPIncomeDoc()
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
                        case "IC":
                            EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                            SerachEnabled = objDocIC.IngID == 0 ? true : false;
                            if (objDocIC.IngID != 0 && objDocIC.Income.DocID == 0)
                                UpdTemplate(objDocIC.IngID);
                            else
                            {
                                objDat = objDocIC.Income;
                                DataContext = objDat;
                            }
                            break;
                        case "PC":
                            EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                            SerachEnabled = objDocRC.IngID == 0 ? true : false;
                            if (objDocRC.IngID != 0 && objDocRC.Income.DocID == 0)
                                UpdTemplate(objDocRC.IngID);
                            else
                            {
                                objDat = objDocRC.Income;
                                DataContext = objDat;
                            }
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
                if (ucp != null)
                {
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "IC":
                                EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                                objDat = objDocIC.Income;
                                objDat.SupplierID = objDocIC.SupplierID;
                                objDat.AgentID = objDocIC.AgentID;
                                break;
                            case "RC":
                                EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                                objDat = objDocRC.Income;
                                objDat.SupplierID = objDocRC.SupplierID;
                                objDat.AgentID = objDocRC.AgentID;
                                break;
                        }
                        string Condition = "StdID=''";
                        if (objDat.SupplierID != 0) Condition += " and SupplierID=" + objDat.SupplierID.ToString();
                        //if (objDat.AgentID != 0) Condition += " and AgentID=" + objDat.AgentID.ToString();
                        oBiz = new BrlDRO.Compras.brDocsIncomes();
                        Search(Condition);
                        //btnSearch.IsEnabled = _oEntCollection.Count != 0 ? false : true;
                        SetCtrEnabled(btnSearch.IsEnabled);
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
            if (Enabled)
            {
                SetDataGrid();
                btnSearch.Visibility = Visibility.Visible;
                CarrierID.Visibility = Visibility.Visible;
            }
            else
            {
                btnSearch.Visibility = Visibility.Collapsed;
                CarrierID.Visibility = Visibility.Collapsed;
            }
        }
        #endregion

        #region ItemShow
        public override void ItemShow(int ItemIndex)
        {
            if (ucp != null)
            {
                objDat = (EdlDRO.Compras.cmIncome)_oEntCollection[ItemIndex];
                DataContext = objDat;
                CarrierID.UpdList(objDat.CarrierID);

                switch (objDoc.DocTyp)
                {
                    case "IC":
                        EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                        objDocIC.Income = objDat;
                        objDocIC.IngID = objDat.DocID;
                        objDocIC.CarrierID = objDat.CarrierID;
                        objDocIC.Boxes = objDat.Boxes;  
                        break;
                    case "RC":
                        EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                        objDocRC.Income = objDat;
                        objDocRC.IngID = objDat.DocID;
                        objDocRC.CarrierID = objDat.CarrierID;
                        objDocRC.Boxes = objDat.Boxes;
                        break;
                }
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
                        objDat = new EdlDRO.Compras.cmIncome();
                        oBiz = new BrlDRO.Ventas.brDocsTenders();
                        string Condition = "DocID=" + DocID.ToString();
                        List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                        int ItemCount = oBiz.GetData(oCollection, Condition, bcApplication._UserLog);
                        if (ItemCount > 0)
                            objDat = (EdlDRO.Compras.cmIncome)oCollection[0];
                        switch (objDoc.DocTyp)
                        {
                            case "IC":
                                EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                                objDocIC.Income = objDat;
                                break;
                            case "RC":
                                EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                                objDocRC.Income = objDat;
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
