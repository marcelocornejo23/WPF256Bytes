using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Management;
using System.IO;
using System.Windows.Threading;

namespace Wpf256
{
    public partial class ucReps : bcChildWindow
    {
        private CrystalDecisions.CrystalReports.Engine.ReportClass oCR;
        private DataTable oDT;
        private List<Edl256.dtColumnFormat> oCF;
        public string HeaderSubReport = "";
        public bool _ReportFormVerticalVisible = false;
        public bool _ReportFormHorizontalVisible = false;
        public List<Edl256.edReportType> ReportTypes = new List<Edl256.edReportType>();
        public List<Edl256.edReportType> SubRepTypes = new List<Edl256.edReportType>();
        private string ReportName = "";
        public ucReps()
        {
            Loaded += OnLoaded;
            Unloaded += base.ucUnLoaded;
            InitializeComponent();
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.ucLoaded(sender, e);
            Folder.Text = GetProcFolder();
            CustomControls.bcTextBox txt = Folder.FindName("txt") as CustomControls.bcTextBox;
            txt.FontSize = 10;
        }
        #endregion

        #region btnClose
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            ReportClose();
            Close();
        }
        #endregion

        #region btnProcess
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ReportName = Report.DisplayValue;
                if (STypes.Visibility == Visibility.Visible)
                {
                    ReportName += " " + STypes.DisplayValue;
                }
                Edl256.cmReps obj = (Edl256.cmReps)DataContext;
                obj.VerticalOrientation = ReportTypes[Report.SelectedIndex].VerticalOrientation;
                if (RepTarget.SelectedIndex == 2 & !obj.FileTXT & !obj.FileXLS & !obj.FilePDF)
                {
                    CustomControls.TaskDialog.Show("GENERACION DE ARCHIVOS", "NO HA SELECIONADO NINGUN TIPO DE ARCHIVO");
                    return;
                }
                if (obj.Email & (obj.EmailToAddress == "" || obj.EmailSubject == ""))
                {
                    string msg = obj.EmailToAddress == "" ? "NO HA INGRESADO LAS DIRECCIONES DE CORREO DE DESTINO" : "";
                    msg = obj.EmailSubject != "" ? msg : (msg.Length == 0 ? "" : msg + Environment.NewLine) +
                        "NO HA INGRESADO EL ASUNTO DEL EMAIL";
                    CustomControls.TaskDialog.Show("ENVIO DE EMAIL", msg);
                    return;
                }
                pgbProcess.Begin(5);
                pgbProcess.Update(2);
                TabIndex++;
                bool ErrRep = false;
                string MsgRep = "";
                foreach (cnReps rep in ControlsHelper.FindVisualChildren<cnReps>(this))
                {
                    try
                    {
                        pgbProcess.Update(3);
                        rep.MsgRep = "";
                        rep.SetReport(this);
                        MsgRep = rep.MsgRep;
                    }
                    catch (Exception ex)
                    {
                        ErrRep = true;
                        CustomControls.TaskDialog.ShowWarning(ex);
                    }
                }
                if (!ErrRep)
                {
                    if (!String.IsNullOrEmpty(MsgRep))
                    {
                        CustomControls.TaskDialog.Show(ReportName, MsgRep);
                    }
                    else
                    {
                        if (oDT != null && oDT.Rows.Count == 0)
                        {
                            CustomControls.TaskDialog.Show(ReportName, "NO EXISTEN DATOS PARA ESTE REPORTE");
                        }
                        else
                        {
                            if (oCR == null)
                            {
                                throw new Exception("NO SE PUDO GENERAR EL REPORTE");
                            }
                            pgbProcess.Update(4);
                            CustomControls.bcComboBox val = PrnTrays.Template.FindName("cbo", PrnTrays) as CustomControls.bcComboBox;
                            switch (RepTarget.SelectedIndex)
                            {
                                case 0:
                                    bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                                    //oCR.PrintOptions.PrinterName = val.SelectedValue.ToString();
                                    #region OpenReportForm
                                    if ((ReportTypes[Report.SelectedIndex].Orientation == "VERTICAL" & !_ReportFormVerticalVisible) ||
                                        (ReportTypes[Report.SelectedIndex].Orientation == "HORIZONTAL" & !_ReportFormHorizontalVisible))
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
                                                                mdiChild.MdiFormVisible = true;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    int ReportZoomFactor = 100;
                                                    double ReportWinWidth = 0;
                                                    double ReportWinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHeight;
                                                    if (ReportTypes[Report.SelectedIndex].Orientation == "VERTICAL")
                                                    {
                                                        ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVWidth;
                                                        ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVZoomFactor;
                                                        _ReportFormVerticalVisible = true;
                                                    }
                                                    else
                                                    {
                                                        ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHWidth;
                                                        ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHZoomFactor;
                                                        _ReportFormHorizontalVisible = true;
                                                    }
                                                    ucReportForm oReportWin = new ucReportForm();
                                                    oReportWin.Report = true;
                                                    oReportWin.WinWidth = ReportWinWidth;
                                                    oReportWin.WinHeight = ReportWinHeight;
                                                    oReportWin.ZoomFactor = ReportZoomFactor;
                                                    oReportWin.ParentFormID = this.FormID;
                                                    Con.Children.Add(new Wpf256.MdiReport
                                                    {
                                                        Orientation = ReportTypes[Report.SelectedIndex].Orientation,
                                                        ParentFormID = this.FormID,
                                                        FormID = "Report" + ReportTypes[Report.SelectedIndex].Orientation + this.FormID,
                                                        Title = "Reportes",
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
                                    #region SetReportForm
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
                                                        if (mdiChild.FormID == "Report" + ReportTypes[Report.SelectedIndex].Orientation + FormID)
                                                        {
                                                            foreach (ucReportForm rep in ControlsHelper.FindVisualChildren<ucReportForm>(mdiChild))
                                                            {
                                                                PreviewReport(rep);
                                                            }
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                    break;
                                case 1:
                                    if (ReportTypes[Report.SelectedIndex].VerticalOrientation)
                                        oCR.PrintOptions.PaperOrientation = PaperOrientation.Portrait;
                                    else
                                        oCR.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
                                    oCR.PrintOptions.NoPrinter = false;
                                    oCR.PrintOptions.PrinterName = val.SelectedValue.ToString();
                                    oCR.PrintToPrinter(obj.PrnCopies, false, obj.PrnParcial ? obj.PrnPageIni : 0, obj.PrnParcial ? obj.PrnPageEnd : 0);
                                    break;
                                case 2:
                                    #region Files
                                    obj.Folder = Folder.Text + (obj.FileZIP ? "\\ZIP" : "");
                                    string DateFolderType = "";
                                    string DateFileType = "T";
                                    List<string> Attachments = new List<string>();
                                    if (obj.FileTXT)
                                    {
                                        string[] TxtFile = TxtFileHelper.WriteDataTableToTXT(oDT, oCF, obj.Folder, obj.FileName, "TXT",
                                            DateFolderType, DateFileType, obj.TxtHeader, obj.TxtSchema, obj.TxtFixed, obj.TxtSeparator);
                                        Attachments.Add(TxtFile[0]);
                                        if (TxtFile.Length == 2)
                                            Attachments.Add(TxtFile[1]);
                                    }
                                    if (obj.FileXLS)
                                    {
                                        string XlsFile = XlsFileHelper.WriteDataTableToXLS(oDT, obj.Folder, obj.FileName, "XLS",
                                            DateFolderType, DateFileType);
                                        Attachments.Add(XlsFile);
                                    }
                                    if (obj.FilePDF)
                                    {
                                        string PdfFile = PdfFileHelper.WriteReportToPDF(oCR, obj.Folder, obj.FileName, "PDF",
                                            DateFolderType, DateFileType);
                                        Attachments.Add(PdfFile);
                                    }
                                    if (obj.FileZIP)
                                    {
                                        string ZipFile = FilesHelper.ZipFolder(obj.Folder, Folder.Text, obj.FileName, "ZIP",
                                            DateFolderType, DateFileType, true);
                                        Attachments.Clear();
                                        Attachments.Add(ZipFile);
                                    }
                                    if (obj.Email)
                                    {
                                        EmailHelper.Send(obj.EmailToAddress, obj.EmailSubject, obj.EmailBody, Attachments);
                                    }
                                    break;
                                    #endregion
                            }
                        }
                    }
                }
                pgbProcess.End();
                obj.IsParamsChanged = false;
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE " + ReportName, exCmd);
            }
            finally
            {
                pgbProcess.End();
            }
        }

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
                /// </summary>
                rep.TabReport();
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                {
                    int i = 0;
                    foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv in ControlsHelper.FindLogicalChildren<SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer>(ti))
                            {
                                rv.ViewerCore.PreviewMouseDoubleClick += ViewerCore_PreviewMouseDoubleClick;
                                rv.ViewerCore.MouseDoubleClick += ViewerCore_MouseDoubleClick;
                                rv.ViewerCore.MouseLeftButtonDown += ViewerCore_MouseLeftButtonDown;
                                ti.Header = ReportName;
                                rv.ViewerCore.EnableDrillDown = false;
                                rv.ViewerCore.ReportSource = oCR;
                                rv.ViewerCore.Focusable = true;
                                rv.ViewerCore.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE " + ReportName, exCmd);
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

        #region ReportClose
        private void ReportClose()
        {
            if (_ReportFormVerticalVisible || _ReportFormHorizontalVisible)
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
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
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        mdiChild.Close();
                                        i -= 1;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region ReportValueChanged
        private void Report_ValueChanged(object sender, RoutedEventArgs e)
        {
            ReportName = Report.DisplayValue;
            if (STypes.Visibility == Visibility.Visible)
            {
                ReportName += " " + STypes.DisplayValue;
            }
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.Report = Report.SelectedIndex;
            obj.FileName = ReportName.Replace(" ", "_");
            obj.EmailSubject = ReportName;
            string PrnForm = ReportTypes[Report.SelectedIndex].PrintForm;
            PrnTrays.UpdList(MenuID, PrnForm);
            foreach (cnReps rep in ControlsHelper.FindVisualChildren<cnReps>(this))
            {
                if (oCF != null)
                    oCF.Clear();
                rep.SelReport(this);
                Orders.IsEnabled = rep.OrdersEnabled;
                STypes.IsEnabled = rep.STypesEnabled;
                OrdSub.IsEnabled = rep.OrdSubEnabled;
                Detail.IsEnabled = rep.DetailEnabled;
                Groups.IsEnabled = rep.GroupsEnabled;
                Filter.IsEnabled = rep.FilterEnabled;
            }
        }
        #endregion

        #region ReportTarget
        private void RepTarget_ValueChanged(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            switch (RepTarget.SelectedIndex)
            {
                case 0:
                    grdPrint.Visibility = Visibility.Visible;
                    grdFiles.Visibility = Visibility.Collapsed;
                    grdTxt.Visibility = Visibility.Collapsed;
                    grdEmail.Visibility = Visibility.Collapsed;
                    grdPrinterEnabled(false);
                    grdFilesEnabled(false);
                    grdTxtEnabled(false);
                    grdEmailEnabled(false);
                    break;
                case 1:
                    grdPrint.Visibility = Visibility.Visible;
                    grdFiles.Visibility = Visibility.Collapsed;
                    grdTxt.Visibility = Visibility.Collapsed;
                    grdEmail.Visibility = Visibility.Collapsed;
                    grdPrinterEnabled(true);
                    grdFilesEnabled(false);
                    grdTxtEnabled(false);
                    grdEmailEnabled(false);
                    break;
                case 2:
                    grdPrint.Visibility = Visibility.Collapsed;
                    grdFiles.Visibility = Visibility.Visible;
                    grdPrinterEnabled(false);
                    grdFilesEnabled(true);
                    grdTxtEnabled(true);
                    grdEmailEnabled(obj.Email);
                    break;
            }
        }
        private void grdPrinterEnabled(bool Enabled)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            PrnTrays.IsEnabled = Enabled;
            PrnCopies.IsEnabled = Enabled;
            PrnParcial.IsEnabled = Enabled;
            PrnPageIni.IsEnabled = PrnParcial.IsEnabled & obj.PrnParcial ? Enabled : false;
            PrnPageEnd.IsEnabled = PrnParcial.IsEnabled & obj.PrnParcial ? Enabled : false;
        }

        private void PrnParcial_ValueChanged(object sender, RoutedEventArgs e)
        {
            PrnPageIni.IsEnabled = PrnParcial.IsEnabled ? (bool)PrnParcial.IsChecked : false;
            PrnPageEnd.IsEnabled = PrnParcial.IsEnabled ? (bool)PrnParcial.IsChecked : false;
        }
        private void grdFilesEnabled(bool Enabled)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            FileName.IsEnabled = obj.Files;
            FileName.cntIsRequiredChanged(obj.Files);
            Folder.IsEnabled = obj.Files;
            btnFileTXT.IsEnabled = Enabled;
            btnFileXLS.IsEnabled = Enabled;
            btnFilePDF.IsEnabled = Enabled;
            btnFileZIP.IsEnabled = obj.Files ? Enabled : false;
            btnEmail.IsEnabled = obj.Files ? Enabled : false;
        }
        private void grdTxtEnabled(bool Enabled)
        {
            TxtHeader.IsEnabled = Enabled;
            TxtSchema.IsEnabled = Enabled;
            TxtFixed.IsEnabled = Enabled;
            TxtSeparator.IsEnabled = Enabled;
        }
        private void grdEmailEnabled(bool Enabled)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            grdEmail.Visibility = obj.Files & Enabled ? Visibility.Visible : Visibility.Collapsed;
            EmailToAddress.IsEnabled = obj.Files ? Enabled : false;
            EmailSubject.IsEnabled = obj.Files ? Enabled : false;
            EmailBody.IsEnabled = obj.Files ? Enabled : false;
        }
        private void btnFileTXT_Click(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.FileTXT = !obj.FileTXT;
            btnFileTXT.Tag = obj.FileTXT.ToString();
            grdTxt.Visibility = obj.FileTXT ? Visibility.Visible : Visibility.Collapsed;
            grdFilesEnabled(true);
            grdEmailEnabled(obj.Email);
        }

