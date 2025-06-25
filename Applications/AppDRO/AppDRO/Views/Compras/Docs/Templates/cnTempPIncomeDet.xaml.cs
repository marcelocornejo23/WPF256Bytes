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
    public partial class cnTempPIncomeDet : Wpf256.ucDocTem
    {
        private EdlDRO.Compras.cmIncome objDat;
        public cnTempPIncomeDet()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    Edl256.cmDocs objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        switch (objDoc.DocTyp)
                        {
                            case "IC":
                                EdlDRO.Compras.cmDocReceiving objDocIC = (EdlDRO.Compras.cmDocReceiving)ucp.DataContext;
                                objDat = objDocIC.Income;
                                break;
                            case "RC":
                                EdlDRO.Compras.cmDocDispatchNote objDocRC = (EdlDRO.Compras.cmDocDispatchNote)ucp.DataContext;
                                objDat = objDocRC.Income;
                                break;
                        }
                        DataContext = objDat;
                    }
                }
                oEntity = (EdlDRO.Compras.cmIncome)DataContext;
                oBiz = new BrlDRO.Compras.brDocIncomes();
            }
            catch { }
        }
        #endregion
    }
}
