using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Reflection;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;
using System.Drawing.Printing;

namespace Wpf256
{
    public class cnDocs : cnINPC
    {
        #region Properties

        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (_AddRetVal.GetType() == typeof(int))
            {
                obj.DocID = Convert.ToInt32(_AddRetVal);
            }
            else
            {
                if (_AddRetVal.Length >= 12)
                    obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                if (_AddRetVal.Length >= 20)
                    obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(obj.DocID);
        }
        #endregion

        #region AfterUpdItem
        public override void AfterUpdItem()
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            UpdFilesAttachments(obj.DocID);
        }
        #endregion

        #region SetPrinter
        public override void SetPrinter()
        {
            _IsSetPrinter = true;
            Edl256.enDocParams par = (Edl256.enDocParams)_oParameters;
            if (par != null)
            {
                if (!cntPrinterInForm)
                {
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        foreach (Wpf256.ucTBDocs tb in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucTBDocs>(chw))
                        {
                            foreach (Wpf256.CustomControls.ccCboPrinterTrays ctrl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccCboPrinterTrays>(tb))
                            {
                                ctrl.cboParameter = par.PrintFormName;
                                ctrl.UpdList(MenuID, par.PrintFormName, par.PDFPrinter ? "YES" : "NO");
                            }
                            foreach (Wpf256.CustomControls.ccCboPrinterCops ctrl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccCboPrinterCops>(tb))
                            {
                                ctrl.cboParameter = par.MaxCopies.ToString();
                                ctrl.UpdList(ctrl.cboParameter,
                                    par.DefCopies.ToString(),
                                    par.DifCopies.ToString(),
                                    par.PosCopies.ToString());
                            }
                        }
                    }
                }
                else
                {
                    foreach (Wpf256.CustomControls.ccCboPrinterTrays ctrl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccCboPrinterTrays>(this))
                    {
                        ctrl.cboParameter = par.PrintFormName;
                        ctrl.UpdList(MenuID, par.PrintFormName, par.PDFPrinter ? "YES" : "NO");
                    }
                }
            }
        }
        #endregion

        #region SetEmail
        public override void SetEmail()
        {
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbContact" || tbBtn.Name == "tbEmail")
                    {
                        Edl256.enDocParams par = (Edl256.enDocParams)_oParameters;
                        tbBtn.Visibility = par.SendEMail ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
            }
        }
        #endregion

        #region ItemPrint
        public virtual void SetReport(cnDocs FormRep) { }
        public virtual void SetReportOther(cnDocs FormRep) { }
        public CrystalDecisions.CrystalReports.Engine.ReportClass oCR;
        public DataTable oDT;
        private int DocNum;
        public bool _ReportVisible = false;
        public Edl256.cmReps objRep = new Edl256.cmReps();
        public override void ItemPrint(bool Preview, string OtherDocs = null)
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (!Preview & (string.IsNullOrEmpty(obj.PrnDocCopie) || String.IsNullOrEmpty(obj.PrnTrayName)))
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE HA SELECCIONADO LA IMPRESORA, O NO SE HA ESTABLECIDO EL NUMERO DE COPIAS");
            }
            else
            {
                try
                {
                    bool ErrRep = false;
                    try
                    {
                        if (String.IsNullOrEmpty(OtherDocs))
                            SetReport(this);
                        else
                            SetReportOther(this);
                    }
                    catch (Exception ex)
                    {
                        ErrRep = true;
                        CustomControls.TaskDialog.ShowWarning(ex);
                    }
                    if (!ErrRep)
                    {
                        if (oDT != null)
                        {
                            if (oDT.Rows.Count == 0)
                            {
                                CustomControls.TaskDialog.ShowWarning("NO EXISTEN DATOS PARA ESTE REPORTE");
                            }
                            else
                            {
                                if (oCR == null)
                                {
                                    throw new Exception("NO SE PUDO GENERAR EL REPORTE");
                                }
                                if (Preview)
                                {
                                    bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                                    //oCR.PrintOptions.NoPrinter = false;
                                    //oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                                    #region Genera y Abre la Ventana Visor del Reporte
                                    if (!_ReportVisible)
                                    {
                                        if (Win != null)
                                        {
                                            var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                                            if (Men != null)
                                            {
                                                var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                                                if (Con != null)
                                                {
                                                    for (int i = 0; i < Con.Children.Count; i++)
                                                    {
                                                        Wpf256.MdiChild mdiChild = Con.Children[i];
                                                        if (mdiChild is MdiForm)
                                                        {
                                                            if (mdiChild.FormID == this.FormID)
                                                            {
                                                                mdiChild.QueryFormVisible = true;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    int ReportZoomFactor = 100;
                                                    double ReportWinWidth = 0;
                                                    double ReportWinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHeight;
                                                    if (objRep.VerticalOrientation == true)
                                                    {
                                                        ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVWidth;
                                                        ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVZoomFactor;
                                                    }
                                                    else
                                                    {
                                                        ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHWidth;
                                                        ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHZoomFactor;
                                                    }
                                                    _ReportVisible = true;
                                                    ucReportForm oReportWin = new ucReportForm();
                                                    oReportWin.Report = false;
                                                    oReportWin.WinWidth = ReportWinWidth;
                                                    oReportWin.WinHeight = ReportWinHeight;
                                                    oReportWin.ZoomFactor = ReportZoomFactor;
                                                    oReportWin.ParentFormID = this.FormID;
                                                    Con.Children.Add(new Wpf256.MdiReport
                                                    {
                                                        Orientation = objRep.VerticalOrientation == true ? "VERTICAL" : "HORIZONTAL",
                                                        ParentFormID = this.FormID,
                                                        FormID = "Report" + this.FormID,
                                                        Title = "Reporte",
                                                        Content = oReportWin,
                                                        Width = oReportWin.Width,
                                                        Height = oReportWin.Height,
                                                        Resizable = false,
                                                        MaximizeBox = false,
                                                    });
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                    #region Carga el Reporte en la Ventana Visor
                                    if (Win != null)
                                    {
                                        var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                                        if (Men != null)
                                        {
                                            var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                                            if (Con != null)
                                            {
                                                for (int i = 0; i < Con.Children.Count; i++)
                                                {
                                                    Wpf256.MdiChild mdiChild = Con.Children[i];
                                                    if (mdiChild is MdiReport)
                                                    {
                                                        foreach (ucReportForm rep in ControlsHelper.FindVisualChildren<ucReportForm>(mdiChild))
                                                        {
                                                            PreviewReport(rep);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region Impresion Directa
                                    if (String.IsNullOrEmpty(obj.PrnTrayName))
                                    {
                                        CustomControls.TaskDialog.ShowWarning("DEBE SELECCIONAR LA IMPRESORA");
                                    }
                                    else
                                    {
                                        try
                                        {
                                            //PageSettings pageSettings = new PageSettings();
                                            //PrinterSettings printerSettings = new PrinterSettings();
                                            //for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                                            //{
                                            //    if(obj.PrnTrayName== PrinterSettings.InstalledPrinters[i].ToString())
                                            //    {
                                            //        printerSettings.PrinterName = PrinterSettings.InstalledPrinters[i].ToString();
                                            //    }
                                            //}
                                            //oCR.PrintOptions.NoPrinter = false;
                                            //oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                                            //oCR.PrintToPrinter(printerSettings, pageSettings, false);


                                            oCR.PrintOptions.NoPrinter = false;
                                            oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                                            oCR.PrintToPrinter(objRep.PrnCopies, false,
                                                objRep.PrnParcial ? objRep.PrnPageIni : 0,
                                                objRep.PrnParcial ? objRep.PrnPageEnd : 0);
                                        }
                                        catch (Exception ex)
                                        {
                                            CustomControls.TaskDialog.ShowException(obj.PrnTrayName, ex);
                                        }
                                    }
                                    #endregion
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CustomControls.TaskDialog.ShowException(ex);
                }
            }
        }
        #endregion

        #region PreviewReport
        public void PreviewReport(ucReportForm rep)
        {
            try
            {
                if (oCR == null)
                {
                    throw new Exception("NO SE PUDO GENERAR EL REPORTE");
                }
                /// <summary>
                /// para el primer reporte hay que esperar que este disponible ucReportForm
                /// por eso se ejecuta desde su evento load, para los reportes siguientes
                /// siempre que no se haya cerrado la ventana, los mismos se cargan desde
                /// el boton procesar
                /// 
                /// si ya existe una pestaña para este comprobante la reutiliza sin agregar otra
                /// </summary>
                string TabHeader = Wpf256.BaseHelper.StrZero(DocNum, 8);
                int tbExist = 0;
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                {
                    int i = 0;
                    foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                    {
                        if (ti.Header.ToString() == TabHeader)
                        {
                            tbExist = i + 1;
                            break;
                        }
                    }
                }
                if (tbExist == 0)
                {
                    rep.TabReport();
                }
                try
                {
                    foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                    {
                        int i = 0;
                        foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                        {
                            i++;
                            if (i == tbExist || i == tc.Items.Count)
                            {
                                foreach (SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv in ControlsHelper.FindLogicalChildren<SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer>(ti))
                                {
                                    rv.ViewerCore.PreviewMouseDoubleClick += ViewerCore_PreviewMouseDoubleClick;
                                    rv.ViewerCore.MouseDoubleClick += ViewerCore_MouseDoubleClick;
                                    rv.ViewerCore.MouseLeftButtonDown += ViewerCore_MouseLeftButtonDown;
                                    ti.Header = TabHeader;
                                    rv.ViewerCore.Focus();
                                    rv.ViewerCore.EnableDrillDown = false;
                                    rv.ViewerCore.ReportSource = oCR;
                                    rv.ViewerCore.Focusable = true;
                                    rv.ViewerCore.Focus();
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE DE COMPROBANTE", exCmd);
            }
        }

        private void ViewerCore_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }

        private void ViewerCore_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }

        private void ViewerCore_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }
        #endregion

        #region BuildReport
        public void BuildReport(ReportClass rc, int DocNum, DataSet dsSource,
            string dsSort, string Copies, bool GroupCopy)
        {
            try
            {
                if (string.IsNullOrEmpty(Copies))
                {
                    Copies = "ORIGINAL";
                }
                int MaxCopies = 7;
                Copies = Edl256.Helper.GetDocCopiesString(Copies);
                oDT = dsSource.Tables[0];
                this.DocNum = DocNum;
                if (oDT.Rows.Count != 0)
                {
                    DataSet dsDat = new DataSet();
                    for (int i = 1; i <= MaxCopies; i++)
                    {
                        if (Copies.Contains(i.ToString()))
                        {
                            for (int j = 0; j < oDT.Rows.Count; j++)
                            {
                                oDT.Rows[j]["ComprobanteCopia"] = i;
                            }
                            DataSet dsCop = new DataSet();
                            dsCop.Tables.Add(oDT.Copy());
                            dsDat.Merge(dsCop);
                        }
                    }
                    dsSort = GroupCopy ? "ComprobanteCopia ASC," + dsSort : dsSort + ",ComprobanteCopia ASC";
                    dsDat.Tables[0].DefaultView.Sort = dsSort;
                    DataSet dsRep = new DataSet();
                    dsRep.Tables.Add(dsDat.Tables[0].DefaultView.ToTable());
                    for (int i = 1; i < dsSource.Tables.Count; i++)
                    {
                        dsRep.Tables.Add(dsSource.Tables[i].Copy());
                    }
                    oCR = rc;
                    oCR.SetDataSource(dsRep);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE DE " + "COMPROBANTE", exCmd);
            }
        }
        #endregion

        #region ValidDelete
        public override string ValidDelete()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            if (obj.StdID == "X" || obj.StdID == "F")
                return "El Comprobante no se encuentra Pendiente";
            RetVal = obj.ValidLocked();
            return RetVal;
        }
        #endregion

        #region ValidFinalize
        public override string ValidFinalize()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.StdID == "X" || obj.StdID == "A" || obj.StdID == "F")
                return "El Comprobante no se encuentra Pendiente";
            return RetVal;
        }
        #endregion

        #region ValidEdit
        public override string ValidEdit()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            switch (obj.StdID)
            {
                case "A":
                    RetVal = "El Comprobante se encuentra Anulado";
                    break;
                case "X":
                    RetVal = "El Comprobante no se encuentra Pendiente";
                    break;
            }
            return RetVal;
        }
        #endregion
    }
}

