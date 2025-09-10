using FacEClip.EDL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip
{
    public class ProcFacturas
    {
        EDL.enFacturas Facturas;
        public ProcFacturas()
        {
            Facturas = new EDL.enFacturas();
        }

        #region GetFacturas
        public void GetFacturas(int TmpPto, int ServiceID, bool Automatic, List<Edl256.Srv.ServiceProcess> SrvInProc, List<Edl256.Srv.ServiceProcess> SrvProces)
        {
            try
            {
                string OldCai = "44259143424741";
                string OldCaiVto = "19-06-2019 00:00:00.000";
                int OldPto = 2;

                Program.SrvLog.Params = "GetInvoices";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                ////////Path= "C:\\BOSCHCLIP\\DBF\\";
                string CTC = Path + "CTCBOS";
                string CLI = Path + "CLIBOS";
                string sBase = CTC;
                string sSelect = "";
                sSelect = "SELECT a.com,a.suc,a.nro,a.fec,a.fve,a.cod,a.imp,a.pib,a.fop,a.hor,a.ope,a.pcn," +
                    "a.mot,a.pfi,a.pag,a.pan,a.cos,a.ven,a.des,a.gra,a.vth," +
                    "b.nom,b.dom,b.loc,b.cpo,b.prv,b.cui,b.iva " +
                    "FROM " + CTC + " a " +
                    "LEFT OUTER JOIN " + CLI + " b On a.cod=b.cod " +
                    "WHERE a.PRN=0 and a.Com<>'RE'";

                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    int counter = 0;
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            counter++;
                            EDL.enInvoice Invoice = new EDL.enInvoice();
                            Invoice.DocLet = "C";
                            Invoice.Doc = dr["COM"].ToString().Trim();
                            Invoice.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Invoice.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            if (Invoice.DocPto != TmpPto)
                            {
                                Invoice.DocPto = OldPto;
                                Invoice.Cai = OldCai;
                                Invoice.CaiExp = DateTime.Parse(OldCaiVto);
                            }
                            else
                            {
                                Invoice.Cai = "";
                                Invoice.CaiExp = DateTime.Parse("01-01-1900 00:00:00.000");
                            }
                            Invoice.Computer = dr["PCN"].ToString().Trim();
                            Invoice.Note = dr["DES"].ToString().Trim();
                            Invoice.NoteHeader = "";
                            Invoice.NoteFooter = "";
                            Invoice.InvTypeID = 99;
                            Invoice.FacTypeID = 1;
                            Invoice.DaysTol = Bdl256.fnHelper.ConvertToInt32(dr["VTH"]);
                            string motm = dr["MOT"].ToString().Trim();
                            switch (motm)
                            {
                                case "A":
                                    Invoice.DocTypeID = 1;
                                    break;
                                case "H":
                                    Invoice.DocTypeID = 2;
                                    break;
                                case "F":
                                    Invoice.DocTypeID = 4;
                                    break;
                                case "R":
                                    Invoice.DocTypeID = 99;
                                    Invoice.FacTypeID = 2;
                                    break;
                                case "L":
                                    Invoice.DocTypeID = 99;
                                    Invoice.FacTypeID = 3;
                                    break;
                                default:
                                    Invoice.DocTypeID = 99;
                                    break;
                            }
                            Invoice.Concepto = 1;
                            Invoice.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEC"]);
                            Invoice.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["FVE"]);
                            Invoice.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["VEN"]);
                            Invoice.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["PIB"]);
                            Invoice.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            Invoice.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["PAG"]);
                            Invoice.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["PAN"]);
                            Invoice.AmountCost = Bdl256.fnHelper.ConvertToDecimal(dr["COS"]);
                            Invoice.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["PFI"]);

                            if (Invoice.Doc == "NC")
                            {
                                Invoice.AsocDocNum = Bdl256.fnHelper.ConvertToInt32(dr["GRA"]);
                                if (Invoice.AsocDocNum > 0)
                                {
                                    Invoice.AsocDoc = "FC";
                                    Invoice.AsocDocPto = 3;
                                    Invoice.AsocCbteTipo = 211;
                                    Invoice.AsocCbteFch = Bdl256.fnHelper.ConvertToDateTime(dr["FOP"]);
                                    Invoice.DueDate = Invoice.DocDate;
                                }
                            }

                            string cuit = dr["CUI"].ToString().Trim().Replace("-", "");
                            Invoice.Cuit = Bdl256.fnHelper.ConvertToInt64(cuit);

                            int iva = Bdl256.fnHelper.ConvertToInt32(dr["IVA"]);
                            Invoice.IvaID = GetIvaID(iva);

                            DateTime dtfecha = Bdl256.fnHelper.ConvertToDateTime(dr["FOP"]);
                            int ope = Bdl256.fnHelper.ConvertToInt32(dr["OPE"]);
                            string hour = dr["HOR"].ToString().Trim();
                            hour = hour.Length == 0 ? "00:00" : hour;
                            string fechaansi = Bdl256.fnHelper.DateToYYYYMMDD(dtfecha);
                            string fecha = fechaansi.Substring(6, 2) + "-" + fechaansi.Substring(4, 2) + "-" + fechaansi.Substring(0, 4) + " " + hour + ":00.000";
                            Invoice.CreDate = DateTime.Now;
                            Invoice.CreUser = GetUserName(ope);

                            string ItemID = Invoice.Doc + Invoice.DocLet + Bdl256.fnHelper.StrZero(Invoice.DocPto, 5) + Bdl256.fnHelper.StrZero(Invoice.DocNum, 8);
                            bool InProcess = false;
                            // solo aplica este control si el servicio se ejecuta en modo automatico
                            if (Automatic)
                            {
                                foreach (Edl256.Srv.ServiceProcess item in SrvInProc)
                                {
                                    if (ItemID == item.ItemID)
                                    {
                                        InProcess = true;
                                        break;
                                    }
                                }
                            }
                            if (!InProcess)
                            {
                                Edl256.Srv.ServiceProcess oEntity = new Edl256.Srv.ServiceProcess();
                                oEntity.ServiceID = ServiceID;
                                oEntity.ItemID = ItemID;
                                SrvProces.Add(oEntity);

                                Facturas.Invoices.Add(Invoice);

                                EDL.enCustomer Customer = new EDL.enCustomer();
                                Customer.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                                Customer.Name = dr["NOM"].ToString().Trim();
                                Customer.AddressStreet = dr["DOM"].ToString().Trim();
                                Customer.CityName = dr["LOC"].ToString().Trim();
                                Customer.Cuit = dr["CUI"].ToString().Trim().Replace("-", "");
                                int cativa = Bdl256.fnHelper.ConvertToInt32(dr["IVA"]);
                                Customer.IvaID = GetIvaID(cativa);

                                Facturas.Customers.Add(Customer);

                                EDL.enCitie Citie = new EDL.enCitie();
                                Citie.Name = dr["LOC"].ToString().Trim();
                                Citie.PostalCode = dr["CPO"].ToString().Trim();
                                Citie.ProvinceID = dr["PRV"].ToString().Trim();
                                Facturas.Cities.Add(Citie);
                            }
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            var SortedList = Facturas.Invoices.OrderBy(x => x.DocDate).ToList();
        }
        #endregion

        #region UpdFacturas
        public void UpdFacturas(List<Report.enDocPrinted> oDocClip)
        {
            int RetVal = 0;
            int TmpPto = Bdl256.fnHelper.ConvertToInt32(System.Configuration.ConfigurationManager.AppSettings["TmpPto"]);
            try
            {
                // Consultara si la lista de comprobantes que se pretenden 
                // autorizar ya se encuentran autorizados y registrados en la BD
                // de ser asi, le asigna la numeracion y cai autorizados
                // de este modo se evitara que se solicite mas de una vez la 
                // autorizacion de un comprobante
                List<EDL.enInvAuth> oColInvClip = new List<EDL.enInvAuth>();
                foreach (EDL.enInvoice item in Facturas.Invoices)
                {
                    if (item.DocPto == TmpPto)
                    {
                        oColInvClip.Add(new EDL.enInvAuth
                        {
                            TmpNum = item.DocNum
                        });
                    }
                }
                BDL.brSInvDes oBid = new BDL.brSInvDes();
                List<EDL.enInvAuth> oColInvAuth = oBid.GetData(oColInvClip, Program._UserLog);
                foreach (EDL.enInvAuth item in oColInvAuth)
                {
                    foreach (EDL.enInvoice iten in Facturas.Invoices)
                    {
                        if (iten.DocPto == TmpPto & item.TmpNum == iten.DocNum)
                        {
                            iten.Cai = item.Cai;
                            iten.CaiExp = item.CaiExp;
                            iten.PtoVta = item.DocPto;
                            iten.CbteNro = item.DocNum;
                            iten.Repeat = item.DBSave ? true : false;
                            break;
                        }
                    }
                }

                AfipCAE oBrl = new AfipCAE();
                oBrl.Process(Facturas.Invoices);

                GetDetails();
                GetProdFav();
                GetProducts();
                GetCheques();

                Program.SrvLog.Params = "";
                foreach (EDL.enInvoice item in Facturas.Invoices)
                {
                    if (item.CbteNro > 0)
                    {
                        item.TmpPto = item.DocPto;
                        item.TmpNum = item.DocNum;
                        item.DocPto = item.PtoVta;
                        item.DocNum = item.CbteNro;
                    }
                }
                BDL.brSInvDes oBiz = new BDL.brSInvDes();
                RetVal = oBiz.AddData(Facturas, "WS");

                UpdClipper(oDocClip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdClipper
        private void UpdClipper(List<Report.enDocPrinted> oDocClip)
        {
            foreach (EDL.enInvoice item in Facturas.Invoices)
            {
                oDocClip.Add(new Report.enDocPrinted()
                {
                    CodCli = item.CustomerID,
                    DocTip = item.Doc,
                    DocPto = item.DocPto,
                    DocNum = item.DocNum,
                    TmpPto = item.TmpPto,
                    TmpNum = item.TmpNum
                });
            }
        }
        #endregion

        #region GetUserName
        private string GetUserName(int Ope)
        {
            string RetVal = Ope.ToString();
            switch (Ope)
            {
                case 63:
                    RetVal = "SOLANGE.AQUINO";
                    break;
                case 84:
                    RetVal = "ALEJANDRO.BALLARINI";
                    break;
                case 06:
                    RetVal = "LAURA.BETTINSOLI";
                    break;
                case 89:
                    RetVal = "LEONEL.BLANCO";
                    break;
                case 08:
                    RetVal = "ANIBAL.BOSCH";
                    break;
                case 83:
                    RetVal = "GUSTAVO.BOSCH";
                    break;
                case 07:
                    RetVal = "MAXIMILIANO.BOSCH";
                    break;
                case 32:
                    RetVal = "ROBERTO.CALERI";
                    break;
                case 09:
                    RetVal = "GRACIELA.COSTA";
                    break;
                case 55:
                    RetVal = "ADRIAN.FABIANO";
                    break;
                case 92:
                    RetVal = "LEANDRO.FISICARO";
                    break;
                case 37:
                    RetVal = "GRACIELA.GALLINA";
                    break;
                case 88:
                    RetVal = "CAROLINA.GARETTO";
                    break;
                case 50:
                    RetVal = "MATIAS.GHIONE";
                    break;
                case 56:
                    RetVal = "ROMINA.GONZALEZ";
                    break;
                case 15:
                    RetVal = "E.HAUSCARRIAGE";
                    break;
                case 82:
                    RetVal = "AGUSTINA.KRESIC";
                    break;
                case 76:
                    RetVal = "LUCIANO.LAUCERI";
                    break;
                case 01:
                    RetVal = "MARCELO.CORNEJO";
                    break;
                case 73:
                    RetVal = "LUCRECIA.MECONI";
                    break;
                case 98:
                    RetVal = "MELISA.MENICHELLI";
                    break;
                case 61:
                    RetVal = "AGUSTINA.MUÑOZ";
                    break;
                case 77:
                    RetVal = "JUAN.MANUEL.NAVARRO";
                    break;
                case 42:
                    RetVal = "FABIO.NOBILE";
                    break;
                case 62:
                    RetVal = "YANINA.ODDI";
                    break;
                case 43:
                    RetVal = "DANIEL.PERELLI";
                    break;
                case 72:
                    RetVal = "ANABELLA.PESCI";
                    break;
                case 86:
                    RetVal = "MARIA.PINTOS";
                    break;
                case 78:
                    RetVal = "DAMIAN.PRAINO";
                    break;
                case 41:
                    RetVal = "RICARDO.RAMIREZ";
                    break;
                case 95:
                    RetVal = "GEORGINA.RAMONDA";
                    break;
                case 96:
                    RetVal = "JULIAN.RODRIGUEZ";
                    break;
                case 97:
                    RetVal = "LUCIA.RODRIGUEZ";
                    break;
                case 87:
                    RetVal = "SEBASTIAN.RODRIGUEZ";
                    break;
                case 93:
                    RetVal = "EVELYN.ROMERO";
                    break;
                case 81:
                    RetVal = "BRENDA.SCARPA";
                    break;
                case 53:
                    RetVal = "CAROLINA.SOSA";
                    break;
                case 16:
                    RetVal = "GERARDO.STEINBERG";
                    break;
                case 54:
                    RetVal = "EDUARDO.TOPINO";
                    break;
                case 75:
                    RetVal = "LOANA.TORRES";
                    break;
                case 85:
                    RetVal = "FRANCO.TUGORES";
                    break;
                case 47:
                    RetVal = "LUCIANA.VESPA";
                    break;
                case 60:
                    RetVal = "MELISA.DANGUISE";
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetIvaID
        private int GetIvaID(int iva)
        {
            int RetVal = 0;
            switch (iva)
            {
                case 0:
                    RetVal = 1;
                    break;
                case 1:
                    RetVal = 2;
                    break;
                case 2:
                    RetVal = 5;
                    break;
                case 3:
                    RetVal = 4;
                    break;
                case 4:
                    RetVal = 6;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetDetails
        private void GetDetails()
        {
            try
            {
                Program.SrvLog.Params = "GetDetails";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                string CTC = Path + "CTCBOS";
                string NOT = Path + "NOTBOS";
                string sBase = CTC;
                string sSelect = "SELECT b.cod,b.suc,b.nro,b.des,b.imp " +
                    "FROM " + CTC + " a " +
                    "LEFT OUTER JOIN " + NOT + " b On a.cod=b.cod and a.nro=b.nro " +
                    "WHERE a.PRN=0 and a.Com<>'RE' and a.Com<>'FC' and b.cod<>null " +
                    "Order By b.cod,b.suc,b.nro,b.imp desc";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();

                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        int filas = dt.Rows.Count;
                        int Nro = 0;
                        int Item = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            EDL.enInvDesDetail Detail = new EDL.enInvDesDetail();
                            Detail.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Detail.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Detail.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Detail.Description = dr["DES"].ToString().Trim().ToUpper();
                            Detail.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            if (Nro != Detail.DocNum)
                            {
                                Nro = Detail.DocNum;
                                Item = 0;
                            }
                            Item++;
                            Detail.Item = Item;
                            Facturas.Details.Add(Detail);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProdFav
        private void GetProdFav()
        {
            try
            {
                Program.SrvLog.Params = "GetProdFav";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                string CTC = Path + "CTCBOS";
                string FAV = Path + "FAVBOS";
                string sBase = CTC;


                string sSelect = "SELECT b.cod,b.com,b.suc,b.nro,b.art,b.pre,b.de1,b.de2,b.can,b.cpr,b.obs,b.unl, " +
                    "b.lot,b.vto,b.rem,b.frv,b.hrv,b.orv,a.pfi,a.mot " +
                    "FROM " + CTC + " a " +
                    "LEFT OUTER JOIN " + FAV + " b On a.cod=b.cod and a.suc=b.suc and a.nro=b.nro " +
                    "WHERE a.PRN=0 and a.Com<>'RE' and b.cod<>null Order by b.cod,b.suc,b.nro,b.rem";

                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    int counter = 0;
                    try
                    {
                        dbConn.Open();

                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        int filas = dt.Rows.Count;
                        int Nro = 0;
                        int Rem = 0;
                        string remUser = "";
                        DateTime remDate = DateTime.Now;
                        int remLogAgentID = 0;
                        int Item = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            int Art = Bdl256.fnHelper.ConvertToInt32(dr["ART"]);
                            if (Art == 99001 || Art == 95818 || Art == 95573 || Art == 98123 || Art == 99071 || Art == 99072 ||
                                Art == 98967 || Art == 99073 || Art == 98968 || Art == 98969 || Art == 98970 || Art == 99076 ||
                                Art == 98971 || Art == 99078 || Art == 98972 || Art == 99079 || Art == 98973 || Art == 99192 ||
                                Art == 98974 || Art == 98975 || Art == 98976 || Art == 99083 || Art == 97784 || Art == 97875 ||
                                Art == 97874 || Art == 97579 || Art == 97781 || Art == 98830 || Art == 95807 || Art == 95800 ||
                                Art == 98564 || Art == 98632 || Art == 97731 || Art == 95804 || Art == 95801 || Art == 98693)
                            {

                            }
                            else
                            {
                                counter++;
                                EDL.enInvDesProduct Product = new EDL.enInvDesProduct();
                                Product.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                                int RemLogAgentID = Product.CustomerID;
                                Product.Doc = dr["COM"].ToString().Trim();
                                Product.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                                Product.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                                Product.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                                Product.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["REM"]);
                                DateTime dtfecha = Bdl256.fnHelper.ConvertToDateTime(dr["FRV"]);
                                int ope = Bdl256.fnHelper.ConvertToInt32(dr["ORV"]);
                                string hour = dr["HRV"].ToString().Trim();
                                hour = hour.Length == 0 ? "00:00" : hour;
                                string fechaansi = Bdl256.fnHelper.DateToYYYYMMDD(dtfecha);
                                string fecha = fechaansi.Substring(6, 2) + "-" + fechaansi.Substring(4, 2) + "-" + fechaansi.Substring(0, 4) + " " + hour + ":00.000";
                                DateTime RemDate = DateTime.Parse(fecha);
                                string RemUser = GetUserName(ope);
                                Product.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ART"]);
                                Product.Units = Bdl256.fnHelper.ConvertToInt32(dr["UNL"]);
                                Product.Obs = dr["OBS"].ToString().Trim();
                                Product.Batch = dr["LOT"].ToString().Trim();
                                Product.ExpDate = dr["VTO"].ToString().Trim();
                                Product.ExpDate = Product.ExpDate.Replace("/", "");
                                Product.ExpDate = Product.ExpDate.Length >= 6 ? Product.ExpDate.Substring(2, 4) + Product.ExpDate.Substring(0, 2) : Product.ExpDate;
                                Product.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PRE"]);
                                Product.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["DE1"]);
                                Product.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["DE2"]);
                                Product.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["CPR"]);
                                Product.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["CAN"]);
                                string motm = dr["MOT"].ToString().Trim();
                                Product.DecPrice = motm == "L" ? 3 : 2;
                                decimal discfinc = Bdl256.fnHelper.ConvertToDecimal(dr["PFI"]);
                                Product.DiscFinc = discfinc > 0 ? true : false;
                                Product.ProdDesc = "";
                                Product.LaboratoryName = "";
                                Product.DrugName = "";
                                if (Nro != Product.DocNum)
                                {
                                    Nro = Product.DocNum;
                                    Rem = 0;
                                    Item = 0;
                                }
                                if (Rem != Product.RemNum)
                                {
                                    Rem = Product.RemNum;
                                    foreach (EDL.enInvDesProduct item in Facturas.ProdFav)
                                    {
                                        if (item.RemNum == Rem)
                                        {
                                            RemDate = item.RemDate;
                                            RemUser = item.RemUser;
                                            RemLogAgentID = item.LogAgentID;
                                            break;
                                        }
                                    }
                                    remDate = RemDate;
                                    remUser = RemUser;
                                    remLogAgentID = RemLogAgentID;
                                    Item = 0;
                                }
                                Product.RemDate = remDate;
                                Product.RemUser = remUser;
                                Product.LogAgentID = remLogAgentID;
                                Item++;
                                Product.Item = Item;
                                Facturas.ProdFav.Add(Product);
                            }
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProducts
        private void GetProducts()
        {
            try
            {
                Program.SrvLog.Params = "GetProducts";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                string STO = Path + "STOBOS";
                string LAB = Path + "LABBOS";
                string sBase = STO;


                string sSelect = "SELECT a.cod,a.nom,a.lab,a.mon,a.uni,b.nom as labnom,a.hel,a.psc,a.est,a.des " +
                    "FROM " + STO + " a " +
                    "LEFT OUTER JOIN " + LAB + " b ON a.lab=b.cod";

                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    int counter = 0;
                    try
                    {
                        dbConn.Open();

                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        int filas = dt.Rows.Count;
                        foreach (DataRow dr in dt.Rows)
                        {
                            counter++;
                            EDL.enProduct Product = new EDL.enProduct();
                            Product.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Product.ProdDesc = dr["NOM"].ToString().Trim();
                            Product.UnitDesc = dr["DES"].ToString().Trim();
                            Product.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LAB"]);
                            Product.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["MON"]);
                            Product.LaboratoryName = dr["LABNOM"].ToString().Trim();
                            Product.Units = Bdl256.fnHelper.ConvertToInt32(dr["UNI"]);
                            int psc = Bdl256.fnHelper.ConvertToInt32(dr["PSC"]);
                            int est = Bdl256.fnHelper.ConvertToInt32(dr["EST"]);
                            int hel = Bdl256.fnHelper.ConvertToInt32(dr["HEL"]);
                            string note = est > 0 ? "E" : "";
                            note = note + (psc > 0 ? "P" : "");
                            note = note + (hel > 0 ? "F" : "");
                            Product.Note = note;
                            Facturas.Products.Add(Product);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetCheques
        private void GetCheques()
        {
            try
            {
                Program.SrvLog.Params = "GetCheques";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                string CTC = Path + "CTCBOS";
                string CHR = Path + "CHRBOS";
                string sBase = CTC;
                string sSelect = "SELECT b.cod,b.nro,b.ban,b.che,b.fem,b.imp,a.gas " +
                    "FROM " + CTC + " a " +
                    "LEFT OUTER JOIN " + CHR + " b On a.cod=b.cod and a.nro=b.nro " +
                    "WHERE a.PRN=0 and a.Com='ND' and b.cod<>null ";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();

                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        int filas = dt.Rows.Count;
                        int Nro = 0;
                        int Item = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            EDL.enCheque Cheque = new EDL.enCheque();
                            Cheque.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Cheque.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Cheque.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BAN"].ToString().Trim().Substring(0, 3));
                            Cheque.PostalCode = dr["BAN"].ToString().Trim().Substring(3, 4);
                            Cheque.CheckNum = dr["CHE"].ToString().Trim();
                            Cheque.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEM"]);
                            Cheque.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            if (Nro != Cheque.DocNum)
                            {
                                Nro = Cheque.DocNum;
                                Item = 0;
                            }
                            Item++;
                            Cheque.Item = Item;
                            if (Item == 1)
                            {
                                Cheque.AmountExp = Bdl256.fnHelper.ConvertToDecimal(dr["GAS"]);
                            }
                            Facturas.Cheques.Add(Cheque);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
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
