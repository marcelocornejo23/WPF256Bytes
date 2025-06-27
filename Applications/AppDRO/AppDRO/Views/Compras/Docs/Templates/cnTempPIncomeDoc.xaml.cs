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
            //bool SerachEnabled = true;
            //ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            //if (ucp != null)
            //{
            //    SetSearch(SerachEnabled);
            //    SetCtrEnabled(SerachEnabled);
            //}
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
                                objDat = objDocIC.Income;
                            break;
                        case "RC":
                            EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                            SerachEnabled = objDocRC.IngID == 0 ? true : false;
                            if (objDocRC.IngID != 0 && objDocRC.Income.DocID == 0)
                                UpdTemplate(objDocRC.IngID);
                            else
                                objDat = objDocRC.Income;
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
                    int SupplierID = 0;
                    int AgentID = 0;
                    objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "IC":
                                EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                                SupplierID = objDocIC.SupplierID;
                                AgentID = objDocIC.AgentID;
                                break;
                            case "RC":
                                EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                                SupplierID = objDocRC.SupplierID;
                                AgentID = objDocRC.AgentID;
                                break;
                        }
                        string Condition = "StdID=''";
                        if (SupplierID != 0) Condition += " and SupplierID=" + SupplierID.ToString();
                        //if (AgentID != 0) Condition += " and AgentID=" + AgentID.ToString();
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
            }
        }
        #endregion

        #region ItemShow
        public override void ItemShow(int ItemIndex)
        {
            if (ucp != null)
            {

                objDat = (EdlDRO.Compras.cmIncome)_oEntCollection[ItemIndex];
                UpdData();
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
                        oBiz = new BrlDRO.Compras.brDocsIncomes();
                        string Condition = "DocID=" + DocID.ToString();
                        List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                        int ItemCount = oBiz.GetData(oCollection, Condition, bcApplication._UserLog);
                        if (ItemCount > 0)
                            objDat = (EdlDRO.Compras.cmIncome)oCollection[0];
                        UpdData();
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region UpdData
        private void UpdData()
        {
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
            CarrierID.UpdList(objDat.CarrierID);
        }
        #endregion
    }
}
