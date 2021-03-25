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

        }
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {

        }

        //private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        //{
        //    //EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
        //    //if (obj.WarehID == 0)
        //    //{
        //    //    obj.Quantity = 0;
        //    //}
        //}

        private void dtgWorkDocs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgWorkDocs.SelectedIndex > -1 & !dtgWorkDocs.IsReadOnly)
            {
                EdlDRO.Ventas.dgWorkDoc obj = (EdlDRO.Ventas.dgWorkDoc)dtgWorkDocs.Items[dtgWorkDocs.SelectedIndex];
                if (obj != null)
                {
                    if (dtgWorkDocs.Columns.Count >= 5)
                        dtgWorkDocs.Columns[5].IsReadOnly = obj.ReadOnlyCop1;
                    if (dtgWorkDocs.Columns.Count >= 6)
                        dtgWorkDocs.Columns[6].IsReadOnly = obj.ReadOnlyCop2;
                    if (dtgWorkDocs.Columns.Count >= 7)
                        dtgWorkDocs.Columns[7].IsReadOnly = obj.ReadOnlyCop3;
                    if (dtgWorkDocs.Columns.Count >= 8)
                        dtgWorkDocs.Columns[8].IsReadOnly = obj.ReadOnlyCop4;
                }
            }
        }
    }
}