        private void btnFileXLS_Click(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.FileXLS = !obj.FileXLS;
            btnFileXLS.Tag = obj.FileXLS ? "True" : "False";
            grdFilesEnabled(true);
            grdEmailEnabled(obj.Email);
        }

        private void btnFilePDF_Click(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.FilePDF = !obj.FilePDF;
            btnFilePDF.Tag = obj.FilePDF ? "True" : "False";
            grdFilesEnabled(true);
            grdEmailEnabled(obj.Email);
        }

        private void btnFileZIP_Click(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.FileZIP = !obj.FileZIP;
            btnFileZIP.Tag = obj.FileZIP ? "True" : "False";
        }

        private void btnEmail_Click(object sender, RoutedEventArgs e)
        {
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            obj.Email = !obj.Email;
            grdEmailEnabled(obj.Email);
            btnEmail.Tag = obj.Email ? "True" : "False";
        }
        #endregion

        #region GetProcFolder
        public string GetProcFolder()
        {
            string RetVal = "";
            string Title = "";
            try
            {
                Title = "\\" + this.Title.ToString().Replace("Reportes de ", "Reportes\\");
                Brl256.brProcess oBiz = new Brl256.brProcess();
                RetVal = oBiz.GetProcFolder(this.Title.ToString());
                if (RetVal == "")
                    RetVal = "C:\\ARCHIVOS" + Title;
            }
            catch (Exception) { }
            return RetVal;
        }
        #endregion

