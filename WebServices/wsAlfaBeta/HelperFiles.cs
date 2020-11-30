using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wsAlfaBeta
{
    public class HelperFiles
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
                string[] PathFile = HelperFiles.SetFile(TargetFolder, FileName, Extension, DateFolderType, DateFileType);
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
            string DateFolderType = "", string DateFileType = "")
        {
            string[] RetVal = new string[2];
            string PathFolder = Folder;
            DateTime Date = DateTime.Now;
            switch (DateFolderType)
            {
                case "Y":
                    PathFolder = PathFolder + HelperBase.DateToYYYY(Date) + "\\";
                    break;
                case "M":
                    PathFolder = PathFolder + HelperBase.DateToYYYY(Date) + "\\" +
                        HelperBase.DateToMM(Date) + "\\";
                    break;
                case "D":
                    PathFolder = PathFolder + HelperBase.DateToYYYY(Date) + "\\" +
                        HelperBase.DateToMM(Date) + "\\" +
                        HelperBase.DateToDD(Date) + "\\";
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
                    FileName = FileName + "_" + HelperBase.DateToYYYY(Date);
                    break;
                case "M":
                    FileName = FileName + "_" + HelperBase.DateToYYYYMM(Date);
                    break;
                case "D":
                    FileName = FileName + "_" + HelperBase.DateToYYYYMMDD(Date);
                    break;
                case "T":
                    FileName = FileName + "_" + HelperBase.DateToTime(Date);
                    break;
            }
            FileName = FileName + "." + Extension;
            RetVal[0] = PathFolder;
            RetVal[1] = FileName;
            return RetVal;
        }
        #endregion
    }
}
