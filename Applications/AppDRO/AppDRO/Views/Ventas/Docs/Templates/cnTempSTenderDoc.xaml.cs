using Brl256;
using System;
using System.Collections.Generic;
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

namespace AppDRO
{
    public partial class cnTempSTenderDoc : UserControl
    {
        private Edl256.cmDocs objDoc;
        private EdlDRO.Ventas.cmTender objDat;
        public cnTempSTenderDoc()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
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
                    BrlDRO.Ventas.brDocsTenders oBiz = new BrlDRO.Ventas.brDocsTenders();
                    List<Edl256.cmBaseINPC> oCollection = new List<Edl256.cmBaseINPC>();
                    oBiz.GetData(oCollection, Condition, Wpf256.bcApplication._UserLog);
                    if (oCollection.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA LICITACION");
                    }
                    else
                    {
                        objDat = (EdlDRO.Ventas.cmTender)oCollection[0];
                        this.DataContext = objDat;
                        switch (objDoc.DocTyp)
                        {
                            case "PV":
                                EdlDRO.Ventas.cmDocOrder objDocPV = (EdlDRO.Ventas.cmDocOrder)ucp.DataContext;
                                objDocPV.Tender = objDat;
                                if (CustomerID == 0)
                                {
                                    objDocPV.CustomerID = objDat.CustomerID;
                                    objDocPV.CustInvID = objDat.CustInvID;  
                                    objDocPV.CustPayID = objDat.CustPayID;  
                                    objDocPV.CustomerName= objDat.CustomerName; 
                                    objDocPV.InvTypeID = objDat.InvTypeID;  
                                    objDocPV.FacTypeID = objDat.FacTypeID;
                                    objDocPV.FacItemID = objDat.FacItemID;
                                }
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
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}
