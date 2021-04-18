using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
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
        EdlDRO.Compras.cmRegPDevolution objReg;
        public Wpf256.cnRegs cnReg;
        public wiWorkDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objReg = (EdlDRO.Compras.cmRegPDevolution)DataContext;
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
                Wpf256.CustomControls.TaskDialog.ShowWarning("NO PUEDE FINALIZAR ESTE PROCESO", "DEBE GENERAR PRIMERO LA ETIQUETA DE DESPACHO");
            }
            else
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA FINALIZAR") == MessageBoxResult.Yes)
                {
                    this.Close();
                }
            }
        }
        #endregion

        #region bntLabel_Click
        private void btnLabel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                 
                objReg.SetPackage();
                BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(objReg.Package.CarrierID, objReg.Package.ShipTypeID,
                    objReg.Package.ColdType, objReg.Package.Urgent, Wpf256.bcApplication._UserLog);
                objReg.Package.ServiceTypeID = oCod.ServiceTypeID;
                objReg.Package.ServiceTypeName = oCod.Name;
                objReg.Package.ServiceCode = oCod.ServiceCode;
                objReg.Package.PackID = oBrl.UpdPackages(objReg.Package, Wpf256.bcApplication._UserLog);
                //if (objReg.Package.Boxes > 0)
                //{
                //    Reports.Logistica.zplPackage pkg = new Reports.Logistica.zplPackage();
                //    for (int i = 0; i < objReg.Package.Boxes; i++)
                //    {
                //        string zplcommand = pkg.CreateZplCommand(objReg.Package, i + 1);
                //        pkg.SendDataByPrinterName(zplcommand, objReg.PrinterLab);
                //    }
                //}
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnPrint_Click
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            cnReg.PrintDoc();
        }
        #endregion
    }
}
