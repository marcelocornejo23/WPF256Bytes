using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Printing;
using System.ComponentModel;
using System.Windows.Controls;

namespace AppLog
{
    public class NetworkResources
    {
        public static void GetResources(Wpf256.bcLogonWindow MainWindow)
        {
            enResources oDat = (enResources)MainWindow.DataContext;
            Wpf256.CustomControls.ccProgressBar pgb = (Wpf256.CustomControls.ccProgressBar)MainWindow.FindName("pgbProcess");
            Wpf256.CustomControls.ccLblTextBox LogicalDisks = (Wpf256.CustomControls.ccLblTextBox)MainWindow.FindName("LogicalDisks");
            Wpf256.CustomControls.ccLblTextBox Printers = (Wpf256.CustomControls.ccLblTextBox)MainWindow.FindName("Printers");
            Button btnContinue = (Button)MainWindow.FindName("btnContinue");

            bool IsReSizeDisks = false;
            bool IsReSizePrinters = false;
            int CountLogicalDisks = 0;
            int CountPrinters = 0;
            try
            {
                pgb.Begin(100);
                #region Servers
                string FilesServers = System.Configuration.ConfigurationManager.AppSettings["FilesServers"];
                string HiddenMapLogicalDisk = System.Configuration.ConfigurationManager.AppSettings["HiddenMapLogicalDisk"];
                string PrintServers = System.Configuration.ConfigurationManager.AppSettings["PrintServers"];
                string PrintServersLocations = System.Configuration.ConfigurationManager.AppSettings["PrintServersLocations"];
                #endregion

                #region User and Computer
                oDat.UserName = Environment.UserName;
                oDat.ComputerName = Environment.MachineName.ToUpper();
                #endregion
                pgb.Update(10);

                #region IP
                oDat.IpAddress = "";
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        oDat.IpAddress = ip.ToString();
                        break;
                    }
                }
                #endregion
                pgb.Update(20);

