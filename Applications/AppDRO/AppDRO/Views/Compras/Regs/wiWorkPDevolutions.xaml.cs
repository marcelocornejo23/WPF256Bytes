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
    public partial class wiWorkPDevolutions : Window
    {
        EdlDRO.Compras.cmRegDevolution objReg;
        public Wpf256.cnRegs cnReg;
        private string Copies = "";
        public wiWorkPDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objReg = (EdlDRO.Compras.cmRegDevolution)DataContext;
            objReg.Devolutions.Update(x => x.Copies = Copies);
            PrinterDoc.UpdList(cnReg.MenuID, PrinterDoc.cboParameter);
            PrinterLab.UpdList(cnReg.MenuID, PrinterLab.cboParameter);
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
            if (String.IsNullOrEmpty(objReg.PrinterLab) & objReg.dgBoxLabel[0].Boxes > 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR LA IMPRESORA DE ETIQUETAS");
            }
            else
            {
                try
                {
                    if (objReg.Package.PackID == 0)
                    {
                        objReg.SetPackage();
                        BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                        EdlDRO.enCarrierZone oZon = oBrl.GetCarrierZone(objReg.Package.AgentID, objReg.Package.CityID,
                            objReg.Package.CarrierID, Wpf256.bcApplication._UserLog);
                        objReg.Package.CarrierZoneID = oZon.CarrierZoneID;
                        objReg.Package.CarrierZoneName = oZon.Name;
                        EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(objReg.Package.CarrierID, objReg.Package.ShipTypeID,
                            objReg.Package.ColdType, objReg.Package.Urgent, Wpf256.bcApplication._UserLog);
                        objReg.Package.ServiceTypeID = oCod.ServiceTypeID;
                        objReg.Package.ServiceTypeName = oCod.Name;
                        objReg.Package.ServiceCode = oCod.ServiceCode;
                        objReg.Package.PackID = oBrl.UpdPackages(objReg.Package, Wpf256.bcApplication._UserLog);
                        objReg.dgBoxLabel[0].PackID = objReg.Package.PackID;
                    }
                    if (objReg.Package.Boxes > 0)
                    {
                        Reports.Logistica.zplPackage pkg = new Reports.Logistica.zplPackage();
                        for (int i = 0; i < objReg.Package.Boxes; i++)
                        {
                            string zplcommand = pkg.CreateZplCommand(objReg.Package, i + 1);
                            pkg.SendDataByPrinterName(zplcommand, objReg.PrinterLab);
                        }
                    }
                    this.Close();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region btnPrint_Click
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            string Copies = "";
            foreach (EdlDRO.Compras.dgDevolution item in objReg.Devolutions.Where(x => !String.IsNullOrWhiteSpace(x.Copies)))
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

        #region dtgWorkDocs_MouseDoubleClick
        private void dtgWorkDocs_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.Content.ToString() == "COPIAS")
                {
                    if (String.IsNullOrEmpty(Copies))
                    {
                        string[] CopList = Edl256.Helper.GetDocCopiesNames(objReg.RemCopies, objReg.RemCopDif, 0);
                        Copies = CopList[1].ToString();
                    }
                    else Copies = "";
                    objReg.Devolutions.Update(x => x.Copies = Copies);
                }
            }
        }
        #endregion
    }
}
