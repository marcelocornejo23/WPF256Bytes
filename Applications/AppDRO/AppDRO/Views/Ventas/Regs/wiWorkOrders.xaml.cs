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
    public partial class wiWorkOrders : Window
    {
        public wiWorkOrders()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            PrinterInv.UpdList(PrinterInv.cboParameter);
            PrinterRem.UpdList(PrinterRem.cboParameter);
            PrinterLab.UpdList(PrinterLab.cboParameter);
        }
        #endregion

        public void SetDataContext(Edl256.cmBaseINPC obj)
        {
            this.DataContext = obj;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {

        }
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            //EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            //if (obj.WarehID == 0)
            //{
            //    obj.Quantity = 0;
            //}
        }

        private void dtgWorkDocs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgWorkDocs.SelectedIndex > -1 & !dtgWorkDocs.IsReadOnly)
            {
                EdlDRO.Ventas.dgWorkDoc obj = (EdlDRO.Ventas.dgWorkDoc)dtgWorkDocs.Items[dtgWorkDocs.SelectedIndex];
                if (obj != null)
                {
                    dtgWorkDocs.Columns[5].IsReadOnly = obj.ReadOnlyCop1;
                    dtgWorkDocs.Columns[6].IsReadOnly = obj.ReadOnlyCop2;
                    dtgWorkDocs.Columns[7].IsReadOnly = obj.ReadOnlyCop3;
                    dtgWorkDocs.Columns[8].IsReadOnly = obj.ReadOnlyCop4;
                }
            }
        }
    }
}
