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
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 2:
                                oCollection = oBrl.RepPercepcionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 3:
                                oCollection = oBrl.RepRetencionesActivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 4:
                                oCollection = oBrl.RepRetencionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                        }
                    }
                }
                if (obj.PerRetenciones.Count == 0)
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
                pgbBegin(obj.Files.Count());
                int Index = 0;
                foreach (EdlERP.dgFiles item in obj.Files)
                {
                    GenFile(obj, item);
                    string flag = String.IsNullOrEmpty(item.ErrorMsg) ? "green" : "red";
                    obj.Files.Where(x => x.FileName == item.FileName).Update(x => x.Flag = flag);
                    Index++;
                    Dispatcher.Invoke(() =>
                    {
                        dtgFiles.Items.Refresh();
                        dtgFiles.SelectedIndex = Index;
                        dtgFiles.ScrollIntoView(dtgFiles.SelectedItem);
                        pgbUpdate(Index);
                    });
                    oProcRun.Add(new Edl256.edProcess { ErrorMsg = item.ErrorMsg });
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
                    dtgFiles.Items.Refresh();
                });
            }
            return RetVal;
        }
        #endregion

        #region GenFile
        private void GenFile(EdlERP.cmAccountingFile obj, EdlERP.dgFiles item)
        {
            try
            {
                List<EdlERP.cmPerRetenciones> oCollection = obj.PerRetenciones.Where(x => x.FileTypeName == item.FileTypeName &
                    x.Aplicativo == item.Aplicativo & x.Periodo == item.Periodo).ToList();
                pgpBegin(oCollection.Count);
                string filedesign = item.Aplicativo;
                if (!item.Aplicativo.Contains("Arciba"))
                    filedesign = item.Aplicativo + item.FileTypeName.Substring(0, 1) + item.FileTypeName.Substring(1, 2).ToLower();
                switch (filedesign)
                {
                    case "SiagerPer":
                        SiagerPer(oCollection, new Reports.Contabilidad.dsArcContabilidad.dtSiagerPerDataTable());
                        break;
                    case "SiagerRet":
                        SiagerRet(oCollection, new Reports.Contabilidad.dsArcContabilidad.dtSiagerRetDataTable());
                        break;
                }
            }
            catch (Exception ex)
            {
                item.ErrorMsg = ex.Message;
            }
        }
        #endregion

        #region SiferePer
        private void SiagerPer(List<EdlERP.cmPerRetenciones> oCollection, Reports.Contabilidad.dsArcContabilidad.dtSiagerPerDataTable dt)
        {
            try
            {
                int Index = 0;
                //item.DocDate.ToString("dd/MM/yyyy"),
                foreach (EdlERP.cmPerRetenciones item in oCollection)
                {
                    string TipoAgente = "1";    //Percepcion
                    string MotivoMovimiento = "123";
                    string ComprobanteTipo = "F";
                    string Anulacion = "0";
                    switch (item.Doc)
                    {
                        case "NC":
                            ComprobanteTipo = "C";
                            break;
                        case "ND":
                            ComprobanteTipo = "D";
                            break;
                    }
                    dt.AdddtSiagerPerRow(TipoAgente,
                        MotivoMovimiento,
                        item.Cuit,
                        item.DocDate,
                        ComprobanteTipo.PadLeft(6),
                        item.DocLet,
                        Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                        item.AmountGrav,
                        item.Tasa,
                        item.AmountTax,
                        Anulacion,
                        item.AfipCode);
                    Index++;
                    System.Threading.Thread.Sleep(1000);
                    pgpUpdate(Index);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SifereRet
        private void SiagerRet(List<EdlERP.cmPerRetenciones> oCollection, Reports.Contabilidad.dsArcContabilidad.dtSiagerRetDataTable dt)
        {
            int Index = 0;
            foreach (EdlERP.cmPerRetenciones item in oCollection)
            {
                string TipoAgente = "2";    //Retencion
                string MotivoMovimiento = "";
                string ComprobanteTipo = "R";
                //dt.AdddtSiagerRetRow(TipoAgente,
                //    MotivoMovimiento,
                //    item.Cuit,
                //    item.DocDate.ToString("dd/MM/yyyy")
                //    );
                Index++;
                pgpUpdate(Index);
            }
        }
        #endregion
    }
}


