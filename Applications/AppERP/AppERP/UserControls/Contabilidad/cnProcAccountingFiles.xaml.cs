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

namespace AppERP
{
    public partial class cnProcAccountingFiles : Wpf256.cnProm
    {
        private string FolderDefault = "";
        private string Folder = "";
        public cnProcAccountingFiles()
        {
            EdlERP.cmAccountingFile def = new EdlERP.cmAccountingFile();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DateIni = DateTime.Now;
            def.DateEnd = DateTime.Now;
            _oEntContext = new EdlERP.cmAccountingFile();
            string[] Process = { "ARCHIVOS DE CONTABILIDAD" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
            EdlERP.cmAccountingFile obj = (EdlERP.cmAccountingFile)_oEntContext;
            dtgFileTypes.ItemsSource = obj.FileTypes;
            dtgFiles.ItemsSource = obj.Files;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FolderDefault = GetProcFolder();
            ucFolder.Text = FolderDefault;
        }
        #endregion

        #region Init
        public override void Init()
        {
            base.Init();
            btnSearch.IsEnabled = true;
            dtgFileTypes.IsEnabled = true;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlERP.cmAccountingFile obj = (EdlERP.cmAccountingFile)_oEntContext;
                BrlERP.brRepAccountingFiles oBrl = new BrlERP.brRepAccountingFiles();
                List<EdlERP.cmPerRetenciones> oCollection = new List<EdlERP.cmPerRetenciones>();
                foreach (EdlERP.dgFileTypes item in obj.FileTypes)
                {
                    oCollection.Clear();
                    if (item.Process)
                    {
                        switch (item.FileTypeID)
                        {
                            case 1:
                                oCollection = oBrl.RepPercepcionesActivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PercepcionesActivo.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 2:
                                oCollection = oBrl.RepPercepcionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PercepcionesPasivo.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 3:
                                oCollection = oBrl.RepRetencionesActivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.RetencionesActivo.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 4:
                                oCollection = oBrl.RepRetencionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.RetencionesPasivo.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                        }
                    }
                }
                if (obj.PercepcionesActivo.Count == 0 & 
                    obj.PercepcionesPasivo.Count==0 & 
                    obj.RetencionesActivo.Count==0 & 
                    obj.RetencionesPasivo.Count==0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN DATOS EN ESTE PERIODO");
                }
                else
                {
                    btnSearch.IsEnabled = false;
                    dtgFileTypes.IsEnabled = false;
                    obj.SetCollection();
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
        private void dtgFileTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                    EdlERP.cmAccountingFile obj = (EdlERP.cmAccountingFile)_oEntContext;
                    obj.FileTypes.Update(x => x.Process = !x.Process);
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess(int ProcID)
        {
            Folder = ucFolder.Text;
            string RetVal = "";
            //EdlERP.cmAccountingFile obj = (EdlERP.cmAccountingFile)_oEntContext;
            //if (obj.ShipmentFileSum.Where(x => x.Process).Count() == 0)
            //    RetVal = "NO SE HA SELECCIONADO NINGUN DESPACHO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                EdlERP.cmAccountingFile obj = (EdlERP.cmAccountingFile)_oEntContext;
                oProcRun.Clear();
                pgbBegin(obj.Files.Where(x => x.Process).Count());
                foreach (EdlERP.dgFiles item in obj.Files)
                {
                    GenFile(item);
                    oProcRun.Add(new Edl256.edProcess { ErrorMsg = item.ErrorMsg });
                }


                    int j = 0;
                //for (int i = 0; i < obj.ShipmentFileSum.Count; i++)
                //{
                //    if (obj.ShipmentFileSum[i].Process)
                //    {
                //        if (carrierid != obj.ShipmentFileSum[i].CarrierID)
                //        {
                //            if (carrierid != 0)
                //            {
                //                int files = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid).Count();
                //                int error = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid & !string.IsNullOrEmpty(x.ErrorMsg)).Count();
                //                string flag = error == 0 ? "green" : error == files ? "red" : "yellow";
                //                obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = flag);
                //                if (error == 0)
                //                    SendEmail(carrierid, carriername, emailtoaddress, filezip);
                //                Attachments.Clear();
                //            }
                //            carrierid = obj.ShipmentFileSum[i].CarrierID;
                //            carriername = obj.ShipmentFileSum[i].CarrierName;
                //            emailtoaddress = obj.ShipmentFileSum[i].EmailToAddress;
                //            filezip = obj.ShipmentFileSum[i].FileZip;
                //            obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = "lightgray");
                //        }
                //        ProcShipment(i);
                //        j++;
                //        dtgUpdate(i, j);
                //        oProcRun.Add(new Edl256.edProcess { ErrorMsg = obj.ShipmentFileSum[i].ErrorMsg });
                //    }
                //}
                //if (carrierid != 0)
                //{
                //    int files = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid).Count();
                //    int error = obj.ShipmentFileSum.Where(x => x.CarrierID == carrierid & !string.IsNullOrEmpty(x.ErrorMsg)).Count();
                //    if (error == 0)
                //        SendEmail(carrierid, carriername, emailtoaddress, filezip);
                //    string flag = error == 0 ? "green" : error == files ? "red" : "yellow";
                //    obj.ShipmentFileCar.Where(x => x.CarrierID == carrierid).Update(x => x.Flag = flag);
                //    Dispatcher.Invoke(() =>
                //    {
                //        dtgShipmentFileCar.Items.Refresh();
                //    });
                //}
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    dtgFiles.Items.Refresh();
                });
            }
            return RetVal;
        }
        #endregion

        private void GenFile(EdlERP.dgFiles oFile)
        {
            pgpBegin(10);
        }
    }
}


