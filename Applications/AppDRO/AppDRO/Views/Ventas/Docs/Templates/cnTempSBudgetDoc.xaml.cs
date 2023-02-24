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

namespace AppDRO
{
    public partial class cnTempSBudGetDoc : UserControl
    {
        Edl256.cmDocs objDoc;
        private EdlDRO.Ventas.cmBudGet objDat;
        public cnTempSBudGetDoc()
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
                            objDat = objDocPV.BudGet;
                            break;
                        case "RV":
                            EdlDRO.Ventas.cmDocDispatchNote objDocRV = (EdlDRO.Ventas.cmDocDispatchNote)ucp.DataContext;
                            objDat = objDocRV.BudGet;
                            break;
                        case "FV":
                            EdlDRO.Ventas.cmDocInvoice objDocFV = (EdlDRO.Ventas.cmDocInvoice)ucp.DataContext;
                            objDat = objDocFV.BudGet;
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
                int a = 1;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}
