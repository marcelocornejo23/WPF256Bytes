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
        public Wpf256.cnRegs cnReg;
        public wiWorkDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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

        #region BtnFinalize_Click
        private void btnFinalize_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA FINALIZAR") == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
        #endregion

        #region bntLabel_Click
        private void btnLabel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)DataContext;
                obj.SetPackage();
                BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(obj.Package.CarrierID, obj.Package.ShipTypeID,
                    obj.Package.ColdType, obj.Package.Urgent, Wpf256.bcApplication._UserLog);
                obj.Package.ServiceTypeID = oCod.ServiceTypeID;
                obj.Package.ServiceTypeName = oCod.Name;
                obj.Package.ServiceCode = oCod.ServiceCode;
                obj.Package.PackID = oBrl.UpdPackages(obj.Package, Wpf256.bcApplication._UserLog);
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
