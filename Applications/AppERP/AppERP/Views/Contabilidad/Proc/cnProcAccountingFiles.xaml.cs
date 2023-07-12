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
            EdlERP.Contabilidad.cmAppFile def = new EdlERP.Contabilidad.cmAppFile();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DateIni = DateTime.Now;
            def.DateEnd = DateTime.Now;
            _oEntContext = new EdlERP.Contabilidad.cmAppFile();
            string[] Process = { "ARCHIVOS DE CONTABILIDAD" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
            EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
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
                EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
                BrlERP.Contabilidad.brAppFiles oBrl = new BrlERP.Contabilidad.brAppFiles();
                List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
                List<EdlERP.Contabilidad.cmIvaDigital> oColIvaDigital = new List<EdlERP.Contabilidad.cmIvaDigital>();
                List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas> oColIvaAlicuotas = new List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas>();
                foreach (EdlERP.Contabilidad.dgFileTypes item in obj.FileTypes)
                {
                    oCollection.Clear();
                    if (item.Process)
                    {
                        switch (item.FileTypeID)
                        {
                            case 0:
                                oCollection = oBrl.RepPercepcionesActivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 1:
                                oCollection = oBrl.RepPercepcionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 2:
                                oCollection = oBrl.RepRetencionesActivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 3:
                                oCollection = oBrl.RepRetencionesPasivo(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 4:
                                oCollection = oBrl.RepRetencionesGcias(item.FileTypeID, item.FileTypeName, 0, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.PerRetenciones.AddRange(oCollection.OrderBy(x => x.DocDate));
                                break;
                            case 5:
                            case 6:
                                oColIvaDigital = oBrl.RepIvaDigital(item.FileTypeID, item.FileTypeName, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.IvaDigital.AddRange(oColIvaDigital.OrderBy(x => x.RegDate).ThenBy(x => x.CbteTipo).ThenBy(x => x.DocPto).ThenBy(x => x.DocNum));
                                break;
                            case 7:
                            case 8:
                                oColIvaAlicuotas = oBrl.RepIvaDigitalAlicuotas(item.FileTypeID, item.FileTypeName, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                                obj.IvaDigitalAlicuotas.AddRange(oColIvaAlicuotas.OrderBy(x => x.RegDate).ThenBy(x => x.CbteTipo).ThenBy(x => x.DocPto).ThenBy(x => x.DocNum));
                                break;
                        }
                    }
                }
                if (obj.PerRetenciones.Count == 0 & obj.IvaDigital.Count == 0 & obj.IvaDigitalAlicuotas.Count == 0)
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
                    EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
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
            //EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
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
                EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
                oProcRun.Clear();
                pgbBegin(obj.Files.Count());
                int Index = 0;
                foreach (EdlERP.Contabilidad.dgFiles item in obj.Files)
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
        private void GenFile(EdlERP.Contabilidad.cmAppFile obj, EdlERP.Contabilidad.dgFiles item)
        {
            try
            {
                string PathFolder = Wpf256.BaseHelper.UpperCaseFirstLettter(Folder + "\\");
                string FileName = item.FileName.Replace(".TXT", "");
                if (item.Aplicativo.Contains("Libro"))
                {
                    List<EdlERP.Contabilidad.cmIvaDigital> oCollection = obj.IvaDigital.Where(x => x.FileTypeName == item.FileTypeName &
                        x.Periodo == item.Periodo).ToList();
                    pgpBegin(oCollection.Count + 10);
                    if (item.Aplicativo == "LibroVentas")
                        IvaDigitalVentas(obj.WriteSchema, PathFolder, FileName, oCollection, new Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalVentasDataTable());
                    else
                        IvaDigitalCompras(obj.WriteSchema, PathFolder, FileName, oCollection, new Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalComprasDataTable());
                }
                else
                {
                    if (item.Aplicativo.Contains("Alicuotas"))
                    {
                        List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas> oCollection = obj.IvaDigitalAlicuotas.Where(x => x.FileTypeName == item.FileTypeName &
                            x.Periodo == item.Periodo).ToList();
                        pgpBegin(oCollection.Count + 10);
                        if (item.Aplicativo == "AlicuotasVentas")
                            IvaDigitalAlicuotasVentas(obj.WriteSchema, PathFolder, FileName, oCollection, new Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalAlicuotasVentasDataTable());
                        else
                            IvaDigitalAlicuotasCompras(obj.WriteSchema, PathFolder, FileName, oCollection, new Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalAlicuotasComprasDataTable());
                    }
                    else
                    {
                        List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = obj.PerRetenciones.Where(x => x.FileTypeName == item.FileTypeName &
                            x.Aplicativo == item.Aplicativo & x.Periodo == item.Periodo).ToList();
                        string filedesign = item.Aplicativo;
                        if (!item.Aplicativo.Contains("Arciba") & !item.Aplicativo.Contains("Sicore"))
                            filedesign = item.Aplicativo + item.FileTypeName.Substring(0, 1) + item.FileTypeName.Substring(1, 2).ToLower();
                        List<EdlERP.Contabilidad.cmPerRetenciones> oColGroups = oCollection.GroupBy(x => new { x.AfipCode }).
                            Select(y => new EdlERP.Contabilidad.cmPerRetenciones { AfipCode = y.First().AfipCode }).ToList();
                        foreach (var iteg in oColGroups)
                        {
                            string AfipCode = iteg.AfipCode;
                            pgpBegin(oCollection.Where(x => x.AfipCode == AfipCode).ToList().Count + 10);
                            switch (filedesign)
                            {
                                case "Sircar1Per":
                                    Sircar1Per(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSircar1PerDataTable());
                                    break;
                                case "Sircar2Per":
                                    Sircar2Per(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSircar2PerDataTable());
                                    break;
                                case "Sircar1Ret":
                                    Sircar1Ret(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSircar1RetDataTable());
                                    break;
                                case "Sircar2Ret":
                                    Sircar2Ret(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSircar2RetDataTable());
                                    break;
                                case "SiferePer":
                                    SiferePer(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSiferePerDataTable());
                                    break;
                                case "SifereRet":
                                    SifereRet(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSifereRetDataTable());
                                    break;
                                case "SiagerPer":
                                    SiagerPer(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSiagerPerDataTable());
                                    break;
                                case "SiagerRet":
                                    SiagerRet(obj.WriteSchema, PathFolder, AfipCode + "-" + FileName,
                                        oCollection.Where(x => x.AfipCode == AfipCode).ToList(),
                                        new Reports.Contabilidad.dsArcContabilidad.dtSiagerRetDataTable());
                                    break;
                                case "Sicore":
                                    Sicore(obj.WriteSchema, PathFolder, FileName, oCollection,
                                        new Reports.Contabilidad.dsArcContabilidad.dtSicoreDataTable());
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                item.ErrorMsg = ex.Message;
            }
        }
        #endregion

        #region Sircar1Per
        private void Sircar1Per(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSircar1PerDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                EdlERP.Contabilidad.ffSircar1Per oFile = new EdlERP.Contabilidad.ffSircar1Per();
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int Renglon = Index + 1;
                    //borrar int TipoRegimen = oFile.GetTipoRegimen(item.AfipCode);
                    int ComprobanteTipo = oFile.GetComprobanteTipo(item.Doc, item.CbteTipo);
                    dt.AdddtSircar1PerRow(Renglon,
                        ComprobanteTipo,
                        item.DocLet,
                         Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                         item.Cuit,
                         item.DocDate,
                         item.AmountGrav,
                         item.Tasa,
                         item.AmountTax,
                         item.TipoRegimen,
                         item.AfipCode);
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

        #region Sircar2Per
        private void Sircar2Per(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSircar2PerDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                EdlERP.Contabilidad.ffSircar2Per oFile = new EdlERP.Contabilidad.ffSircar2Per();
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int Renglon = Index + 1;
                    //borrar int TipoRegimen = oFile.GetTipoRegimen(item.AfipCode);
                    int ComprobanteTipo = oFile.GetComprobanteTipo(item.Doc, item.CbteTipo);
                    //borrar int TipoOperacion = oFile.GetTipoOperacion(item.AfipCode, item.IngBTypeID);
                    string ConstanciaNumero = oFile.GetComprobanteTipo(item.AsoDoc, item.AsoCbteTipo).ToString() +
                        item.AsoLet + Edl256.Helper.StrZero(item.AsoPto, 4) + Edl256.Helper.StrZero(item.AsoNum, 8);
                    dt.AdddtSircar2PerRow(Renglon,
                        ComprobanteTipo,
                        item.DocLet,
                         Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                         item.Cuit,
                         item.DocDate,
                         item.AmountGrav,
                         item.Tasa,
                         item.AmountTax,
                         item.TipoRegimen,
                         item.AfipCode,
                         item.TipoOperacion,
                         ConstanciaNumero);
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

        #region Sircar1Ret
        private void Sircar1Ret(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSircar1RetDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                EdlERP.Contabilidad.ffSircar1Ret oFile = new EdlERP.Contabilidad.ffSircar1Ret();
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int Renglon = Index + 1;
                    //int TipoRegimen = oFile.GetTipoRegimen(item.AfipCode);
                    int ComprobanteOrigen = 1;  // 1-generado por software propio, 2-generado por sircar
                    int ComprobanteTipo = 1; // 1-comprobante de retencion, 2-comprobante de anulacion de retencion
                    dt.AdddtSircar1RetRow(Renglon,
                        ComprobanteOrigen,
                        ComprobanteTipo,
                         Edl256.Helper.StrZero(item.CerPto, 4) + Edl256.Helper.StrZero(Convert.ToInt32(item.CerNum), 8),
                         item.Cuit,
                         item.DocDate,
                         item.AmountGrav,
                         item.Tasa,
                         item.AmountTax,
                         item.TipoRegimen,
                         item.AfipCode);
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

        #region Sircar2Ret
        private void Sircar2Ret(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSircar2RetDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                EdlERP.Contabilidad.ffSircar2Ret oFile = new EdlERP.Contabilidad.ffSircar2Ret();
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int Renglon = Index + 1;
                    //borrar int TipoRegimen = oFile.GetTipoRegimen(item.AfipCode);
                    int ComprobanteOrigen = 1;  // 1-generado por software propio, 2-generado por sircar
                    int ComprobanteTipo = 1; // 1-comprobante de retencion, 2-comprobante de anulacion de retencion
                    //borrar int TipoOperacion = oFile.GetTipoOperacion(item.AfipCode, item.IngBTypeID);
                    string ConstanciaNumero = Edl256.Helper.StrZero(item.CerPto, 6) + Edl256.Helper.StrZero(Convert.ToInt32(item.CerNum), 8);
                    string ConstanciaOriginal = Edl256.Helper.StrZero(0, 14);
                    dt.AdddtSircar2RetRow(Renglon,
                        ComprobanteOrigen,
                        ComprobanteTipo,
                         Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                         item.Cuit,
                         item.DocDate,
                         item.AmountGrav,
                         item.Tasa,
                         item.AmountTax,
                         item.TipoRegimen,
                         item.AfipCode,
                         item.TipoOperacion,
                         item.DocDate,
                         ConstanciaNumero,
                         ConstanciaOriginal);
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

        #region SiferePer
        private void SiferePer(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSiferePerDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    string ComprobanteTipo = "F";
                    switch (item.Doc)
                    {
                        case "NC":
                            ComprobanteTipo = "C";
                            break;
                        case "ND":
                            ComprobanteTipo = "D";
                            break;
                    }
                    dt.AdddtSiferePerRow(item.AfipCode.Trim().PadLeft(3),
                        item.Cuit.Substring(0, 2) + "-" + item.Cuit.Substring(2, 8) + "-" + item.Cuit.Substring(10, 1),
                        item.DocDate,
                        item.DocPto,
                        item.DocNum,
                        ComprobanteTipo,
                        item.DocLet,
                        item.AmountTax);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffSiferePer oFile = new EdlERP.Contabilidad.ffSiferePer();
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

        #region SifereRet
        private void SifereRet(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSifereRetDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    string ComprobanteTipo = "R";
                    string ComprobanteLetra = "";
                    string ComprobanteOriginal = "00000000" + Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8);
                    Int64 toto = Convert.ToInt64(item.CerNum);
                    string sulti = Convert.ToInt64(item.CerNum) != 0 ? item.CerNum : item.DocNum.ToString();
                    if (item.CerNum.Length > 16)
                    {
                        int dif = item.CerNum.Length - 16;
                        item.CerPto = Convert.ToInt32(item.CerNum.Substring(0, dif));
                        item.CerNum = item.CerNum.Substring(dif, 16);
                    }
                    dt.AdddtSifereRetRow(item.AfipCode.Trim().PadLeft(3),
                        item.Cuit.Substring(0, 2) + "-" + item.Cuit.Substring(2, 8) + "-" + item.Cuit.Substring(10, 1),
                        item.DocDate,
                        Convert.ToInt64(item.CerNum) != 0 ? item.CerPto : item.DocPto,
                        Convert.ToInt64(item.CerNum) != 0 ? item.CerNum : item.DocNum.ToString(),
                        ComprobanteTipo,
                        ComprobanteLetra,
                        ComprobanteOriginal,
                        item.AmountTax);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffSifereRet oFile = new EdlERP.Contabilidad.ffSifereRet();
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

        #region SiagerPer
        private void SiagerPer(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSiagerPerDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    string TipoAgente = "1";    //Percepcion
                    string MotivoMovimiento = item.IngBTypeID == 2 ? "62" : "61";   // NoInscripto 62
                    string ComprobanteTipo = "F";
                    string Anulacion = "0";
                    string ConvenioMultilateral = item.IngBTypeID == 5 ? "1" : "0";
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
                        ComprobanteTipo.PadRight(6),
                        item.DocLet,
                        Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                        item.AmountGrav < 0 ? item.AmountGrav * -1 : item.AmountGrav,
                        item.Tasa,
                        item.AmountTax < 0 ? item.AmountTax * -1 : item.AmountTax,
                        Anulacion,
                        ConvenioMultilateral);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffSiagerPer oFile = new EdlERP.Contabilidad.ffSiagerPer();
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

        #region SiagerRet
        private void SiagerRet(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSiagerRetDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    // los importes siempre van en positivo inclusive en las notas de credito
                    string TipoAgente = "2";    //Retencion
                    string MotivoMovimiento = item.IngBTypeID == 2 ? "62" : "61";   // NoInscripto 62
                    string ComprobanteTipo = "R";
                    string Anulacion = "0";
                    string ConvenioMultilateral = item.IngBTypeID == 5 ? "1" : "0";
                    dt.AdddtSiagerRetRow(TipoAgente,
                        MotivoMovimiento,
                        item.Cuit,
                        Edl256.Helper.StrZero(item.CerPto, 4) + Edl256.Helper.StrZero(Convert.ToInt32(item.CerNum), 8),
                        item.DocDate,
                        item.DocDate,
                        ComprobanteTipo.PadRight(6),
                        item.DocLet,
                        Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8),
                        item.AmountGrav < 0 ? item.AmountGrav * -1 : item.AmountGrav,
                        item.Tasa,
                        item.AmountTax < 0 ? item.AmountTax * -1 : item.AmountTax,
                        Anulacion,
                        ConvenioMultilateral);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffSiagerRet oFile = new EdlERP.Contabilidad.ffSiagerRet();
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

        #region Sicore
        private void Sicore(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSicoreDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int ComprobanteCodigo = 6;      // orden de pago
                    int CodigoImpuesto = 217;       // impuesto a las ganancias
                    int CodigoRegimen = item.GciaTypeID;
                    int CodigoOperacion = 1;
                    int CodigoCondicion = 1;        // inscripto
                    int RetencionSupendidos = 0;    // ninguno
                    int DocumentoTipo = 80;         // cuit
                    decimal PorcentajeExclusion = item.PerExclusion;
                    decimal ComprobanteImporte = item.AmountGrav + item.AmountTax;
                    string DocumentoNumero = "000000000" + item.Cuit;
                    string FechaBoletin = "00/01/1900";

                    dt.AdddtSicoreRow(ComprobanteCodigo,
                        item.DocDate,
                        Edl256.Helper.StrZero(item.DocPto, 4) + Edl256.Helper.StrZero(item.DocNum, 8) + "    ",
                        ComprobanteImporte,
                        CodigoImpuesto,
                        CodigoRegimen,
                        CodigoOperacion,
                        item.AmountGrav,
                        item.DocDate,
                        CodigoCondicion,
                        RetencionSupendidos,
                        item.AmountTax,
                        PorcentajeExclusion,
                        FechaBoletin,
                        DocumentoTipo,
                        DocumentoNumero,
                        Edl256.Helper.StrZero(item.CerPto, 6) + Edl256.Helper.StrZero(Convert.ToInt32(item.CerNum), 8));
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffSicore oFile = new EdlERP.Contabilidad.ffSicore();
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

        #region IvaDigitalVentas
        private void IvaDigitalVentas(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmIvaDigital> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalVentasDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmIvaDigital item in oCollection)
                {
                    int DocumentoTipo = 80;
                    string DocumentoNumero = "000000000" + item.Cuit;
                    decimal ImportePerNca = 0;
                    decimal ImportePerNac = 0;
                    dt.AdddtIvaDigitalVentasRow(item.RegDate, item.CbteTipo,
                        item.DocPto, item.DocNum, item.DocNum,
                        DocumentoTipo, DocumentoNumero,
                        item.TaxName.Length > 30 ? item.TaxName.Substring(0, 30) : item.TaxName,
                        item.Amount,
                        item.AmountNGra,
                        ImportePerNca,
                        item.AmountExe,
                        ImportePerNac,
                        item.AmountPIBr,
                        item.AmountPMun,
                        item.AmountIInt,
                        item.CodigoMoneda, item.TipoCambio,
                        item.IvaTasas, item.CodigoOperacion,
                        item.AmountOTri, item.DueDate);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffIvaDigitalVentas oFile = new EdlERP.Contabilidad.ffIvaDigitalVentas();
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

        #region IvaDigitalCompras
        private void IvaDigitalCompras(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmIvaDigital> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalComprasDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmIvaDigital item in oCollection)
                {
                    string CuitEmisor = "00000000000";
                    string DenominacionEmisor = "";
                    int DocumentoTipo = 80;
                    string DocumentoNumero = "000000000" + item.Cuit;
                    string DespachoImportacion = "                ";
                    decimal ImporteIvaComision = 0;
                    decimal ImportePerNac = 0;
                    dt.AdddtIvaDigitalComprasRow(item.RegDate, item.CbteTipo,
                        item.DocPto, item.DocNum, DespachoImportacion,
                        DocumentoTipo, DocumentoNumero,
                        item.TaxName.Length > 30 ? item.TaxName.Substring(0, 30) : item.TaxName,
                        item.Amount,
                        item.AmountNGra,
                        item.AmountExe,
                        item.AmountPIva,
                        ImportePerNac,
                        item.AmountPIBr,
                        item.AmountPMun,
                        item.AmountIInt,
                        item.CodigoMoneda, item.TipoCambio,
                        item.IvaTasas, item.CodigoOperacion,
                        item.AmountIva,
                        item.AmountOTri,
                        CuitEmisor, DenominacionEmisor,
                        ImporteIvaComision);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffIvaDigitalCompras oFile = new EdlERP.Contabilidad.ffIvaDigitalCompras();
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

        #region IvaDigitalAlicuotasVentas
        private void IvaDigitalAlicuotasVentas(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalAlicuotasVentasDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmIvaDigitalAlicuotas item in oCollection)
                {
                    dt.AdddtIvaDigitalAlicuotasVentasRow(item.CbteTipo,
                        item.DocPto, item.DocNum,
                        item.AmountGrav,
                        item.IvaCodigo,
                        item.AmountIva);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffIvaDigitalAlicuotasVentas oFile = new EdlERP.Contabilidad.ffIvaDigitalAlicuotasVentas();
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

        #region IvaDigitalAlicuotasCompras
        private void IvaDigitalAlicuotasCompras(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtIvaDigitalAlicuotasComprasDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].RegDate);
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmIvaDigitalAlicuotas item in oCollection)
                {
                    int DocumentoTipo = 80;
                    string DocumentoNumero = "000000000" + item.Cuit;
                    dt.AdddtIvaDigitalAlicuotasComprasRow(item.CbteTipo,
                        item.DocPto, item.DocNum,
                        DocumentoTipo, DocumentoNumero,
                        item.AmountGrav,
                        item.IvaCodigo,
                        item.AmountIva);
                    Index++;
                    pgpUpdate(Index);
                }
                EdlERP.Contabilidad.ffIvaDigitalAlicuotasCompras oFile = new EdlERP.Contabilidad.ffIvaDigitalAlicuotasCompras();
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

        #region Sircar2RetMI
        private void Sircar2RetMI(bool WriteSchema, string PathFolder, string FileName,
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection,
            Reports.Contabilidad.dsArcContabilidad.dtSircar2RetDataTable dt)
        {
            try
            {
                string DateFolder = Edl256.Helper.DateToYYYYMMDD(oCollection[0].DocDate);
                EdlERP.Contabilidad.ffSircar2Ret oFile = new EdlERP.Contabilidad.ffSircar2Ret();
                int Index = 0;
                foreach (EdlERP.Contabilidad.cmPerRetenciones item in oCollection)
                {
                    int Renglon = Index + 1;
                    int ComprobanteOrigen = 1;  // 1-generado por software propio, 2-generado por sircar
                    int ComprobanteTipo = 1; // 1-comprobante de retencion, 2-comprobante de anulacion de retencion
                    string ConstanciaNumero = Edl256.Helper.StrZero(item.CerPto, 6) + Edl256.Helper.StrZero(Convert.ToInt32(item.CerNum), 8);
                    string ConstanciaOriginal = Edl256.Helper.StrZero(0, 14);
                    //MODIFICACIONES MISIONES///////////////////////////////////
                    //EN LUGAR DEL NUMERO DE CERTIFICADO DEBE SALIR TODO EN CERO
                    string ComprobanteCero = Edl256.Helper.StrZero(0, 2);
                    ////////////////////////////////////////////////////////////
                    dt.AdddtSircar2RetRow(Renglon,
                        ComprobanteOrigen,
                        ComprobanteTipo,
                        ComprobanteCero,
                         item.Cuit,
                         item.DocDate,
                         item.AmountGrav,
                         item.Tasa,
                         item.AmountTax,
                         item.TipoRegimen,
                         item.AfipCode,
                         item.TipoOperacion,
                         item.DocDate,
                         ConstanciaNumero,
                         ConstanciaOriginal);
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


