using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Printing;
using System.Management;

namespace AppLog
{
    public class PrintersHelper
    {
        #region GetNetworkPrinters
        public static List<PrintQueue> GetNetworkPrinters(string PrintServer)
        {
            PrintServer = @"\\" + PrintServer;
            List<PrintQueue> RetVal = new List<PrintQueue>();
            try
            {
                PrintServer printServer = new PrintServer(PrintServer);
                PrintQueueCollection printQueues = printServer.GetPrintQueues();
                RetVal = (from pqs in printQueues
                          select pqs).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetLocalPrinters
        public static int qPrinters = 0;
        public static string GetLocalPrintersName()
        {
            string RetVal = "";
            try
            {
                ManagementObjectSearcher search = new ManagementObjectSearcher("select * from Win32_Printer");
                ManagementObjectCollection results = search.Get();
                foreach (ManagementObject printer in results)
                {
                    RetVal += printer["Name"].ToString() + (Convert.ToBoolean(printer["Default"]) == true ? " [Predeterminada]" : "") + Environment.NewLine;
                }
                qPrinters = results.Count;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        public static List<string> GetLocalPrintersList()
        {
            List<string> RetVal = new List<string>();
            try
            {
                ManagementObjectSearcher search = new ManagementObjectSearcher("select * from Win32_Printer");
                ManagementObjectCollection results = search.Get();
                foreach (ManagementObject printer in results)
                {
                    RetVal.Add(printer["Name"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetPrinterInfo
        public static string GetPrinterInfo(string PrinterName)
        {
            string RetVal = "";
            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + PrinterName.Replace("\\", "\\\\") + "'";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, @oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                foreach (ManagementObject oItem in oObjectCollection)
                {
                    RetVal += "Name: " + oItem["Name"].ToString() + Environment.NewLine;
                    RetVal += "PortName: " + oItem["PortName"].ToString() + Environment.NewLine;
                    RetVal += "DriverName: " + oItem["DriverName"].ToString() + Environment.NewLine;
                    RetVal += "DeviceID: " + oItem["DeviceID"].ToString() + Environment.NewLine;
                    RetVal += "Shared: " + oItem["Shared"].ToString() + Environment.NewLine;
                    foreach (PropertyData property in oItem.Properties)
                    {
                        if (property.Name.Contains("Location") && property.Value != "")
                        {
                            RetVal += "Location: " + property.Value;
                        }
                    }
                    RetVal += "---------------------------------------------------------------"+ Environment.NewLine;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region AddPrinter
        public static bool AddPrinter(string sPrinterName)
        {
            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                ManagementClass oPrinterClass = new ManagementClass(new ManagementPath("Win32_Printer"), null);
                ManagementBaseObject oInputParameters = oPrinterClass.GetMethodParameters("AddPrinterConnection");
                oInputParameters.SetPropertyValue("Name", sPrinterName);
                oPrinterClass.InvokeMethod("AddPrinterConnection", oInputParameters, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region RenamePrinter
        public static void RenamePrinter(string PrinterName, string NewName)
        {
            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + PrinterName.Replace("\\", "\\\\") + "'";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                if (oObjectCollection.Count != 0)
                {
                    foreach (ManagementObject oItem in oObjectCollection)
                    {
                        oItem.InvokeMethod("RenamePrinter", new object[] { NewName });
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region DeletePrinter
        public static bool DeletePrinter(string PrinterName)
        {
            try
            {
                ConnectionOptions options = new ConnectionOptions();
                options.EnablePrivileges = true;
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath, options);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + PrinterName.Replace("\\", "\\\\") + "'";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                if (oObjectCollection.Count != 0)
                {
                    foreach (ManagementObject oItem in oObjectCollection)
                    {
                        oItem.Delete();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return false;
        }
        #endregion

        #region DeletePrinters
        public static bool DeletePrinters()
        {
            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                if (oObjectCollection.Count != 0)
                {
                    foreach (ManagementObject oItem in oObjectCollection)
                    {
                        if (!oItem.ToString().Contains("PDF") &&
                        !oItem.ToString().Contains("Microsoft XPS Document Writer") &&
                        !oItem.ToString().Contains("Fax") &&
                        !oItem.ToString().Contains("Enviar a OneNote"))
                        {
                            DeletePrinter(oItem["DeviceID"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return true;
        }
        #endregion

        #region SetDefaultPrinter
        public static void SetDefaultPrinter(string PrinterName)
        {
            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + PrinterName.Replace("\\", "\\\\") + "'";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                if (oObjectCollection.Count != 0)
                {
                    foreach (ManagementObject oItem in oObjectCollection)
                    {
                        oItem.InvokeMethod("SetDefaultPrinter", new object[] { PrinterName });
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDefaultPrinter
        public static string GetDefaultPrinterName()
        {
            var query = new ObjectQuery("SELECT * FROM Win32_Printer");
            var searcher = new ManagementObjectSearcher(query);

            foreach (ManagementObject mo in searcher.Get())
            {
                if (((bool?)mo["Default"]) ?? false)
                {
                    return mo["Name"] as string;
                }
            }

            return null;
        }
        #endregion

        #region IsPrinterInstalled
        public static bool IsPrinterInstalled(string PrinterName)
        {
            ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
            oManagementScope.Connect();

            SelectQuery oSelectQuery = new SelectQuery();
            oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + PrinterName.Replace("\\", "\\\\") + "'";

            ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, oSelectQuery);
            ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();

            return oObjectCollection.Count > 0;
        }
        #endregion

        #region ReplacePrinter
        public static void ReplacePrinter(string RplPrinter, string NewPrinter, string PrintServers)
        {
            try
            {
                string[] PrintServer = PrintServers.Split(',');
                for (int i = 0; i < PrintServer.Length; i++)
                {
                    PrintServer PrnSvr = new PrintServer(@"\\"+PrintServer[i]);
                    PrintQueue RplPrnQueue = new PrintQueue(PrnSvr, RplPrinter, PrintSystemDesiredAccess.AdministratePrinter);
                    PrintQueue NewPrnQueue = new PrintQueue(PrnSvr, NewPrinter, PrintSystemDesiredAccess.AdministratePrinter);
                    NewPrnQueue.Location = NewPrnQueue.Location;
                    NewPrnQueue.Comment = NewPrnQueue.Comment;
                    NewPrnQueue.Commit();
                    RplPrnQueue.Location = "";
                    RplPrnQueue.Comment = "";
                    RplPrnQueue.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
