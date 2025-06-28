using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Wpf256
{
    public class FilesHelper
    {
        #region Zip
        public static void UnZipFile(string zipPath, string extractPath)
        {
            try
            {
                if (Directory.Exists(extractPath))
                {
                    FolderClear(extractPath);
                    Directory.Delete(extractPath);
                }
                ZipFile.ExtractToDirectory(zipPath, extractPath, GetEncoding(zipPath));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void UnZipFile(string zipPath, string extractPath, Encoding encoding)
        {
            try
            {
                if (Directory.Exists(extractPath))
                {
                    FolderClear(extractPath);
                    Directory.Delete(extractPath);
                }
                ZipFile.ExtractToDirectory(zipPath, extractPath, encoding);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string ZipFolder(string SourceFolder, string TargetFolder,
            string FileName, string Extension = "ZIP",
            string DateFolderType = "", string DateFileType = "",
            bool ClearFolder = false)
        {
            string pathFile = "";
            try
            {
                string[] PathFile = FilesHelper.SetFile(TargetFolder, FileName, Extension, DateFolderType, DateFileType);
                pathFile = PathFile[0] + PathFile[1];
                if (File.Exists(pathFile))
                {
                    File.Delete(pathFile);
                }
                ZipFile.CreateFromDirectory(SourceFolder, pathFile, CompressionLevel.Fastest, false);
                if (ClearFolder)
                {
                    Directory.Delete(SourceFolder, true);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pathFile;
        }
        #endregion

        #region Folder
        public static void FolderClear(string FolderName)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(FolderName);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
                foreach (DirectoryInfo di in dir.GetDirectories())
                {
                    FolderClear(di.FullName);
                    di.Delete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void DeleteFolderFiles(string FolderName)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(FolderName);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region File
        public static string GetExtensionFile(string filePath)
        {
            return System.IO.Path.GetExtension(filePath).ToLower();
        }
        public static void MoveFile(string FilePath, string TargetFolder)
        {
            try
            {
                if (!System.IO.Directory.Exists(TargetFolder))
                    System.IO.Directory.CreateDirectory(TargetFolder);
                string FileName = FilePath.Substring(FilePath.LastIndexOf("\\") + 1, FilePath.Length - FilePath.LastIndexOf("\\") - 1);
                string TargetFile = TargetFolder + "\\" + FileName;
                if (File.Exists(@TargetFile))
                {
                    File.Delete(@TargetFile);
                }
                File.Move(@FilePath, @TargetFile);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void DeleteFile(string FilePath)
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void ExtractFile(string TargetFolder, string FileName, byte[] DataBinary)
        {
            try
            {
                if (!System.IO.Directory.Exists(TargetFolder))
                    System.IO.Directory.CreateDirectory(TargetFolder);
                File.WriteAllBytes(TargetFolder + "\\" + FileName, DataBinary);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetEncoding
        /// <summary>
        /// Determines a text file's encoding by analyzing its byte order mark (BOM).
        /// Defaults to ASCII when detection of the text file's endianness fails.
        /// </summary>
        /// <param name="filename">The text file to analyze.</param>
        /// <returns>The detected encoding.</returns>
        public static Encoding GetEncoding(string filename)
        {
            // Read the BOM
            var bom = new byte[4];
            using (var file = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                file.Read(bom, 0, 4);
            }

            // Analyze the BOM
            if (bom[0] == 0x2b && bom[1] == 0x2f && bom[2] == 0x76) return Encoding.UTF7;
            if (bom[0] == 0xef && bom[1] == 0xbb && bom[2] == 0xbf) return Encoding.UTF8;
            if (bom[0] == 0xff && bom[1] == 0xfe) return Encoding.Unicode; //UTF-16LE
            if (bom[0] == 0xfe && bom[1] == 0xff) return Encoding.BigEndianUnicode; //UTF-16BE
            if (bom[0] == 0 && bom[1] == 0 && bom[2] == 0xfe && bom[3] == 0xff) return Encoding.UTF32;
            return Encoding.ASCII;
        }
        #endregion

        #region SetFile
        public static string[] SetFile(string Folder, string File, string Extension,
            string DateFolderType = "", string DateFileType = "", string DateFolder = "")
        {
            string[] RetVal = new string[2];
            string PathFolder = Folder;
            DateTime Date = String.IsNullOrEmpty(DateFolder) ? DateTime.Now : DateTime.ParseExact(DateFolder, "yyyyMMdd", null);
            switch (DateFolderType)
            {
                case "Y":
                    PathFolder = PathFolder + BaseHelper.DateToYYYY(Date) + "\\";
                    break;
                case "M":
                    PathFolder = PathFolder + BaseHelper.DateToYYYY(Date) + "\\" +
                        BaseHelper.DateToMM(Date) + "\\";
                    break;
                case "1":
                    PathFolder = PathFolder + BaseHelper.DateToYYYY(Date) + "\\" +
                        BaseHelper.DateToMM(Date) + "\\PQ\\";
                    break;
                case "2":
                    PathFolder = PathFolder + BaseHelper.DateToYYYY(Date) + "\\" +
                        BaseHelper.DateToMM(Date) + "\\SQ\\";
                    break;
                case "D":
                    PathFolder = PathFolder + BaseHelper.DateToYYYY(Date) + "\\" +
                        BaseHelper.DateToMM(Date) + "\\" +
                        BaseHelper.DateToDD(Date) + "\\";
                    break;
            }
            if (PathFolder.Substring(PathFolder.Length - 2, 2) != "\\")
            {
                PathFolder = PathFolder + "\\";
            }
            string FileName = File;
            switch (DateFileType)
            {
                case "Y":
                    FileName = FileName + "_" + BaseHelper.DateToYYYY(Date);
                    break;
                case "M":
                    FileName = FileName + "_" + BaseHelper.DateToYYYYMM(Date);
                    break;
                case "1":
                    FileName = FileName + "_" + BaseHelper.DateToYYYYMM(Date) + "PQ";
                    break;
                case "2":
                    FileName = FileName + "_" + BaseHelper.DateToYYYYMM(Date) + "SQ";
                    break;
                case "D":
                    FileName = FileName + "_" + BaseHelper.DateToYYYYMMDD(Date);
                    break;
                case "H":
                    FileName = FileName + "_" + BaseHelper.DateToTimeYYYYMMDDHHMM(Date);
                    break;
                case "T":
                    FileName = FileName + "_" + BaseHelper.DateToTime(Date);
                    break;
            }
            FileName = FileName + "." + Extension;
            RetVal[0] = PathFolder;
            RetVal[1] = FileName;
            return RetVal;
        }
        #endregion
    }

    #region PdfFileHelper
    public class PdfFileHelper
    {
        public static string WriteReportToPDF(CrystalDecisions.CrystalReports.Engine.ReportClass oCR,
            string PathFolder, string FileName, string Extension = "PDF",
            string DateFolderType = "", string DateFileType = "", string DateFolder = "")
        {
            string pathFile = "";
            try
            {
                string[] PathFile = FilesHelper.SetFile(PathFolder, FileName, Extension, DateFolderType, DateFileType, DateFolder);
                string pathFolder = PathFile[0];
                pathFile = PathFile[0] + PathFile[1];
                if (!Directory.Exists(pathFolder))
                    Directory.CreateDirectory(pathFolder);
                oCR.ExportToDisk(ExportFormatType.PortableDocFormat, pathFile);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pathFile;
        }
    }
    #endregion

    #region TxtFileHelper
    public class TxtFileHelper
    {
        public static string[] WriteDataTableToTXT(DataTable dt, List<Edl256.dtColumnFormat> cf,
            string PathFolder, string FileName, string Extension = "TXT",
            string DateFolderType = "", string DateFileType = "",
            bool WriteHeader = false, bool WriteSchema = false,
            bool FixColumnLength = true, string Separator = "",
            string DecimalSeparator = ".", string DateFolder = "", string CharEndLine="")
        {
            if (string.IsNullOrEmpty(Separator))
            {
                //sino hay separador se fuerza a que las columnas tengan ancho fijo
                FixColumnLength = true;
            }
            string[] RetVal = new string[WriteSchema ? 2 : 1];
            StreamWriter sw = null;
            try
            {
                #region set column format 
                List<Edl256.dtColumnFormat> sf = new List<Edl256.dtColumnFormat>();
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Edl256.dtColumnFormat colFormat = new Edl256.dtColumnFormat();
                    colFormat.Caption = dt.Columns[j].Caption;
                    colFormat.DataType = dt.Columns[j].DataType.ToString();
                    colFormat.MaxLength = dt.Columns[j].MaxLength;
                    if (cf != null)
                    {
                        for (int k = 0; k < cf.Count; k++)
                        {
                            if (dt.Columns[j].Caption == cf[k].Caption)
                            {
                                colFormat.MaxLength = cf[k].MaxLength;
                                colFormat.DecimalPrecision = cf[k].Format == "I" ? 0 : cf[k].DecimalPrecision;
                                colFormat.Format = cf[k].Format;
                                colFormat.Note = cf[k].Note;
                                break;
                            }
                        }
                    }
                    if (colFormat.MaxLength < 0)
                    {
                        switch (colFormat.DataType.ToString().Replace("System.", ""))
                        {
                            case "DateTime":
                                // si quisiera mostrar un datetime con las horas deberia especficicarlo
                                // al estar por defecto determinado que se muestre dd/mm/yy evita que
                                // deba definir el formato mas habitual para este tipo de datos
                                colFormat.Format = "D";
                                colFormat.MaxLength = 8;
                                break;
                            case "Int16":
                            case "Int32":
                            case "Int64":
                                colFormat.DecimalPrecision = 0;
                                colFormat.MaxLength = 5;
                                break;
                            case "Decimal":
                                colFormat.Format = "N";
                                colFormat.MaxLength = 15;
                                colFormat.DecimalPrecision = 2;
                                break;
                        }
                    }
                    sf.Add(colFormat);
                }
                #endregion

                #region write schema
                if (WriteSchema)
                {
                    string[] xPathFile = FilesHelper.SetFile(PathFolder, FileName, "SCH");
                    string xpathFolder = xPathFile[0];
                    string xpathFile = xPathFile[0] + xPathFile[1];
                    RetVal[0] = xpathFile;
                    if (!Directory.Exists(xpathFolder))
                        Directory.CreateDirectory(xpathFolder);
                    StreamWriter sc = null;
                    sc = new StreamWriter(xpathFile, false);
                    //            123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 12345678
                    //             1234567890123456789012345 1234567890 1234567890 1234567890 12345678901234567890 123456789012345678901234567890
                    sc.WriteLine("┌─────────────────────────┬──────────┬──────────┬──────────┬────────────────────┬──────────────────────────────┐");
                    sc.WriteLine("│DESCRIPCION              │ POSICION │ LONGITUD │   TIPO   │      FORMATO       │        OBSERVACIONES         │");
                    sc.WriteLine("├─────────────────────────┼──────────┼──────────┼──────────┼────────────────────┼──────────────────────────────┤");
                    int Position = 1;
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string ColumnName = dt.Columns[i].ColumnName;
                        string DataType = dt.Columns[i].DataType.ToString().ToUpper().Replace("SYSTEM.", "").Replace("DECIMAL", "NUMERIC");
                        int MaxLength = 0;
                        try
                        {
                            MaxLength = sf.Where(x => x.Caption == ColumnName).First().MaxLength;
                        }
                        catch { }
                        if (MaxLength > 0)
                        {
                            string Format = "";
                            string format = sf.Where(x => x.Caption == ColumnName).First().Format;
                            int precision = sf.Where(x => x.Caption == ColumnName).First().DecimalPrecision;
                            string Note = sf.Where(x => x.Caption == ColumnName).First().Note;
                            switch (format)
                            {
                                case "N":
                                case "Z":
                                    if (precision != 0)
                                    {
                                        Format = precision == 1 ? "1 DECIMAL" : precision.ToString().Trim() + " DECIMALES";
                                        if (String.IsNullOrEmpty(Note))
                                        {
                                            if (String.IsNullOrEmpty(DecimalSeparator))
                                                Note = "SIN SEPARADOR DECIMAL";
                                            else
                                                Note = "SEPARADOR DECIMAL (" + DecimalSeparator + ")";
                                        }
                                    }
                                    break;
                                case "D":
                                    Format = "DD/MM/AA";
                                    break;
                                case "T":
                                    Format = "DD/MM/AA hh:mm:ss";
                                    break;
                                default:
                                    Format = format.Length > 1 ? format : "";
                                    break;
                            }
                            string line = "│" + BaseHelper.RSpace(ColumnName, 25) + "│" +
                            BaseHelper.CSpace(BaseHelper.StrZero(Position, 3), 10) + "│" +
                            BaseHelper.LSpace(MaxLength.ToString(), 9) + " │" +
                            BaseHelper.CSpace(DataType, 10) + "│" +
                            BaseHelper.CSpace(Format, 20) + "│" +
                            BaseHelper.RSpace(Note, 30) + "│";
                            Position = Position + MaxLength + Separator.Length;
                            sc.Write(line);
                            sc.WriteLine();
                        }
                    }
                    Position = Position - 1;
                    string longline = "  LONGITUD DEL REGISTRO: " + Position.ToString().Trim() + " CARACTERES";
                    string sepline = +Separator.Length == 0 ? "" : "   DELIMITADO POR (" + Separator + ")";
                    sc.WriteLine("├─────────────────────────┴──────────┴──────────┴──────────┴────────────────────┴──────────────────────────────┤");
                    sc.WriteLine("│" + BaseHelper.RSpace(longline + sepline, 110) + "│");
                    sc.WriteLine("└──────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");
                    sc.Close();
                }
                #endregion

                #region write file
                string[] PathFile = FilesHelper.SetFile(PathFolder, FileName, Extension, DateFolderType, DateFileType, DateFolder);
                string pathFolder = PathFile[0];
                string pathFile = PathFile[0] + PathFile[1];
                RetVal[WriteSchema ? 1 : 0] = pathFile;
                if (!Directory.Exists(pathFolder))
                    Directory.CreateDirectory(pathFolder);
                sw = new StreamWriter(pathFile, false);
                if (WriteHeader)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string ColumnName = dt.Columns[i].ColumnName;
                        if (FixColumnLength)
                        {
                            int MaxLength = 0;
                            MaxLength = sf.Where(x => x.Caption == ColumnName).First().MaxLength;
                            if (MaxLength != 8000 && MaxLength > 0)
                                ColumnName = BaseHelper.RSpace(ColumnName, MaxLength);
                        }
                        else
                        {
                            ColumnName.Trim();
                        }
                        string separator = i == dt.Columns.Count - 1 ? "" : Separator;
                        sw.Write(ColumnName + separator);
                    }
                    sw.WriteLine();
                }
                foreach (DataRow row in dt.Rows)
                {
                    object[] array = row.ItemArray;
                    for (int i = 0; i < array.Length; i++)
                    {
                        string ColumnValue = array[i].ToString();
                        int MaxLength = sf[i].MaxLength;
                        int Precision = sf[i].DecimalPrecision;
                        if (MaxLength > 0)
                        {
                            string Format = sf[i].Format;
                            switch (Format)
                            {
                                case "N":
                                    if (DecimalSeparator != ".")
                                    {
                                        ColumnValue = ColumnValue.Replace(".", DecimalSeparator);
                                    }
                                    break;
                                case "I":
                                    ColumnValue = BaseHelper.DecimalFormat(BaseHelper.ConvertToDecimal(ColumnValue), MaxLength, sf[i].DecimalPrecision);
                                    break;
                                case "Z":
                                case "C":
                                    if (ColumnValue.Contains(",") || Precision > 0)
                                    {
                                        int ComaPos = ColumnValue.IndexOf(",");
                                        if (ComaPos == -1)
                                        {
                                            ColumnValue += "," + BaseHelper.StrZero(0, Precision);
                                        }
                                        string x = ColumnValue.Substring(0, ColumnValue.IndexOf(","));
                                        Int64 toto= Convert.ToInt64(ColumnValue.Substring(0, ColumnValue.IndexOf(",")));
                                        if (toto > 2147483647)
                                        {
                                            int a = 1;
                                        }
                                        int partent = Convert.ToInt32(ColumnValue.Substring(0, ColumnValue.IndexOf(",")));
                                        int PreciMin = ColumnValue.Length - ColumnValue.IndexOf(",") - 1;
                                        if (Precision > PreciMin)
                                            ColumnValue += BaseHelper.StrZero(0, Precision - PreciMin);
                                        int partdec = Convert.ToInt32(ColumnValue.Substring(ColumnValue.IndexOf(",") + 1, Precision));
                                        string partEnt = partent < 0 ? "-" + BaseHelper.StrZero(partent * -1, MaxLength - Precision - DecimalSeparator.Length - 1) :
                                            BaseHelper.StrZero(partent, MaxLength - Precision - DecimalSeparator.Length);
                                        string partDec = BaseHelper.StrZero(partdec, Precision);
                                        ColumnValue = partEnt + DecimalSeparator + partDec;
                                    }
                                    else
                                    {
                                        if (ColumnValue == "0" & Precision > 0 & MaxLength - Precision - 1 > 0)
                                        {
                                            ColumnValue = BaseHelper.StrZero(BaseHelper.ConvertToInt64(ColumnValue), MaxLength - Precision - 1) + DecimalSeparator +
                                                 BaseHelper.StrZero(BaseHelper.ConvertToInt64(ColumnValue), Precision);
                                        }
                                        else
                                        {
                                            ColumnValue = BaseHelper.StrZero(BaseHelper.ConvertToInt64(ColumnValue), MaxLength, Format == "Z" ? true : false);
                                        }
                                    }
                                    break;
                                case "D":
                                    ColumnValue = ColumnValue.Substring(0, 6) + ColumnValue.Substring(8, 2);
                                    break;
                                case "T":
                                    ColumnValue = ColumnValue.Substring(0, 6) + ColumnValue.Substring(8, 2) +
                                        ColumnValue.Substring(10, 9);
                                    break;
                                case "ddMMyyyy":
                                    DateTime Fecha = Convert.ToDateTime(ColumnValue);
                                    ColumnValue = Fecha.ToString(Format);
                                    if (ColumnValue.Length < MaxLength)
                                    {
                                        ColumnValue = ColumnValue.Substring(0, 2) + "/" + ColumnValue.Substring(2, 2) + "/" + ColumnValue.Substring(4, 4);
                                    }
                                    break;
                                case "yyyyMMdd":
                                    DateTime Fecha2 = Convert.ToDateTime(ColumnValue);
                                    ColumnValue = Fecha2.ToString(Format);
                                    if (ColumnValue.Length < MaxLength)
                                    {
                                        ColumnValue = ColumnValue.Substring(4, 4) + "/" + ColumnValue.Substring(2, 2) + "/" + ColumnValue.Substring(0, 2);
                                    }
                                    break;
                            }
                            if (FixColumnLength)
                            {
                                if (MaxLength != 8000)
                                    ColumnValue = Format == "N" ? BaseHelper.LSpace(ColumnValue, MaxLength) :
                                        BaseHelper.RSpace(ColumnValue, MaxLength);
                            }
                            else
                            {
                                ColumnValue.Trim();
                            }
                            string separator = i == array.Length - 1 ? "" : Separator;
                            sw.Write(ColumnValue + separator);
                        }
                    }
                    if(!String.IsNullOrEmpty(CharEndLine))
                    {
                        sw.Write(CharEndLine);
                    }
                    sw.WriteLine();
                }
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sw != null)
                    sw.Close();
            }
            return RetVal;
        }

        #region Create
        public static bool Create(string Folder, string File, string Extension,
            List<Edl256.enTxtLine> colTxtLines,
            string DateFolderType = "", string DateFileType = "")
        {
            bool RetVal = true;
            try
            {
                string[] PathFile = FilesHelper.SetFile(Folder, File, Extension, DateFolderType, DateFileType);
                RetVal = Write(PathFile[0], PathFile[1], colTxtLines);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region Write
        private static bool Write(string PathFolder, string FileName, List<Edl256.enTxtLine> colTxtLines)
        {
            bool RetVal = true;
            try
            {
                string[] PathFile = FilesHelper.SetFile(PathFolder, FileName, "TXT");
                string pathFolder = PathFile[0];
                string pathFile = PathFile[0] + PathFile[1];
                if (!Directory.Exists(pathFolder))
                    Directory.CreateDirectory(pathFolder);
                File.Create(pathFile).Dispose();
                TextWriter tw = new StreamWriter(pathFile);
                for (int i = 0; i < colTxtLines.Count; i++)
                {
                    tw.WriteLine(colTxtLines[i].Line);
                }
                tw.Close();
            }
            catch (Exception ex)
            {
                RetVal = false;
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
    #endregion

    #region XlsFileHelper
    public class XlsFileHelper
    {
        #region WriteReportToXLS
        public static string WriteReportToXLS(CrystalDecisions.CrystalReports.Engine.ReportClass oCR,
            string PathFolder, string FileName, string Extension = "XLS",
            string DateFolderType = "", string DateFileType = "", string DateFolder = "")
        {
            string pathFile = "";
            try
            {
                string[] PathFile = FilesHelper.SetFile(PathFolder, FileName, Extension, DateFolderType, DateFileType, DateFolder);
                string pathFolder = PathFile[0];
                pathFile = PathFile[0] + PathFile[1];
                if (!Directory.Exists(pathFolder))
                    Directory.CreateDirectory(pathFolder);
                oCR.ExportToDisk(ExportFormatType.ExcelRecord, pathFile);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pathFile;
        }
        #endregion

        #region Create
        public static bool Create(string Folder, string File,
        List<Edl256.enXlsRow> colXlsRows,
        string DateFolderType = "", string DateFileType = "")
        {
            bool RetVal = true;
            try
            {
                string[] PathFile = FilesHelper.SetFile(Folder, File, "XLS", DateFolderType, DateFileType);
                string PathFolder = PathFile[0];
                string FileName = PathFile[0] + PathFile[1];
                if (!Directory.Exists(PathFolder))
                {
                    Directory.CreateDirectory(PathFolder);
                }
                FileStream stream = new FileStream(FileName, FileMode.OpenOrCreate);
                ExcelWriter writer = new ExcelWriter(stream);
                writer.BeginWrite();
                for (int i = 0; i < colXlsRows.Count; i++)
                {
                    for (int j = 0; j < colXlsRows[i].Columns.Count; j++)
                    {
                        writer.WriteCell(i, j, colXlsRows[i].Columns[j].Value);
                    }
                }


                //    writer.WriteCell(0, 0, "ExcelWriter Demo");
                //writer.WriteCell(1, 0, "int");
                //writer.WriteCell(1, 1, 10);
                //writer.WriteCell(2, 0, "double");
                //writer.WriteCell(2, 1, 1.5);
                //writer.WriteCell(3, 0, "empty");
                //writer.WriteCell(3, 1);
                writer.EndWrite();
                stream.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region WriteDataTableToXLS
        public static string WriteDataTableToXLS(DataTable DataTable,
            string PathFolder, string FileName, string Extension = "XLS",
            string DateFolderType = "", string DateFileType = "", string DateFolder = "")
        {
            string pathFile = "";
            try
            {
                string[] PathFile = FilesHelper.SetFile(PathFolder, FileName, Extension, DateFolderType, DateFileType, DateFolder);
                string pathFolder = PathFile[0];
                pathFile = PathFile[0] + PathFile[1];
                if (!Directory.Exists(pathFolder))
                    Directory.CreateDirectory(pathFolder);
                int ColumnsCount;

                if (DataTable == null || (ColumnsCount = DataTable.Columns.Count) == 0)
                    throw new Exception("ExportToExcel: Null or empty input table!\n");

                // load excel, and create a new workbook
                Microsoft.Office.Interop.Excel.Application Excel = new Microsoft.Office.Interop.Excel.Application();
                Excel.Workbooks.Add();

                // single worksheet
                Microsoft.Office.Interop.Excel._Worksheet Worksheet = Excel.ActiveSheet;

                object[] Header = new object[ColumnsCount];

                // column headings               
                for (int i = 0; i < ColumnsCount; i++)
                    Header[i] = DataTable.Columns[i].ColumnName;

                Microsoft.Office.Interop.Excel.Range HeaderRange = Worksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[1, 1]), (Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[1, ColumnsCount]));
                HeaderRange.Value = Header;
                HeaderRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                HeaderRange.Font.Bold = true;

                // DataCells
                int RowsCount = DataTable.Rows.Count;
                object[,] Cells = new object[RowsCount, ColumnsCount];

                for (int j = 0; j < RowsCount; j++)
                    for (int i = 0; i < ColumnsCount; i++)
                        Cells[j, i] = DataTable.Rows[j][i];

                Worksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[2, 1]), (Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[RowsCount + 1, ColumnsCount])).Value = Cells;
                try
                {
                    Worksheet.SaveAs(pathFile);
                    Excel.Quit();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pathFile;
        }
        #endregion
    }
    #endregion

    #region ExecelWriter
    public class ExcelWriter
    {
        private Stream stream;
        private BinaryWriter writer;

        private ushort[] clBegin = { 0x0809, 8, 0, 0x10, 0, 0 };
        private ushort[] clEnd = { 0x0A, 00 };


        private void WriteUshortArray(ushort[] value)
        {
            for (int i = 0; i < value.Length; i++)
                writer.Write(value[i]);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcelWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream.</param>
        public ExcelWriter(Stream stream)
        {
            this.stream = stream;
            writer = new BinaryWriter(stream);
        }

        /// <summary>
        /// Writes the text cell value.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="col">The col.</param>
        /// <param name="value">The string value.</param>
        public void WriteCell(int row, int col, string value)
        {
            ushort[] clData = { 0x0204, 0, 0, 0, 0, 0 };
            int iLen = value.Length;
            byte[] plainText = Encoding.ASCII.GetBytes(value);
            clData[1] = (ushort)(8 + iLen);
            clData[2] = (ushort)row;
            clData[3] = (ushort)col;
            clData[5] = (ushort)iLen;
            WriteUshortArray(clData);
            writer.Write(plainText);
        }

        /// <summary>
        /// Writes the integer cell value.
        /// </summary>
        /// <param name="row">The row number.</param>
        /// <param name="col">The column number.</param>
        /// <param name="value">The value.</param>
        public void WriteCell(int row, int col, int value)
        {
            ushort[] clData = { 0x027E, 10, 0, 0, 0 };
            clData[2] = (ushort)row;
            clData[3] = (ushort)col;
            WriteUshortArray(clData);
            int iValue = (value << 2) | 2;
            writer.Write(iValue);
        }

        /// <summary>
        /// Writes the double cell value.
        /// </summary>
        /// <param name="row">The row number.</param>
        /// <param name="col">The column number.</param>
        /// <param name="value">The value.</param>
        public void WriteCell(int row, int col, double value)
        {
            ushort[] clData = { 0x0203, 14, 0, 0, 0 };
            clData[2] = (ushort)row;
            clData[3] = (ushort)col;
            WriteUshortArray(clData);
            writer.Write(value);
        }

        /// <summary>
        /// Writes the empty cell.
        /// </summary>
        /// <param name="row">The row number.</param>
        /// <param name="col">The column number.</param>
        public void WriteCell(int row, int col)
        {
            ushort[] clData = { 0x0201, 6, 0, 0, 0x17 };
            clData[2] = (ushort)row;
            clData[3] = (ushort)col;
            WriteUshortArray(clData);
        }

        /// <summary>
        /// Must be called once for creating XLS file header
        /// </summary>
        public void BeginWrite()
        {
            WriteUshortArray(clBegin);
        }

        /// <summary>
        /// Ends the writing operation, but do not close the stream
        /// </summary>
        public void EndWrite()
        {
            WriteUshortArray(clEnd);
            writer.Flush();
        }
    }
    #endregion
}
