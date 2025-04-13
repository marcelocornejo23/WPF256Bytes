using CrystalDecisions.CrystalReports.Engine;
using Edl256;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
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
    public partial class cnProcSPricesFiles : Wpf256.cnProm
    {
        private string FolderDefault = "";
        private string Folder = "";
        public cnProcSPricesFiles()
        {
            EdlDRO.Ventas.cmPricesFile def = new EdlDRO.Ventas.cmPricesFile();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmPricesFile();
            string[] Process = { "ARCHIVOS DE PRECIOS" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
            EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
            dtgFileTypes.ItemsSource = obj.FileTypes;
            dtgFiles.ItemsSource = obj.Files;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FolderDefault = "C:\\UPDClip\\TXT";
            ucFolder.Text = FolderDefault;
        }
        #endregion

        #region Init
        public override void Init()
        {
            base.Init();
            btnSearch.IsEnabled = true;
            dtgFileTypes.IsEnabled = true;
            EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
            foreach (EdlDRO.Ventas.dgFileTypes item in obj.FileTypes)
            {
                item.Process = true;
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
                obj.PricesListProd.Clear();
                obj.PricesListCust.Clear();
                BrlDRO.Ventas.brPricesFiles oBrl = new BrlDRO.Ventas.brPricesFiles();
                foreach (EdlDRO.Ventas.dgFileTypes item in obj.FileTypes)
                {
                    if (item.Process)
                    {
                        switch (item.FileTypeID)
                        {
                            case 0:
                                oBrl.GetPricesListProd(item.FileName, obj.PricesListProd, Wpf256.bcApplication._UserLog);
                                break;
                            case 1:
                                oBrl.GetPricesListCust(item.FileName, obj.PricesListCust, Wpf256.bcApplication._UserLog);
                                break;
                            case 2:
                                oBrl.GetProductsData(item.FileName, obj.ProductsData, Wpf256.bcApplication._UserLog);
                                break;
                            case 3:
                                oBrl.GetProductsAlfa(item.FileName, obj.ProductsAlfa, Wpf256.bcApplication._UserLog);
                                break;
                        }
                    }
                }
                //if (obj.PricesListProd.Count == 0 & obj.PricesListCust.Count == 0)
                //{
                //    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN DATOS EN ESTE PERIODO");
                //}
                //else
                //{
                //    btnSearch.IsEnabled = false;
                //    dtgFileTypes.IsEnabled = false;
                //    obj.SetCollection();
                //    ucParent.btnEnabled(true);
                //}
                btnSearch.IsEnabled = false;
                dtgFileTypes.IsEnabled = false;
                obj.SetCollection();
                ucParent.btnEnabled(true);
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
                    EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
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
            //EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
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
                EdlDRO.Ventas.cmPricesFile obj = (EdlDRO.Ventas.cmPricesFile)_oEntContext;
                oProcRun.Clear();
                pgbBegin(obj.Files.Count());
                int Index = 0;
                foreach (EdlDRO.Ventas.dgFiles item in obj.Files)
                {
                    GenFile(obj, item);
                    string flag = String.IsNullOrEmpty(item.ErrorMsg) ? "green" : "red";
                    obj.Files.Where(x => x.FileName == item.FileName).Update(x => x.Flag = flag);
                    Index++;
                    Dispatcher.Invoke(() =>
                    {
                        dtgFiles.Items.Refresh();
                        dtgFiles.SelectedIndex = Index;
                        if (dtgFiles.SelectedItem != null)
                        {
                            dtgFiles.ScrollIntoView(dtgFiles.SelectedItem);
                        }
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
        private void GenFile(EdlDRO.Ventas.cmPricesFile obj, EdlDRO.Ventas.dgFiles item)
        {
            try
            {
                string PathFolder = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\");
                string FileName = item.FileName.Replace(".TXT", "");
                switch (item.FileName)
                {
                    case "UpdPList":
                        pgpBegin(obj.PricesListProd.Count + 10);
                        PricesProd(obj.WriteSchema, PathFolder, FileName, obj.PricesListProd,
                            new Reports.Ventas.dsPricesFiles.PricesProdDataTable());
                        break;
                    case "UpdCList":
                        pgpBegin(obj.PricesListCust.Count + 10);
                        PricesCust(obj.WriteSchema, PathFolder, FileName, obj.PricesListCust,
                            new Reports.Ventas.dsPricesFiles.PricesCustDataTable());
                        break;
                    case "UpdPData":
                        pgpBegin(obj.ProductsData.Count + 10);
                        ProductsData(obj.WriteSchema, PathFolder, FileName, obj.ProductsData,
                            new Reports.Ventas.dsPricesFiles.ProductsDataDataTable());
                        break;
                    case "UpdPAlfa":
                        pgpBegin(obj.ProductsAlfa.Count + 10);
                        ProductsAlfa(obj.WriteSchema, PathFolder, FileName, obj.ProductsAlfa,
                            new Reports.Ventas.dsPricesFiles.ProductsAlfaDataTable());
                        break;
                }
            }
            catch (Exception ex)
            {
                item.ErrorMsg = ex.Message;
            }
        }
        #endregion

        #region PricesProd
        private void PricesProd(bool WriteSchema, string PathFolder, string FileName,
            List<EdlDRO.Ventas.cmPricesListProd> oCollection,
            Reports.Ventas.dsPricesFiles.PricesProdDataTable dt)
        {
            try
            {
                int Index = 0;
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                EdlDRO.Ventas.ffPricesProd oFile = new EdlDRO.Ventas.ffPricesProd();

                foreach (EdlDRO.Ventas.cmPricesListProd item in oCollection)
                {
                    int Renglon = Index + 1;
                    dt.AddPricesProdRow(item.PListID, item.ProductID, item.ProdClipID, 
                        item.Units, item.UnitPrice, item.BaseCost, item.PAdjPrec, 
                        item.Disc1, item.Disc2, item.Price, item.PriceUnid, item.PUtiCost);
                    Index++;
                    pgpUpdate(Index);
                }
                string[] TxtFile = Wpf256.TxtFileHelper.WriteDataTableToTXT(dt, oFile.ColumnsFormat, PathFolder, FileName,
                    oFile.Extension, oFile.DateFolderType, oFile.DateFileType,
                    oFile.WriteHeader, WriteSchema, oFile.FixColumnWidth,
                    oFile.Separator, oFile.DecimalSeparator, DateFolder);
                pgpUpdate(Index + 10);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region PricesCust
        private void PricesCust(bool WriteSchema, string PathFolder, string FileName,
            List<EdlDRO.Ventas.cmPricesListCust> oCollection,
            Reports.Ventas.dsPricesFiles.PricesCustDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                EdlDRO.Ventas.ffPricesCust oFile = new EdlDRO.Ventas.ffPricesCust();
                int Index = 0;
                foreach (EdlDRO.Ventas.cmPricesListCust item in oCollection)
                {
                    int Renglon = Index + 1;
                    dt.AddPricesCustRow(item.PListID, item.CustomerID, item.DtoTro, item.DtoHos);
                    Index++;
                    pgpUpdate(Index);
                }
                string[] TxtFile = Wpf256.TxtFileHelper.WriteDataTableToTXT(dt, oFile.ColumnsFormat, PathFolder, FileName,
                    oFile.Extension, oFile.DateFolderType, oFile.DateFileType,
                    oFile.WriteHeader, WriteSchema, oFile.FixColumnWidth,
                    oFile.Separator, oFile.DecimalSeparator, DateFolder);
                pgpUpdate(Index + 10);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region ProductsData
        private void ProductsData(bool WriteSchema, string PathFolder, string FileName,
            List<EdlDRO.Ventas.cmProductData> oCollection,
            Reports.Ventas.dsPricesFiles.ProductsDataDataTable dt)
        {
            try
            {
                int Index = 0;
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                EdlDRO.Ventas.ffProductsData oFile = new EdlDRO.Ventas.ffProductsData();

                foreach (EdlDRO.Ventas.cmProductData item in oCollection)
                {
                    try
                    {
                        int Renglon = Index + 1;
                        dt.AddProductsDataRow(item.ProductID, item.ProdClipID, item.Units,
                            item.HTypeID, item.UpdUPrice, item.UpdLPrice, item.LPrice,
                            Helper.ConvertToDD_MM_YYYY(item.LPriceDate),
                            item.PDisc1, item.PDisc2, item.PDisc3,
                            Helper.ConvertToDD_MM_YYYY(item.PDiscDate),
                            item.UpdBaseCost, item.BaseCost,
                            Helper.ConvertToDD_MM_YYYY(item.BaseCostDate),
                            item.PAdjPrec,
                            Helper.ConvertToDD_MM_YYYY(item.ReplCostDate),
                            item.ErpCos,
                            Helper.ConvertToDD_MM_YYYY(item.CostCtrlDate),
                            item.UpdUnits);
                        Index++;
                        pgpUpdate(Index);
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.Message.ToString();
                        throw ex;
                    }
                }
                string[] TxtFile = Wpf256.TxtFileHelper.WriteDataTableToTXT(dt, oFile.ColumnsFormat, PathFolder, FileName,
                    oFile.Extension, oFile.DateFolderType, oFile.DateFileType,
                    oFile.WriteHeader, WriteSchema, oFile.FixColumnWidth,
                    oFile.Separator, oFile.DecimalSeparator, DateFolder);
                pgpUpdate(Index + 10);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region ProductsAlfa
        private void ProductsAlfa(bool WriteSchema, string PathFolder, string FileName,
            List<EdlDRO.Ventas.cmProductAlfa> oCollection,
            Reports.Ventas.dsPricesFiles.ProductsAlfaDataTable dt)
        {
            try
            {
                int Index = 0;
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                EdlDRO.Ventas.ffProductsAlfa oFile = new EdlDRO.Ventas.ffProductsAlfa();

                foreach (EdlDRO.Ventas.cmProductAlfa item in oCollection)
                {
                    int Renglon = Index + 1;
                    dt.AddProductsAlfaRow(item.AlfaBetaID, item.PPriceDate, item.PPrice);
                    Index++;
                    pgpUpdate(Index);
                }
                string[] TxtFile = Wpf256.TxtFileHelper.WriteDataTableToTXT(dt, oFile.ColumnsFormat, PathFolder, FileName,
                    oFile.Extension, oFile.DateFolderType, oFile.DateFileType,
                    oFile.WriteHeader, WriteSchema, oFile.FixColumnWidth,
                    oFile.Separator, oFile.DecimalSeparator, DateFolder);
                pgpUpdate(Index + 10);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}


