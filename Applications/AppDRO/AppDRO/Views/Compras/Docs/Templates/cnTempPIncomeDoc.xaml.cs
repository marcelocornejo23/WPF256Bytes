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
    public partial class cnTempPIncomeDoc : Wpf256.cnDocTem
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
            ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                objDat = objDocIC.Income;
                _oEntContext = objDat;
                SetDataGrid();
                SetCtrEnabled(false, false);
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
                    }
                    if (SupplierID == 0 || AgentID==0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR EL PROVEEDOR Y EL AGENTE SANITARIO");
                    }
                    else
                    {
                        string Condition = "StdID=''";
                        Condition += " and SupplierID=" + SupplierID.ToString();
                        //if (AgentID != 0) Condition += " and AgentID=" + AgentID.ToString();
                        oBiz = new BrlDRO.Compras.brDocsIncomes();
                        Search(Condition);
                        IngStd.IsEnabled = true;
                    }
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
            if (ucp != null)
            {

                objDat = (EdlDRO.Compras.cmIncome)_oEntCollection[ItemIndex];
                UpdData();
                _oEntContext = objDat;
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
