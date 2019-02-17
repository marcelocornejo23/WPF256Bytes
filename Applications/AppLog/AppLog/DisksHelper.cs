using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Diagnostics;

namespace AppLog
{
    public class DisksHelper
    {
        #region GetMappedLogicalDisk
        public static string GetMappedLogicalDisk()
        {
            string RetVal = "";
            try
            {
                var searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_MappedLogicalDisk");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    RetVal += queryObj["ProviderName"].ToString() + "\r\n";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region MapLogicalDisk
        public static void MapLogicalDisk(string DiskLetter, string UNCPath)
        {
            try
            {
                Process Proc = new Process();
                Proc.StartInfo.RedirectStandardOutput = true;
                Proc.StartInfo.UseShellExecute = false;
                Proc.StartInfo.CreateNoWindow = true;
                Proc.StartInfo.FileName = "net.exe";
                Proc.StartInfo.Arguments = string.Format(@"use {0}: {1}", DiskLetter, UNCPath);
                Proc.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region DisconnectDisk
        public static void DisconnectDisk(string DiskLetter)
        {
            try
            {
                Process Proc = new Process();
                Proc.StartInfo.RedirectStandardOutput = true;
                Proc.StartInfo.UseShellExecute = false;
                Proc.StartInfo.CreateNoWindow = true;
                Proc.StartInfo.FileName = "net.exe";
                Proc.StartInfo.Arguments = string.Format(@"use /d {0}:", DiskLetter);
                Proc.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region MapNetLogicalDisk
        public static void MapNetLogicalDisk(string DiskLetter, string Server, string User, string Password)
        {
            try
            {
                string path = string.Format("use {0}: {1}$", DiskLetter, Server, User, Password);
                Process Proc = new Process();
                Proc.StartInfo.FileName = "net";
                Proc.StartInfo.Arguments = path;
                Proc.StartInfo.UseShellExecute = false;
                Proc.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
