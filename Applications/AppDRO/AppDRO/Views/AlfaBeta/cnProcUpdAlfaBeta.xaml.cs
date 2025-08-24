using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppDRO
{
    public partial class cnProcUpdAlfaBeta : Wpf256.cnProf
    {
        private string FolderDefault = "";
        private string FolderName = "";
        public cnProcUpdAlfaBeta()
        {
            string[] Process = { "ACTUALIZACION DE PRODUCTOS" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FolderDefault = GetProcFolder();
            ucFolder.Text = FolderDefault;
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess(int ProcID)
        {
            string RetVal = "";
            try
            {
                oFiles.Clear();
                oProcRun.Clear();
                FolderName = ucFolder.Text;
                if (FolderName.Length == 0 || FolderName == "Carpeta")
                    RetVal = "NO SE HA SELECCIONADO LA CARPETA QUE CONTIENE LOS ARCHIVOS A PROCESAR";
                else
                {
                    if (FolderDefault == "") FolderDefault = FolderName;
                    FolderUnZip = FolderDefault + "\\UnZip";
                    Wpf256.FilesHelper.FolderClear(FolderUnZip);
                    string TargetFolder = FolderDefault + "\\Procesados" +
                        "\\" + Wpf256.BaseHelper.DateToYYYY(DateTime.Now) +
                        "\\" + Wpf256.BaseHelper.DateToMM(DateTime.Now);
                    // recorre los archivos
                    var files = Directory.GetFiles(@FolderName, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(s => s.EndsWith(".zip") || s.EndsWith(".dat") || s.EndsWith(".txt")).OrderBy(f => f);
                    foreach (string value in files)
                    {
                        Edl256.edProcFile oFile = new Edl256.edProcFile();
                        oFile.FileName = value.Replace(FolderName + "\\", "").ToUpper();
                        oFile.FullPath = value;
                        oFile.TargetFolder = TargetFolder;
                        oFiles.Add(oFile);
                        if (Wpf256.FilesHelper.GetExtensionFile(value) == ".zip")
                        {
                            Wpf256.FilesHelper.UnZipFile(value, FolderUnZip + "\\" + oFile.FileName);
                        }
                    }
                    //
                    // recorre archivos a procesar en el directorio padre
                    int i = 0;
                    files = Directory.GetFiles(@FolderName, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(s => s.EndsWith(".dat")).OrderBy(f => f);
                    foreach (string value in files)
                    {
                        if (ValidFile(value))
                        {
                            i++;
                            Edl256.edProcess oProc = new Edl256.edProcess();
                            oProc.ProcNo = i;
                            oProc.FullPath = value;
                            oProc.ProcessName = value.Replace(FolderName + "\\", "").ToUpper();
                            oProc.SourceFile = oProc.ProcessName;
                            dtgBegin(oProc);
                        }
                    }
                    files = Directory.GetFiles(@FolderName, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(s => s.EndsWith(".txt")).OrderBy(f => f);
                    foreach (string value in files)
                    {
                        if (ValidFile(value))
                        {
                            i++;
                            Edl256.edProcess oProc = new Edl256.edProcess();
                            oProc.ProcNo = i;
                            oProc.FullPath = value;
                            oProc.ProcessName = value.Replace(FolderName + "\\", "").ToUpper();
                            oProc.SourceFile = oProc.ProcessName;
                            dtgBegin(oProc);
                        }
                    }
                    //
                    // recorre archivos a procesar en directorio o subdirectorios descomprimidos
                    files = Directory.GetFiles(@FolderUnZip, "*.*", SearchOption.AllDirectories)
                        .Where(s => s.EndsWith(".dat")).OrderBy(f => f);
                    foreach (string value in files)
                    {
                        if (ValidFile(value))
                        {
                            i++;
                            Edl256.edProcess oProc = new Edl256.edProcess();
                            oProc.ProcNo = i;
                            oProc.FullPath = value;
                            oProc.ProcessName = value.Replace(FolderName + "\\", "").ToUpper();
                            oProc.ProcessName = oProc.ProcessName.Replace("UNZIP\\", "");
                            oProc.ProcessName = oProc.ProcessName.Replace(".ZIP\\", ".ZIP_");
                            oProc.SourceFile = oProc.ProcessName.Substring(0, oProc.ProcessName.LastIndexOf("_"));
                            dtgBegin(oProc);
                        }
                    }
                    files = Directory.GetFiles(@FolderUnZip, "*.*", SearchOption.AllDirectories)
                        .Where(s => s.EndsWith(".txt")).OrderBy(f => f);
                    foreach (string value in files)
                    {
                        if (ValidFile(value))
                        {
                            i++;
                            Edl256.edProcess oProc = new Edl256.edProcess();
                            oProc.ProcNo = i;
                            oProc.FullPath = value;
                            oProc.ProcessName = value.Replace(FolderName + "\\", "").ToUpper();
                            oProc.ProcessName = oProc.ProcessName.Replace("UNZIP\\", "");
                            oProc.ProcessName = oProc.ProcessName.Replace(".ZIP\\", ".ZIP_");
                            oProc.SourceFile = oProc.ProcessName.Substring(0, oProc.ProcessName.LastIndexOf("_"));
                            dtgBegin(oProc);
                        }
                    }
                    if (i == 0)
                        RetVal = "NO SE ENCONTRARON ARCHIVOS VALIDOS PARA PROCESAR";
                }

            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region ValidFile
        private bool ValidFile(string FileName)
        {
            //MULTIDRO NO SE PROCESA POR QUE FUE REEMPLAZADO POR REGNUEVA
            FileName = FileName.ToUpper();
            bool RetVal = false;
            if (FileName.Contains("ACCIOFAR.TXT") || FileName.Contains("BAREXTRA.TXT") ||
                FileName.Contains("FORMAS.TXT") || FileName.Contains("GTIN1.TXT") ||
                FileName.Contains("MANEXTRA.TXT") || FileName.Contains("MANUAL_NUEVAVERSION.DAT") ||
                FileName.Contains("MONODRO.TXT") ||
                FileName.Contains("NUEVADRO.TXT") || FileName.Contains("REGNUEVA.TXT") ||
                FileName.Contains("TAMANOS.TXT") || FileName.Contains("TIPOUNID") ||
                FileName.Contains("UPOTENCI.TXT") || FileName.Contains("VIAS.TXT") ||
                FileName.Contains("LABORATORIOS.TXT"))
                RetVal = true;
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            pgbBegin(oProcRun.Count);
            try
            {
                for (int i = 0; i < oProcRun.Count; i++)
                {
                    string SourFile = oProcRun[i].SourceFile;
                    string FilePath = oProcRun[i].FullPath;
                    string FileName = oProcRun[i].ProcessName.ToUpper();
                    Wpf256.BaseHelper.ContainsSwitch switchAction = new Wpf256.BaseHelper.ContainsSwitch();
                    switchAction.SingleCaseExecution = true;
                    switchAction.AddCase("ACCIOFAR.TXT", delegate () { FileProcess(i, FilePath, "ACCIOFAR.TXT", 5, 32); });
                    switchAction.AddCase("BAREXTRA.TXT", delegate () { FileProcess(i, FilePath, "BAREXTRA.TXT", SourFile); });
                    switchAction.AddCase("GTIN1.TXT", delegate () { FileProcess(i, FilePath, "GTIN1.TXT", SourFile); });
                    switchAction.AddCase("MANEXTRA.TXT", delegate () { FileProcess(i, FilePath, "MANEXTRA.TXT", SourFile); });
                    switchAction.AddCase("MANUAL_NUEVAVERSION.DAT", delegate () { FileProcess(i, FilePath, "MANUAL_NUEVAVERSION.DAT", SourFile); });
                    switchAction.AddCase("FORMAS.TXT", delegate () { FileProcess(i, FilePath, "FORMAS.TXT", 5, 50); });
                    switchAction.AddCase("MONODRO.TXT", delegate () { FileProcess(i, FilePath, "MONODRO.TXT", 5, 32); });
                    switchAction.AddCase("NUEVADRO.TXT", delegate () { FileProcess(i, FilePath, "NUEVADRO.TXT", 5, 36); });
                    switchAction.AddCase("REGNUEVA.TXT", delegate () { FileProcess(i, FilePath, "REGNUEVA.TXT", SourFile); });
                    switchAction.AddCase("TAMANOS.TXT", delegate () { FileProcess(i, FilePath, "TAMANOS.TXT", 2, 32); });
                    switchAction.AddCase("TIPOUNID.TXT", delegate () { FileProcess(i, FilePath, "TIPOUNID.TXT", 5, 50); });
                    switchAction.AddCase("UPOTENCI.TXT", delegate () { FileProcess(i, FilePath, "UPOTENCI.TXT", 5, 50); });
                    switchAction.AddCase("VIAS.TXT", delegate () { FileProcess(i, FilePath, "VIAS.TXT", 5, 50); });
                    switchAction.AddCase("LABORATORIOS.TXT", delegate () { FileProcess(i, FilePath, "LABORATORIOS.TXT", 5, 50); });
                    switchAction.Perform(FileName);
                    dtgUpdate(i);
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                pgbEnd();
            }
            return RetVal;
        }
        #endregion

        #region FileProcess_Common
        private void FileProcess(int Index, string FilePath, string FileName, int LenCode, int LenDescription)
        {
            int lines = File.ReadAllLines(FilePath).Length;
            int percent = 10;
            int i = 0; int j = 0;
            pgpBegin(percent + 1);
            System.IO.StreamReader file = new System.IO.StreamReader(@FilePath);
            try
            {
                string line;
                List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCols = new List<EdlDRO.AlfaBeta.enAlfaBetaCommon>();
                while ((line = file.ReadLine()) != null)
                {
                    EdlDRO.AlfaBeta.enAlfaBetaCommon oCol = new EdlDRO.AlfaBeta.enAlfaBetaCommon();
                    oCol.Code = Convert.ToInt32(line.Substring(0, LenCode));
                    oCol.Description = line.Substring(LenCode, LenDescription).ToUpper();
                    oCols.Add(oCol);
                    i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                }
                i = 0;
                BrlDRO.AlfaBeta.brUpdAlfaBeta oBiz = new BrlDRO.AlfaBeta.brUpdAlfaBeta();
                switch (FileName)
                {
                    case "ACCIOFAR.TXT":
                        oBiz.AddTherapeuticClass(oCols, App._UserLog);
                        break;
                    case "FORMAS.TXT":
                        oBiz.AddDosageForms(oCols, App._UserLog);
                        break;
                    case "MONODRO.TXT":
                        oBiz.AddDrugs(oCols, App._UserLog);
                        break;
                    case "NUEVADRO.TXT":
                        oBiz.AddMultiDrugs(oCols, App._UserLog);
                        break;
                    case "TAMANOS.TXT":
                        oBiz.AddSizeTypes(oCols, App._UserLog);
                        break;
                    case "TIPOUNID.TXT":
                        oBiz.AddUnitTypes(oCols, App._UserLog);
                        break;
                    case "UPOTENCI.TXT":
                        oBiz.AddUnitsOfMeasurement(oCols, App._UserLog);
                        break;
                    case "VIAS.TXT":
                        oBiz.AddAdministrationMethods(oCols, App._UserLog);
                        break;
                    case "LABORATORIOS.TXT":
                        oBiz.AddLaboratories(oCols, App._UserLog);
                        break;
                }
                oBiz = null;
            }
            catch (Exception ex)
            {
                oProcRun[Index].ErrorMsg = (i > 0 ? "Nº de Linea: " + i.ToString() + " " : "") +
                    ex.Message + Environment.NewLine + ex.StackTrace;
            }
            finally
            {
                file.Close();
                oProcRun[Index].Flag = String.IsNullOrWhiteSpace(oProcRun[Index].ErrorMsg) ? "green" : "red";
            }
        }
        #endregion

        #region FileProcess_Especial
        private void FileProcess(int Index, string FilePath, string FileName, string SourFile)
        {
            int lines = File.ReadAllLines(FilePath).Length;
            int percent = lines < 10 ? lines : 10;
            int i = 0; int j = 0;
            pgpBegin(percent + 1);
            System.IO.StreamReader file = new System.IO.StreamReader(@FilePath);
            try
            {
                BrlDRO.AlfaBeta.brUpdAlfaBeta oBiz = new BrlDRO.AlfaBeta.brUpdAlfaBeta();
                string line;
                switch (FileName)
                {
                    case "BAREXTRA.TXT":
                        List<EdlDRO.AlfaBeta.enAlfaBetaBarextra> oCol1s = new List<EdlDRO.AlfaBeta.enAlfaBetaBarextra>();
                        while ((line = file.ReadLine()) != null)
                        {
                            EdlDRO.AlfaBeta.enAlfaBetaBarextra oCol = new EdlDRO.AlfaBeta.enAlfaBetaBarextra();
                            oCol.AlfaBetaID = Convert.ToInt32(line.Substring(0, 5));
                            oCol.BarCode = line.Substring(5, 13);
                            oCol1s.Add(oCol);
                            i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                        }
                        i = 0;
                        oBiz.UpdBarCode(oCol1s, App._UserLog);
                        break;
                    case "GTIN1.TXT":
                        List<EdlDRO.AlfaBeta.enAlfaBetaGtin> oCol2s = new List<EdlDRO.AlfaBeta.enAlfaBetaGtin>();
                        while ((line = file.ReadLine()) != null)
                        {
                            EdlDRO.AlfaBeta.enAlfaBetaGtin oCol = new EdlDRO.AlfaBeta.enAlfaBetaGtin();
                            oCol.AlfaBetaID = Convert.ToInt32(line.Substring(0, 5));
                            oCol.Gtin = line.Substring(5, 14);
                            oCol2s.Add(oCol);
                            i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                        }
                        i = 0;
                        oBiz.UpdGtin(oCol2s, App._UserLog);
                        break;
                    case "MANEXTRA.TXT":
                        List<EdlDRO.AlfaBeta.enAlfaBetaManextra> oCol3s = new List<EdlDRO.AlfaBeta.enAlfaBetaManextra>();
                        while ((line = file.ReadLine()) != null)
                        {
                            EdlDRO.AlfaBeta.enAlfaBetaManextra oCol = new EdlDRO.AlfaBeta.enAlfaBetaManextra();
                            oCol.FileName = SourFile;
                            oCol.AlfaBetaID = Convert.ToInt32(line.Substring(0, 5));
                            oCol.ZTypeID = Convert.ToInt32(line.Substring(5, 2));
                            oCol.TClassID = Convert.ToInt32(line.Substring(7, 5));
                            oCol.DrugID = Convert.ToInt32(line.Substring(12, 5));
                            oCol.DosageID = Convert.ToInt32(line.Substring(17, 5));
                            oCol.Power = line.Substring(22, 16);
                            oCol.MUnitID = Convert.ToInt32(line.Substring(38, 5));
                            oCol.UTypeID = Convert.ToInt32(line.Substring(43, 5));
                            oCol.AMethID = Convert.ToInt32(line.Substring(48, 5));
                            oCol3s.Add(oCol);
                            i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                        }
                        i = 0;
                        oBiz.UpdManextra(oCol3s, App._UserLog);
                        break;
                    case "MANUAL_NUEVAVERSION.DAT":
                        List<EdlDRO.AlfaBeta.enAlfaBetaManualDat> oCol4s = new List<EdlDRO.AlfaBeta.enAlfaBetaManualDat>();
                        while ((line = file.ReadLine()) != null)
                        {
                            EdlDRO.AlfaBeta.enAlfaBetaManualDat oCol = new EdlDRO.AlfaBeta.enAlfaBetaManualDat();
                            oCol.FileName = SourFile;
                            oCol.Troquel = line.Substring(0, 7);
                            oCol.Name = line.Substring(7, 44).ToUpper();
                            oCol.Detail = line.Substring(51, 24).ToUpper();
                            oCol.IomaMontoFijo = Convert.ToDecimal(line.Substring(75, 8)) / 100;
                            oCol.IomaUso = line.Substring(83, 1);
                            oCol.IomaCobertura = line.Substring(84, 1) == "S" ? true : false;
                            oCol.LaboratoryName = line.Substring(85, 15).ToUpper();
                            oCol.PPrice = Convert.ToDecimal(line.Substring(100, 13)) / 100;
                            oCol.PPriceDate = DateTime.ParseExact(line.Substring(113, 8), "yyyyMMdd", null);
                            switch (line.Substring(121, 1))
                            {
                                case "0":
                                    oCol.CTypeID = 1;
                                    break;
                                case "2":
                                    oCol.CTypeID = 2;
                                    break;
                                case "3":
                                    oCol.CTypeID = 3;
                                    break;
                                case "4":
                                    oCol.CTypeID = 4;
                                    break;
                                case "6":
                                    oCol.CTypeID = 5;
                                    break;
                                case "7":
                                    oCol.CTypeID = 6;
                                    break;
                                case "8":
                                    oCol.CTypeID = 7;
                                    break;
                                case "9":
                                    oCol.CTypeID = 8;
                                    break;
                                case "A":
                                    oCol.CTypeID = 9;
                                    break;
                            }
                            oCol.Imported = line.Substring(122, 1) == "1" ? true : false;
                            oCol.STypeID = Convert.ToInt32(line.Substring(123, 1));
                            oCol.IvaFcia = line.Substring(124, 1) == "1" ? true : false;
                            oCol.PamiCodigoDcto = line.Substring(125, 1);
                            oCol.LaboratoryID = Convert.ToInt32(line.Substring(126, 3));
                            oCol.AlfaBetaID = Convert.ToInt32(line.Substring(129, 5));
                            oCol.Troquel = oCol.Troquel == "99" + line.Substring(129, 5) ? "" : oCol.Troquel;
                            oCol.Discontinued = line.Substring(134, 1) == "1" ? true : false;
                            oCol.BarCode = line.Substring(135, 13);
                            oCol.Units = Convert.ToInt32(line.Substring(148, 4));
                            oCol.ZTypeID = line.Substring(152, 1) == "A" ? 10 : Convert.ToInt32(line.Substring(152, 1));
                            oCol.Cold = line.Substring(153, 1) == "1" ? true : false;
                            oCol.Sifar = line.Substring(154, 1) == "S" ? true : false;
                            oCol.Gravamen = line.Substring(156, 1) == "S" ? true : false;
                            oCol4s.Add(oCol);
                            i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                        }
                        i = 0;
                        oBiz.AddManualDat(oCol4s, App._UserLog);
                        break;
                    //case "MANUAL.DAT":
                    //    List<EdlDRO.AlfaBeta.enAlfaBetaManualDat> oCol4s = new List<EdlDRO.AlfaBeta.enAlfaBetaManualDat>();
                    //    while ((line = file.ReadLine()) != null)
                    //    {
                    //        EdlDRO.AlfaBeta.enAlfaBetaManualDat oCol = new EdlDRO.AlfaBeta.enAlfaBetaManualDat();
                    //        oCol.FileName = SourFile;
                    //        oCol.Troquel = line.Substring(0, 7);
                    //        oCol.Name = line.Substring(7, 44).ToUpper();
                    //        oCol.Detail = line.Substring(51, 24).ToUpper();
                    //        oCol.IomaMontoFijo = Convert.ToDecimal(line.Substring(75, 8)) / 100;
                    //        oCol.IomaUso = line.Substring(83, 1);
                    //        oCol.IomaCobertura = line.Substring(84, 1) == "S" ? true : false;
                    //        oCol.LaboratoryName = line.Substring(85, 15).ToUpper();
                    //        oCol.PPrice = Convert.ToDecimal(line.Substring(100, 10)) / 100;
                    //        oCol.PPriceDate = DateTime.ParseExact(line.Substring(110, 8), "yyyyMMdd", null);
                    //        switch (line.Substring(118, 1))
                    //        {
                    //            case "0":
                    //                oCol.CTypeID = 1;
                    //                break;
                    //            case "2":
                    //                oCol.CTypeID = 2;
                    //                break;
                    //            case "3":
                    //                oCol.CTypeID = 3;
                    //                break;
                    //            case "4":
                    //                oCol.CTypeID = 4;
                    //                break;
                    //            case "6":
                    //                oCol.CTypeID = 5;
                    //                break;
                    //            case "7":
                    //                oCol.CTypeID = 6;
                    //                break;
                    //            case "8":
                    //                oCol.CTypeID = 7;
                    //                break;
                    //            case "9":
                    //                oCol.CTypeID = 8;
                    //                break;
                    //            case "A":
                    //                oCol.CTypeID = 9;
                    //                break;
                    //        }
                    //        oCol.Imported = line.Substring(119, 1) == "1" ? true : false;
                    //        oCol.STypeID = Convert.ToInt32(line.Substring(120, 1));
                    //        oCol.IvaFcia = line.Substring(121, 1) == "1" ? true : false;
                    //        oCol.PamiCodigoDcto = line.Substring(122, 1);
                    //        oCol.LaboratoryID = Convert.ToInt32(line.Substring(123, 3));
                    //        oCol.AlfaBetaID = Convert.ToInt32(line.Substring(126, 5));
                    //        oCol.Troquel = oCol.Troquel == "99" + line.Substring(126, 5) ? "" : oCol.Troquel;
                    //        oCol.Discontinued = line.Substring(131, 1) == "1" ? true : false;
                    //        oCol.BarCode = line.Substring(132, 13);
                    //        oCol.Units = Convert.ToInt32(line.Substring(145, 4));
                    //        //oCol.ZTypeID= Convert.ToInt32(line.Substring(149, 1)); //provoca un error 
                    //        oCol.ZTypeID = line.Substring(149, 1) == "A" ? 10 : Convert.ToInt32(line.Substring(149, 1));
                    //        oCol.Cold = line.Substring(150, 1) == "1" ? true : false;
                    //        oCol.Sifar = line.Substring(151, 1) == "S" ? true : false;
                    //        oCol.Gravamen = line.Substring(153, 1) == "S" ? true : false;
                    //        oCol4s.Add(oCol);
                    //        i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                    //    }
                    //    i = 0;
                    //    oBiz.AddManualDat(oCol4s, App._UserLog);
                    //    break;
                    case "REGNUEVA.TXT":
                        List<EdlDRO.AlfaBeta.enAlfaBetaRegNueva> oCol5s = new List<EdlDRO.AlfaBeta.enAlfaBetaRegNueva>();
                        while ((line = file.ReadLine()) != null)
                        {
                            EdlDRO.AlfaBeta.enAlfaBetaRegNueva oCol = new EdlDRO.AlfaBeta.enAlfaBetaRegNueva();
                            oCol.AlfaBetaID = Convert.ToInt32(line.Substring(0, 5));
                            oCol.MDrugID = Convert.ToInt32(line.Substring(5, 5));
                            oCol.Power = line.Substring(10, 16);
                            oCol.MUnitID = Convert.ToInt32(line.Substring(26, 5));
                            oCol5s.Add(oCol);
                            i++; if ((decimal)(i % (lines / percent)) == 0) { j++; pgpUpdate(j); }
                        }
                        i = 0;
                        oBiz.AddProdMultiDrugs(oCol5s, App._UserLog);
                        break;
                }
                oBiz = null;
            }
            catch (Exception ex)
            {
                oProcRun[Index].ErrorMsg = (i > 0 ? "Nº de Linea: " + i.ToString() + " " : "") +
                    ex.Message + Environment.NewLine + ex.StackTrace;
            }
            finally
            {
                file.Close();
                oProcRun[Index].Flag = String.IsNullOrWhiteSpace(oProcRun[Index].ErrorMsg) ? "green" : "red";
            }
        }
        #endregion
    }
}


