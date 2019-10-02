using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnProcShipFiles : Wpf256.cnProm
    {
        private string EmailSubject = "DESPACHOS ";
        private string EmailBody = "Adjuntamos Archivos de Despacho.";
        private string FolderDefault = "";
        private string Folder = "";
        private List<string> Attachments = new List<string>();
        private bool dtgShipmentFileCarClick;
        private string DateFolderType = "";
        private string DateFileType = "D";
        public cnProcShipFiles()
        {
            EdlDRO.cmShipmentFile def = new EdlDRO.cmShipmentFile();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DateIni = DateTime.Now;
            def.DateEnd = DateTime.Now;
            _oEntContext = new EdlDRO.cmShipmentFile();
            string[] Process = { "ARCHIVOS DE DESPACHOS" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
            EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
            dtgShipmentFileCar.ItemsSource = obj.ShipmentFileCar;
            dtgShipmentFileSum.ItemsSource = obj.ShipmentFileSum;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FolderDefault = GetProcFolder();
            ucFolder.Text = FolderDefault;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            dtgShipmentFileCarClick = true;
            EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
            obj.ResetList();
            BrlDRO.brShipmentsFiles oBrl = new BrlDRO.brShipmentsFiles();
            try
            {
                oBrl.GetShipmentsFilesSum(obj.ShipmentFileSum, obj.DateIni, obj.DateEnd);
                if (obj.ShipmentFileSum.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN DESPACHOS EN ESTE PERIODO");
                }
                else
                {
                    ucParent.btnEnabled(true);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region MouseDoubleClick
        private void dtgShipmentFileCar_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                if (columnHeader.Content.ToString() == "PRO")
                {
                    EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
                    obj.ShipmentFileCar.Update(x => x.Process = dtgShipmentFileCarClick);
                    obj.ShipmentFileSum.Update(x => x.Process = dtgShipmentFileCarClick);
                    dtgShipmentFileCarClick = !dtgShipmentFileCarClick;
                }
            }
        }
        #endregion

        #region CheckBoxClick
        private void dtgShipmentFileCar_CheckBox_Click(object sender, RoutedEventArgs e)
        {
            int rowindex = dtgShipmentFileCar.SelectedIndex;
            if (rowindex >= 0)
            {
                CheckBox chk = (CheckBox)sender;
                EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
                obj.ShipmentFileCar[rowindex].Process = (bool)chk.IsChecked;
                obj.ShipmentFileSum.Where(x => x.CarrierID ==
                    obj.ShipmentFileCar[rowindex].CarrierID).Update(x => x.Process = obj.ShipmentFileCar[rowindex].Process);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess(int ProcID)
        {
            Folder = ucFolder.Text;
            string RetVal = "";
            EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
            if (obj.ShipmentFileSum.Where(x => x.Process).Count() == 0)
                RetVal = "NO SE HA SELECCIONADO NINGUN DESPACHO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            Attachments.Clear();
            string RetVal = "";
            try
            {
                pgpBegin(2);
                EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
                BrlDRO.brShipmentsFiles oBrl = new BrlDRO.brShipmentsFiles();
                pgpUpdate(1);
                oBrl.GetShipmentsFilesDet(obj.ShipmentFileDet, obj.ShipmentFileSum);
                oProcRun.Clear();



                pgbBegin(obj.ShipmentFileSum.Where(x => x.Process).Count());
                int carrierid = 0;
                string carriername = "";
                string emailtoaddress = "";
                bool filezip = false;
                int j = 0;
                for (int i = 0; i < obj.ShipmentFileSum.Count; i++)
                {
                    if (obj.ShipmentFileSum[i].Process)
                    {
                        if (carrierid != obj.ShipmentFileSum[i].CarrierID)
                        {
                            if (carrierid != 0)
                            {
                                int files = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid).Count();
                                int error = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid & !string.IsNullOrEmpty(x.ErrorMsg)).Count();
                                string flag = error == 0 ? "green" : error == files ? "red" : "yellow";
                                obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = flag);
                                if (error == 0)
                                    SendEmail(carrierid, carriername, emailtoaddress, filezip);
                                Attachments.Clear();
                            }
                            carrierid = obj.ShipmentFileSum[i].CarrierID;
                            carriername = obj.ShipmentFileSum[i].CarrierName;
                            emailtoaddress = obj.ShipmentFileSum[i].EmailToAddress;
                            filezip = obj.ShipmentFileSum[i].FileZip;
                            obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = "lightgray");
                        }
                        ProcShipment(i);
                        j++;
                        dtgUpdate(i, j);
                        oProcRun.Add(new Edl256.edProcess { ErrorMsg = obj.ShipmentFileSum[i].ErrorMsg });
                    }
                }
                if (carrierid != 0)
                {
                    int files = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid).Count();
                    int error = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid & !string.IsNullOrEmpty(x.ErrorMsg)).Count();
                    if (error == 0)
                        SendEmail(carrierid, carriername, emailtoaddress, filezip);
                    string flag = error == 0 ? "green" : error == files ? "red" : "yellow";
                    obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = flag);
                    Dispatcher.Invoke(() =>
                    {
                        dtgShipmentFileCar.Items.Refresh();
                    });
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    dtgShipmentFileSum.Items.Refresh();
                });
            }
            return RetVal;
        }
        #endregion

        #region ProcShipment
        private void ProcShipment(int Index)
        {
            EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
            try
            {
                var SortedList = obj.ShipmentFileDet.Where(x => x.DispatchID == obj.ShipmentFileSum[Index].DispatchID).
                    OrderBy(x => x.ProvinceID).ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName);
                pgpBegin(SortedList.Count());
                List<Edl256.dtColumnFormat> oCF = new List<Edl256.dtColumnFormat>();
                oCF.Clear();
                if (obj.ShipmentFileSum[Index].FileTxt)
                {
                    if (!obj.ShipmentFileSum[Index].FileEsp)
                    {
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DespachoNro", MaxLength = 9 ,DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DespachoFecha", MaxLength = 17, Format = "T" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "GuiaFecha", MaxLength = 8, Format = "D" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Bultos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Reingresos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "CompCantidad", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                    }
                    else
                    {
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "cajas", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "remitos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                    }
                }
                int i = 0;
                Reports.Logistica.dsRepLogistica.dtEspShipmentsDataTable dte = new Reports.Logistica.dsRepLogistica.dtEspShipmentsDataTable();
                Reports.Logistica.dsRepLogistica.dtPreShipmentsDataTable dtc = new Reports.Logistica.dsRepLogistica.dtPreShipmentsDataTable();
                foreach (EdlDRO.dgShipmentFileDet oEnt in SortedList)
                {
                    if (obj.ShipmentFileSum[Index].FilePdf || obj.ShipmentFileSum[Index].FileXls ||
                        (obj.ShipmentFileSum[Index].FileTxt & !obj.ShipmentFileSum[Index].FileEsp))
                    {
                        dtc.AdddtPreShipmentsRow(Wpf256.BaseHelper.StrZero(oEnt.ShipID, 9),
                            oEnt.ShipDate,
                            oEnt.CarrierName,
                            oEnt.CarrierZoneName,
                            oEnt.PackCode,
                            oEnt.UpdDate,
                            oEnt.LogAgentName,
                            oEnt.EntityName,
                            oEnt.ProvCode,
                            oEnt.CityName,
                            oEnt.PostalCode,
                            oEnt.Address,
                            oEnt.ShipPriority,
                            oEnt.ColdTypeName,
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.DeliveryPayment),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.LargeVolume),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.NotDispatch),
                            oEnt.ReEntry,
                            oEnt.Boxes,
                            oEnt.ServiceTypeName,
                            oEnt.ShipPriority,
                            oEnt.ServiceCode,
                            oEnt.DocsCount,
                            oEnt.Docs);
                    }
                    if (obj.ShipmentFileSum[Index].FileTxt & obj.ShipmentFileSum[Index].FileEsp)
                    {
                        dte.AdddtEspShipmentsRow(oEnt.PackCode,
                            oEnt.LogAgentName,
                            oEnt.Address,
                            oEnt.PostalCode,
                            oEnt.CityName,
                            oEnt.ProvinceName,
                            oEnt.Boxes,
                            oEnt.DocsCount,
                            (oEnt.ColdType == 1 ? "NATURAL" : "FRIO") + (oEnt.ColdType != 1 ? "URGENTE" : oEnt.ShipPriority),
                            oEnt.Docs);
                    }
                    i++;
                    pgpUpdate(i);
                }
                obj.ShipmentFileSum[Index].ErrorMsg=GenFiles(obj.ShipmentFileSum[Index], new Reports.Logistica.rpPreDispatchs(), dtc, dte, oCF, "DESPACHOS");
            }
            catch (Exception ex)
            {
                obj.ShipmentFileSum[Index].ErrorMsg = ex.Message + Environment.NewLine + ex.StackTrace;
            }
            finally
            {
                obj.ShipmentFileSum[Index].Flag = String.IsNullOrWhiteSpace(obj.ShipmentFileSum[Index].ErrorMsg) ? "green" : "red";
            }
        }
        #endregion

        #region SendEmail
        private void SendEmail(int carrierid, string carriername, string emailtoaddress, bool filezip)
        {
            if (filezip)
            {
                string FolderSource = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\" + carriername.Trim() + "\\ZIP");
                string FolderTarget = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\" + carriername.Trim());
                string FileName = Wpf256.BaseHelper.StrZero(carrierid, 3) + "-" + carriername.Trim();
                string ZipFile = Wpf256.FilesHelper.ZipFolder(FolderSource, FolderTarget, FileName, "ZIP",
                    DateFolderType, DateFileType, true);
                Attachments.Clear();
                Attachments.Add(ZipFile);
            }
            if (Attachments.Count > 0)
            {
                Wpf256.EmailHelper.Send(emailtoaddress, EmailSubject + carriername, EmailBody, Attachments);
                for (int x = 0; x < Attachments.Count; x++)
                {
                    string FileFullPath = Attachments[x];
                    string TargetFolder = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\" + carriername.Trim()) +
                        "\\Enviados\\" + Wpf256.BaseHelper.DateToYYYY(DateTime.Now) + "\\" +
                        Wpf256.BaseHelper.DateToMM(DateTime.Now) + "\\" +
                        Wpf256.BaseHelper.DateToDD(DateTime.Now) + "\\";
                    Wpf256.FilesHelper.MoveFile(FileFullPath, TargetFolder);
                }
            }
        }
        #endregion

        #region GenFiles
        private string GenFiles(EdlDRO.dgShipmentFileSum objSum, ReportClass oCR, DataTable oDT, DataTable oDE,
            List<Edl256.dtColumnFormat> oCF, string Title)
        {
            string ErrorMsg = "";
            try
            {
                bool VerticalOrientarion = true;
                objSum.Folder = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\" + objSum.CarrierName.Trim() + (objSum.FileZip ? "\\ZIP" : ""));
                if (objSum.FilePdf || objSum.FileXls)
                {
                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            Wpf256.ReportHelper.Build(oCR, VerticalOrientarion, oDT, "REPORTE DE " + Title, "");
                        }
                        catch (Exception ex)
                        {
                            ErrorMsg = ex.Message;
                        }
                    });
                }
                if (ErrorMsg != "")
                    return ErrorMsg;

                string FileName = Wpf256.BaseHelper.StrZero(objSum.ShipID, 8) + "-" +
                    Wpf256.BaseHelper.StrZero(objSum.CarrierID, 3) + "-" + objSum.CarrierName.Trim();
                if (objSum.FileTxt)
                {
                    string[] TxtFile = Wpf256.TxtFileHelper.WriteDataTableToTXT(objSum.FileEsp ? oDE : oDT, oCF, objSum.Folder, FileName, "TXT",
                        DateFolderType, DateFileType, objSum.TxtHeader, objSum.TxtSchema, objSum.TxtFixed, objSum.TxtSeparator);
                    Attachments.Add(TxtFile[0]);
                    if (TxtFile.Length == 2)
                        Attachments.Add(TxtFile[1]);
                }
                if (objSum.FileXls)
                {
                    string XlsFile = Wpf256.XlsFileHelper.WriteReportToXLS(oCR, objSum.Folder, FileName, "XLS",
                        DateFolderType, DateFileType);
                    Attachments.Add(XlsFile);
                }
                if (objSum.FilePdf)
                {
                    string PdfFile = Wpf256.PdfFileHelper.WriteReportToPDF(oCR, objSum.Folder, FileName, "PDF",
                        DateFolderType, DateFileType);
                    Attachments.Add(PdfFile);
                }
                oCR.Close();
                oCR.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ErrorMsg;
        }
        #endregion

        #region DtgUpdate
        private void dtgUpdate(int Index, int Proc)
        {
            Dispatcher.Invoke(() =>
            {
                dtgShipmentFileCar.Items.Refresh();
                dtgShipmentFileSum.Items.Refresh();
                dtgShipmentFileSum.SelectedIndex = Index;
                if (dtgShipmentFileSum.SelectedItem != null)
                    dtgShipmentFileSum.ScrollIntoView(dtgShipmentFileSum.SelectedItem);
                pgbUpdate(Proc);
            });
        }
        #endregion

        #region dtgSelectionChanged
        private void dtgShipmentFileCar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int Index = dtgShipmentFileCar.SelectedIndex;
            if (Index > -1)
            {
                EdlDRO.cmShipmentFile obj = (EdlDRO.cmShipmentFile)_oEntContext;
                for (int i = 0; i < obj.ShipmentFileSum.Count; i++)
                {
                    if (obj.ShipmentFileCar[Index].CarrierID == obj.ShipmentFileSum[i].CarrierID)
                    {
                        dtgShipmentFileSum.SelectedIndex = i;
                        if (dtgShipmentFileSum.SelectedItem != null)
                            dtgShipmentFileSum.ScrollIntoView(dtgShipmentFileSum.SelectedItem);
                        break;
                    }
                }
            }
        }
        private void dtgShipmentFileSum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int Index = dtgShipmentFileSum.SelectedIndex;
            if (Index > -1)
            {
                var lbl = (Wpf256.CustomControls.ccLblTextBlox)ucParent.FindName("LblProcRun");
                if (lbl != null)
                    lbl.Value = Wpf256.DataGridHelper.GetDataGridTextColumn(dtgShipmentFileSum, Index, dtgShipmentFileSum.Columns.Count - 1);
            }
        }
        #endregion 
    }
}


