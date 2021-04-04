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
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class wiWorkDevolutions : Window
    {
        public wiWorkDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            PrinterRem.UpdList(PrinterRem.cboParameter);
            PrinterLab.UpdList(PrinterLab.cboParameter);
        }
        #endregion

        #region SetDataContext
        public void SetDataContext(Edl256.cmBaseINPC obj)
        {
            this.DataContext = obj;
        }
        #endregion

        #region BtnBack_Click
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA CANCELAR EL PROCESO DE IMPRESION") == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
        #endregion

        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)DataContext;
            BrlDRO.brServiceTypes oBrl = new BrlDRO.brServiceTypes();
            EdlDRO.enServiceType oSrv = oBrl.GetServiceType(obj.ShipTypeID, obj.ColdType,
                obj.Priority == 1 ? true : false, obj.CarrierID, Wpf256.bcApplication._UserLog);
            obj.SetPackage(oSrv.ServiceTypeID, oSrv.ServiceCode);
        }
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
