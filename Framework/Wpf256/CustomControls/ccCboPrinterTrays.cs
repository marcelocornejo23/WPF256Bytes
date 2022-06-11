using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Wpf256.CustomControls
{
    public class ccCboPrinterTrays : Wpf256.CustomControls.ccLblComboMul
    {
        public int Index = -1;

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            int MenuID = 0;
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                MenuID = chw.MenuID;
            }
            UpdList(MenuID, cboParameter);
        }
        #endregion

        #region UpdList
        public void UpdList(int MenuID, string PrintFormName, string PdfPrinter = null)
        {
            if (String.IsNullOrWhiteSpace(PrintFormName))
                PrintFormName = "GENERAL";
            if (String.IsNullOrWhiteSpace(PdfPrinter))
                PdfPrinter = "NO";
            if (Wpf256.bcApplication.AppPdf)
                PdfPrinter = "YES";

            cboParameter = PrintFormName;
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                List<Edl256.edPrinterTray> oEntities = oBrl.GetList(PrintFormName,
                   Wpf256.bcApplication._ComputerName, MenuID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    bool IsEnabledPDFPrinter = false;
                    val._oItems.Clear();
                    if (PrintFormName == "GENERAL" && !String.IsNullOrEmpty(PDFPrinter()))  // ojo que si PdfPrinter="NO" la carga igual
                    {
                        IsEnabledPDFPrinter = true;
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = bcApplication._PDFPrinterInstalled,
                            Name = bcApplication._PDFPrinterInstalled,
                            ValStr0 = bcApplication._PDFPrinterInstalled,
                            ValStr1 = "",
                        });
                    }
                    foreach (Edl256.edPrinterTray oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenBy(x => x.OrdNum).
                        ThenBy(x => x.Location).ThenBy(x => x.Printer).ThenBy(x => x.OrdTray).ThenBy(x => x.Tray))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.PrinterTrayName.ToString().Replace(@"\\" + Wpf256.bcApplication._ComputerName + "x" + @"\", ""),
                            Name = oEntity.PrinterName,
                            ValStr0 = oEntity.PrinterTrayName.ToString(),
                            ValStr1 = oEntity.Location.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                    val.UpdList();
                    if (val._oItems.Count == val.FirstItem)
                    {
                        Index = val.FirstItem;
                    }
                    else
                    {
                        // en caso de existir mas de un impresora, si el formulario indica que debe
                        // utilizarce la impresora de pdf, elige esta impresora, sino la proxima 
                        // siguiente de acuerdo a su ubicacion fisica
                        if (val._oItems.Count >= val.FirstItem)
                        {
                            if (IsEnabledPDFPrinter)
                                Index = PdfPrinter == "YES" ? val.FirstItem : val.FirstItem + 1;
                            else
                                Index = val.FirstItem;
                        }
                    }
                    val.SelectedIndex = Index;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region PDFPrinter
        private string PDFPrinter()
        {
            string RetVal = "";
            if (bcApplication._PDFPrinterInstalled == null)
            {
                try
                {
                    string printerName = "PDFCreator";
                    string query = string.Format("SELECT * from Win32_Printer WHERE Name LIKE '%{0}'", printerName);
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                    using (ManagementObjectCollection coll = searcher.Get())
                    {
                        foreach (ManagementObject printer in coll)
                        {
                            bcApplication._PDFPrinterInstalled = printerName;
                            break;
                        }
                    }
                    if (bcApplication._PDFPrinterInstalled == null)
                        bcApplication._PDFPrinterInstalled = "";
                }
                catch { }
            }
            RetVal = bcApplication._PDFPrinterInstalled;
            return RetVal;
        }
        #endregion
    }

    public class dgCboPrinterTrays : Wpf256.CustomControls.ccLblComboMul
    {
        public int Index = -1;

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0, cboParameter);
        }
        #endregion

        #region UpdList
        public void UpdList(int MenuID, string PrintFormName, string PdfPrinter = null)
        {
            if (String.IsNullOrWhiteSpace(PrintFormName))
                PrintFormName = "GENERAL";
            if (String.IsNullOrWhiteSpace(PdfPrinter))
                PdfPrinter = "NO";
            if (Wpf256.bcApplication.AppPdf)
                PdfPrinter = "YES";

            cboParameter = PrintFormName;
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                List<Edl256.edPrinterTray> oEntities = oBrl.GetList(PrintFormName,
                   Wpf256.bcApplication._ComputerName, MenuID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    bool IsEnabledPDFPrinter = false;
                    val._oItems.Clear();
                    if (PrintFormName == "GENERAL" && !String.IsNullOrEmpty(PDFPrinter()))  // ojo que si PdfPrinter="NO" la carga igual
                    {
                        IsEnabledPDFPrinter = true;
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = 999,
                            Name = bcApplication._PDFPrinterInstalled,
                            ValStr0 = bcApplication._PDFPrinterInstalled,
                            ValStr1 = "",
                        });
                    }
                    foreach (Edl256.edPrinterTray oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenBy(x => x.OrdNum).
                        ThenBy(x => x.Location).ThenBy(x => x.Printer).ThenBy(x => x.OrdTray).ThenBy(x => x.Tray))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.PrintTrayID,
                            Name = oEntity.PrinterName,
                            ValStr0 = oEntity.PrinterTrayName.ToString(),
                            ValStr1 = oEntity.Location.ToString(),
                        });
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region PDFPrinter
        private string PDFPrinter()
        {
            string RetVal = "";
            if (bcApplication._PDFPrinterInstalled == null)
            {
                try
                {
                    string printerName = "PDFCreator";
                    string query = string.Format("SELECT * from Win32_Printer WHERE Name LIKE '%{0}'", printerName);
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                    using (ManagementObjectCollection coll = searcher.Get())
                    {
                        foreach (ManagementObject printer in coll)
                        {
                            bcApplication._PDFPrinterInstalled = printerName;
                            break;
                        }
                    }
                    if (bcApplication._PDFPrinterInstalled == null)
                        bcApplication._PDFPrinterInstalled = "";
                }
                catch { }
            }
            RetVal = bcApplication._PDFPrinterInstalled;
            return RetVal;
        }
        #endregion
    }
}