                #region DelLogicalDisks
                try
                {
                    List<GroupPrincipal> gp = UserGroupOUHelper.GetGroups();
                    foreach (var item in gp)
                    {
                        if (item.Description == "S")
                        {
                            // no se elimina el disco de sistemas applications
                        }
                        else
                            DisksHelper.DisconnectDisk(item.Description);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                #endregion
                pgb.Update(30);

                #region AddLogicalDisks
                try
                {
                    oDat.LogicalDisks = "" + Environment.NewLine; ;
                    string[] FilesServer = FilesServers.Split(',');
                    for (int i = 0; i < FilesServer.Length; i++)
                    {
                        List<GroupPrincipal> gp = UserGroupOUHelper.GetGroups(oDat.UserName);
                        foreach (var item in gp)
                        {
                            CountLogicalDisks++;
                            string FileServer = @"\\" + FilesServer[i] + @"\";
                            if (item.Name.ToUpper() == "DOCPERSONAL")
                            {
                                DisksHelper.MapLogicalDisk(item.Description, FileServer + oDat.UserName + HiddenMapLogicalDisk);
                                oDat.LogicalDisks += "Disk " + item.Description + ": = " + FileServer + @"\" + oDat.UserName + Environment.NewLine;
                            }
                            else
                            {
                                if (item.Name.ToUpper() == "DOCADMINPERSONAL")
                                {
                                    item.Name = "Personales";
                                }
                                if (item.Name.ToUpper().Substring(0, 3) == "DOC")
                                {
                                    item.Name = item.Name.Substring(3, item.Name.Length - 3);
                                }
                                DisksHelper.MapLogicalDisk(item.Description, FileServer + item.Name + HiddenMapLogicalDisk);
                                oDat.LogicalDisks += "Disk " + item.Description + ": = " + FileServer + @"\" + item.Name + Environment.NewLine;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                #endregion
                IsReSizeDisks = ReSizeWindow(MainWindow,
                    CountLogicalDisks, CountPrinters,
                    LogicalDisks, null);
                pgb.Update(40);

                #region Computer Location
                try
                {
                    oDat.ComputerLocation = ComputersHelper.GetComputerLocation(oDat.ComputerName);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                #endregion
                pgb.Update(50);

                #region Computer Description
                try
                {
                    oDat.ComputerDescription = ComputersHelper.GetComputerDescription(oDat.ComputerName);
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(ex);
                }
                #endregion
                pgb.Update(60);

                #region Printers
                if (!String.IsNullOrEmpty(oDat.ComputerLocation))
                {
                    CountPrinters = SetPrinters(oDat, PrintServers, PrintServersLocations, pgb);
                }
                //else
                //{
                //    Wpf256.CustomControls.TaskDialog.ShowWarning("COMUNIQUESE CON EL AREA DE SISTEMAS",
                //        "No Fue Establecida La Locacion De Su Computadora" + Environment.NewLine +
                //        Environment.NewLine + "No Pueden Asignarse Las Impresoras");
                //}
                #endregion

                IsReSizePrinters = ReSizeWindow(MainWindow,
                    0, CountPrinters,
                    null, Printers);
            }
            catch (Exception ex)
            {
                if (!IsReSizeDisks || !IsReSizePrinters)
                    ReSizeWindow(MainWindow,
                        !IsReSizeDisks ? CountLogicalDisks : 0, CountPrinters,
                        !IsReSizeDisks ? LogicalDisks : null, Printers);
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgb.Visibility = System.Windows.Visibility.Collapsed;
                btnContinue.Visibility = System.Windows.Visibility.Visible;
            }
        }

        #region ReSizeWindow
        private static bool ReSizeWindow(Wpf256.bcLogonWindow MainWindow,
            int CountLogicalDisks, int CountPrinters,
            Wpf256.CustomControls.ccLblTextBox LogicalDisks,
            Wpf256.CustomControls.ccLblTextBox Printers)
        {
            int RowHeight = 15;
            if (LogicalDisks != null)
            {
                LogicalDisks.txtHeight = LogicalDisks.txtHeight + (CountLogicalDisks * RowHeight);
                LogicalDisks.OnApplyTemplate();
                LogicalDisks.Height = LogicalDisks.txtHeight + 20;
            }
            if (Printers != null)
            {
                if (Printers.txtMaxHeight / 20 < CountPrinters)
                    CountPrinters = Printers.txtMaxHeight / 20;
                Printers.txtHeight = Printers.txtHeight + (CountPrinters * RowHeight);
                Printers.OnApplyTemplate();
                Printers.Height = Printers.txtHeight + 20;
            }
            MainWindow.Height = MainWindow.Height + (CountLogicalDisks * RowHeight) + (CountPrinters * RowHeight);
            return true;
        }
        #endregion

        #region SetPrinters
        private static int SetPrinters(enResources oDat, string PrintServers, string PrintServersLocations, Wpf256.CustomControls.ccProgressBar pgb)
        {
            int RetVal = 0;
            List<enPrinter> oColPrinters = new List<enPrinter>();
            oDat.Printers = "" + Environment.NewLine;
            List<PrintQueue> PrinterQueues = new List<PrintQueue>();
            try
            {
                #region Impresoras de Red
                // se instalan las impresoras de red cuya locacion esta contenida en 
                // la locacion de la computadora o que se declararon como publicas
                // no se instalaran las observadas como inactivas
                string[] PrintServer = PrintServers.Split(',');
                string[] PrintServerLocation = PrintServersLocations.Split(',');
                for (int i = 0; i < PrintServer.Length; i++)
                {
                    if (PrintServersLocations.Length != 0 & !oDat.ComputerLocation.Contains(PrintServerLocation[i]))
                    {
                        // la localizacion del printserver no esta contenida en la localizacion de la computaodra
                    }
                    else
                    {
                        List<PrintQueue> PrintQueues = PrintersHelper.GetNetworkPrinters(PrintServer[i]);
                        foreach (var printer in PrintQueues)
                        {
                            int Location = 0;
                            if (!printer.Comment.Contains("INACTIVA"))
                            {
                                if (!String.IsNullOrEmpty(printer.Location) & oDat.ComputerLocation.Contains(printer.Location))
                                {
                                    Location = 1;
                                }
                                else
                                {
                                    if (printer.Comment.Contains("PUBLICA"))
                                    {
                                        Location = 2;
                                    }
                                }
                                if (Location > 0)
                                {
                                    oColPrinters.Add(new enPrinter()
                                    {
                                        Name = printer.Name,
                                        Printer = printer.FullName,
                                        Location = printer.Location,
                                        InLocation = Location == 1 ? true : false,
                                        IsNetworkPrinter = true,
                                        IsDefaultPrinter = printer.Comment.Contains("PREDETERMINADA") ? true : false
                                    });
                                    //Demora mucho en validar si esta instalada
                                    //if (!PrintersHelper.IsPrinterInstalled(printer.FullName))
                                    PrintersHelper.AddPrinter(printer.FullName);
                                }
                            }
                        }
                    }
                }
                #endregion
                pgb.Update(70);

                #region Impresoras Instaladas
                // si las impresoras instaladas se encuentra en la lista de las impresoras
                // de red previamente agregadas IsNetworkPrinterAllowed sera true, luego 
                // en el resto de las impresoras si en su nombre contiene el nombre de
                // alguno de los servidores de impresion IsNetworkPrinterInstalled=true
                // si DeleteDisabledPrinters=YES se eliminaran las impresoras de red
                // que no estan en la lista de impresoras de red permitidas
                // las impresoras locales no se eliminaran
                bool IsLocalPrinterDefault = false;
                List<string> PrintersInstalled = PrintersHelper.GetLocalPrintersList();
                foreach (var uPrinters in PrintersInstalled)
                {
                    bool IsNetworkPrinterAllowed = false;
                    foreach (enPrinter item in oColPrinters)
                    {
                        if (item.Printer.Contains(uPrinters))
                        {
                            IsNetworkPrinterAllowed = true;
                            break;
                        }
                    }
                    if (!IsNetworkPrinterAllowed)
                    {
                        bool IsNetworkPrinterInstalled = false;
                        for (int i = 0; i < PrintServer.Length; i++)
                        {
                            string server = PrintServer[i].ToLower();
                            string printer = uPrinters.ToLower();
                            if (printer.Contains(server))
                            {
                                IsNetworkPrinterInstalled = true;
                                break;
                            }
                        }
                        if (IsNetworkPrinterInstalled)
                        {
                            if (System.Configuration.ConfigurationManager.AppSettings["DeleteDisabledPrinters"] == "YES")
                            {
                                try
                                {
                                    PrintersHelper.DeletePrinter(uPrinters);
                                }
                                catch { }
                            }
                            else
                            {
                                oColPrinters.Add(new enPrinter()
                                {
                                    Name = uPrinters,
                                    Printer = uPrinters
                                });
                            }
                        }
                        else
                        {
                            if (oDat.ComputerDefPrn.Contains(uPrinters))
                            {
                                IsLocalPrinterDefault = true;
                                oColPrinters.Add(new enPrinter()
                                {
                                    Name = uPrinters,
                                    Printer = uPrinters,
                                    IsDefaultPrinter = IsLocalPrinterDefault
                                });
                            }
                            else
                            {
                                oColPrinters.Add(new enPrinter() { Printer = uPrinters });
                            }
                        }
                    }
                }
                #endregion
                pgb.Update(80);

                #region Listar Impresoras
                oDat.DefaultPrinter = "";
                bool SetDefaultPrinter = false;
                var SortedList = oColPrinters.OrderByDescending(x => x.InLocation).
                    ThenByDescending(x => x.IsDefaultPrinter).ThenBy(x => x.Location).ThenBy(x => x.Printer).ToList();
                foreach (enPrinter item in SortedList)
                {
                    RetVal++;
                    string printer = item.Printer;
                    if (!SetDefaultPrinter &
                        ((item.IsDefaultPrinter & item.IsNetworkPrinter & !IsLocalPrinterDefault) ||
                        (item.IsDefaultPrinter & !item.IsNetworkPrinter & IsLocalPrinterDefault)))
                    {
                        PrintersHelper.SetDefaultPrinter(item.Printer);
                        SetDefaultPrinter = true;
                        printer += " (*)";
                        oDat.DefaultPrinter = item.Name;
                    }
                    oDat.Printers += printer + Environment.NewLine;
                }
                #endregion
                pgb.Update(90);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
