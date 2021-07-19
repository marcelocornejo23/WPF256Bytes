using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class wiWorkSDevRejected : Window
    {
        EdlDRO.Ventas.cmRegDevRejected objReg;
        public Wpf256.cnRegs cnReg;
        private string Copies = "";
        public wiWorkSDevRejected()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objReg = (EdlDRO.Ventas.cmRegDevRejected)DataContext;
            objReg.DevRejected.Update(x => x.Copies = Copies);
            PrinterDoc.UpdList(PrinterDoc.cboParameter);
            PrinterLab.UpdList(PrinterLab.cboParameter);
        }
        #endregion

        #region SetDataContext
        public void SetDataContext(Edl256.cmBaseINPC obj)
        {
            this.DataContext = obj;
        }
        #endregion

        #region btnFinalize_Click
        private void btnFinalize_Click(object sender, RoutedEventArgs e)
        {
            if (objReg.Package.PackID == 0)
            {
                if (Wpf256.CustomControls.TaskDialog.ShowPassword(cnReg, "DEBE GENERAR LA ETIQUETA DE DESPACHO", "INGRESE SU PASSWORD PARA CANCELAR EL PROCESO", true))
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
        #endregion

        #region bntLabel_Click
        private void btnLabel_Click(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region btnPrint_Click
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            string Copies = "";
            foreach (EdlDRO.Ventas.dgDevRejected item in objReg.DevRejected.Where(x => !String.IsNullOrWhiteSpace(x.Copies)))
            {
                Copies = item.Copies;
                break;
            }
            if (string.IsNullOrEmpty(Copies))
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("IMPRESION CANCELADA", "NO SE SELECCIONO NINGUN COMPROBANTE");
            }
            else
                cnReg.PrintDoc();
        }
        #endregion
    }
}
