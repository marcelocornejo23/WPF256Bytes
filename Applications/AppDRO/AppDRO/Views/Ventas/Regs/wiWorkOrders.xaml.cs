using System;
using System.Collections.Generic;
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
    public partial class wiWorkOrders : Window
    {
        EdlDRO.Ventas.cmRegWorkOrder objReg;
        public Wpf256.cnRegs cnReg;
        private string RCopies = "";
        private string ICopies = "";
        public wiWorkOrders()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objReg = (EdlDRO.Ventas.cmRegWorkOrder)DataContext;
            objReg.dgWorkDocs.Where(x => x.DocLet == "R").Update(x => x.Copies = RCopies);
            objReg.dgWorkDocs.Where(x => x.DocLet != "R").Update(x => x.Copies = ICopies);
            PrinterInv.UpdList(PrinterInv.cboParameter);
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
            try
            {
                if (objReg.Package.PackID == 0)
                {
                    objReg.SetPackage();
                    BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                    EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(objReg.Package.CarrierID, objReg.Package.ShipTypeID,
                        objReg.Package.ColdType, objReg.Package.Urgent, Wpf256.bcApplication._UserLog);
                    objReg.Package.ServiceTypeID = oCod.ServiceTypeID;
                    objReg.Package.ServiceTypeName = oCod.Name;
                    objReg.Package.ServiceCode = oCod.ServiceCode;
                    objReg.Package.PackID = oBrl.UpdPackages(objReg.Package, Wpf256.bcApplication._UserLog);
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
            string Copies = "";
            foreach (EdlDRO.Ventas.dgWorkDoc item in objReg.dgWorkDocs.Where(x => !String.IsNullOrWhiteSpace(x.Copies)))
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


        #region dtgFacTypes_RowDetailsVisibilityChanged
        private void dtgFacTypes_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {

        }
        #endregion

        #region dtgProdOrders_MouseDoubleClick
        private void dtgFacTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep != null && dep is DataGridRow)
            {
                DataGridRow row = dep as DataGridRow;
                if (row.DetailsVisibility == Visibility.Collapsed)
                {
                    row.Height = 40;
                    row.DetailsVisibility = Visibility.Visible;
                }
                else
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Collapsed;
                }
            }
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
                    if (String.IsNullOrEmpty(RCopies))
                    {
                        string[] RCopList = Edl256.Helper.GetDocCopiesNames(objReg.RemCopies, objReg.RemCopDif, 0);
                        string RCopies = RCopList[1].ToString();
                        string[] ICopList = Edl256.Helper.GetDocCopiesNames(objReg.InvCopies, objReg.InvCopDif, 0);
                        string ICopies = ICopList[1].ToString();
                    }
                    else
                    {
                        RCopies = "";
                        ICopies = "";
                    }
                    objReg.dgWorkDocs.Where(x => x.DocLet == "R").Update(x => x.Copies = RCopies);
                    objReg.dgWorkDocs.Where(x => x.DocLet != "R").Update(x => x.Copies = ICopies);
                }
            }
        }
        #endregion

    }
}