        #region BuildReport
        public void BuildReport(ReportClass rc, DataTable dt,
            List<Edl256.dtColumnFormat> cf)
        {
            try
            {
                oDT = dt;
                if (oDT.Rows.Count != 0)
                {
                    Edl256.cmReps obj = (Edl256.cmReps)DataContext;
                    string RepParams = GetRepParams();
                    oCF = cf;
                    oCR = rc;
                    Wpf256.ReportHelper.Build(oCR, obj.VerticalOrientation, dt, ReportName, RepParams);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException(ReportName, exCmd);
            }
        }
        #endregion

        #region BuildRepDocs
        public void BuildReport(ReportClass rc, DataSet dsSource,
            string dsSort, string Copies, bool GroupCopy)
        {
            try
            {
                int MaxCopies = 7;
                oDT = dsSource.Tables[0];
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

        #region GetRepParams
        private string GetRepParams()
        {
            string RetVal = "";
            Edl256.cmReps obj = (Edl256.cmReps)DataContext;
            if (Orders.Visibility == Visibility.Visible)
            {
                RetVal = Orders.Key.ToString() + " " + Orders.DisplayValue;
            }
            if (Detail.Visibility == Visibility.Visible)
            {
                RetVal = (RetVal == "" ? "" : RetVal + ", ") + Detail.Key.ToString() + " " + Detail.DisplayValue;
            }
            if (Groups.Visibility == Visibility.Visible)
            {
                RetVal = (RetVal == "" ? "" : RetVal + ", ") + Groups.Key.ToString() + " " + Groups.DisplayValue;
            }
            if (Filter.Visibility == Visibility.Visible)
            {
                RetVal = (RetVal == "" ? "" : RetVal + ", ") + Filter.Key.ToString() + " " + Filter.DisplayValue;
            }
            foreach (cnReps rep in ControlsHelper.FindVisualChildren<cnReps>(this))
            {
                foreach (CustomControls.ccLblBase ctr in ControlsHelper.FindVisualChildren<CustomControls.ccLblBase>(rep))
                {
                    if (ctr.DisplayValue != "" & ctr.IsEnabled & ctr.Visibility==Visibility.Visible)
                        RetVal = (RetVal == "" ? "" : RetVal + ", ") + ctr.Key.ToString() + " " + ctr.DisplayValue;
                }
            }
            return RetVal;
        }
        #endregion

        #region TOTO agrega un subreporte por codigo
        //private void toto()
        //{
        //    string strPath = "\\pepe";
        //    //create the relation of main report and the child report
        //    CrystalDecisions.CrystalReports.Engine.ReportClass rpt = new ReportClass();
        //    ISCDReportClientDocument rptClientDoc = rpt.ReportClientDocument;
        //    //Section define the character of this Section.
        //    // it contains type, name, width, height and so on.
        //    CrystalDecisions.ReportAppServer.ReportDefModel.Section xSection = new CrystalDecisions.ReportAppServer.ReportDefModel.Section();
        //    xSection.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrAreaSectionKindEnum.crAreaSectionKindReportFooter;
        //    xSection.Name = "xxx";
        //    xSection.Width = 567 * 10;
        //    xSection.Height = 567 * 20;
        //    //position and import report file
        //    CrystalDecisions.ReportAppServer.ReportDefModel.ISCRArea xArea = rptClientDoc.ReportDefController.ReportDefinition.ReportFooterArea;
        //    rptClientDoc.ReportDefController.ReportSectionController.Add(xSection, xArea, -1);
        //    CrystalDecisions.ReportAppServer.Controllers.SubreportClientDocument subRptClientDoc = rptClientDoc.SubreportController.ImportSubreport("test", strPath, xSection);
        //    //Section define the character of this Section.
        //    CrystalDecisions.ReportAppServer.ReportDefModel.Section xSection2 = new CrystalDecisions.ReportAppServer.ReportDefModel.Section();
        //    xSection2.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrAreaSectionKindEnum.crAreaSectionKindReportFooter;
        //    xSection2.Name = "xxxg";
        //    xSection2.Width = 567 * 10;
        //    xSection2.Height = 567 * 20;
        //    //position and import report file
        //    rptClientDoc.ReportDefController.ReportSectionController.Add(xSection2, xArea, -1);
        //    subRptClientDoc = rptClientDoc.SubreportController.ImportSubreport("test22", strPath, xSection2);
        //    System.Data.DataTable dt = new System.Data.DataTable();
        //    subRptClientDoc.DatabaseController.AddDataSource(dt);
        //    rpt.Subreports[0].SetDataSource(dt);
        //}
        #endregion

        #region SetFilter
        private void Filter_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            foreach (cnReps rep in ControlsHelper.FindVisualChildren<cnReps>(this))
            {
                rep.SetFilter();
            }
        }
        #endregion
    }
}

