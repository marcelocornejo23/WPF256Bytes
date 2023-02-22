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

namespace AppDRO
{
    public partial class cnTempPTenderDoc : UserControl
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
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                Edl256.cmDocs objDoc = (Edl256.cmDocs)ucp.DataContext;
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