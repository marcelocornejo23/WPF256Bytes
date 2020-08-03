using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactElect
{
    public class Facturas
    {
        #region GetFacturas
        public void GetFacturas()
        {
            try
            {
                EDL.enFacturas Facturas = new EDL.enFacturas();
                string Path = "C:\\DROG20180608\\";
                string CTC = Path + "CTCBOS";
                string CLI = Path + "CLIBOS";
                string LOC = Path + "LOCBOS";

                string sBase = "C:\\DROG20180608\\CTCBOS.DBF";
                string sSelect = "SELECT * FROM " + sBase + " WHERE PRN=0";

                sSelect = "SELECT a.com,a.suc,a.nro,a.fec,a.fve,a.cod,a.imp,a.pib,a.fop,a.hor,a.ope, " +
                    "b.nom,b.dom,b.loc,b.cpo,b.prv,b.cui,b.iva " +
                    "FROM " + CTC + " a " +
                    "LEFT OUTER JOIN " + CLI + " b On a.cod=b.cod " +
                    "WHERE a.PRN=0 ";


                //sSelect = "SELECT a.com,a.suc,a.nro,a.fec,a.fve,a.cod,a.vto,a.pib,a.imp,a.fop,a.hor,a.ope," +
                //    "b.nom,b.dom,b.loc,b.cpo,b.prv,b.cui,b.iva " +
                //    "FROM C:\\DROG20180608\\CTCBOS.DBF a " +
                //    "LEFT OUTER JOIN C:\\DROG20180608\\CLIBOS.DBF b On a.cod=b.cod " +
                //    "WHERE a.PRN=0 ";
                string sConn;

                sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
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
                        foreach (DataRow dr in dt.Rows)
                        {
                            EDL.enInvoice Invoice = new EDL.enInvoice();
                            Invoice.InvTypeID = 99;
                            Invoice.FacTypeID = 99;
                            Invoice.DocTypeID = 1;
                            Invoice.Concepto = 1;
                            Invoice.DocLet = "C";
                            Invoice.Doc = dr["COM"].ToString().Trim();
                            Invoice.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Invoice.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Invoice.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEC"]);
                            Invoice.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["FVE"]);
                            Invoice.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.AmountPIbr = Bdl256.fnHelper.ConvertToDecimal(dr["PIB"]);
                            Invoice.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            DateTime dtfecha = Bdl256.fnHelper.ConvertToDateTime(dr["FOP"]);
                            int ope = Bdl256.fnHelper.ConvertToInt32(dr["OPE"]);
                            string hour = dr["HOR"].ToString().Trim();
                            string fechaansi = Bdl256.fnHelper.DateToYYYYMMDD(dtfecha);
                            string fecha = fechaansi.Substring(6, 2) + "-" + fechaansi.Substring(4, 2) + "-" + fechaansi.Substring(0, 4) + " " + hour + ":00.000";
                            Invoice.CreDate = DateTime.Parse(fecha);
                            Invoice.CreUser = GetUserName(ope);
                            Facturas.Invoices.Add(Invoice);

                            EDL.enCustomer Customer = new EDL.enCustomer();
                            Customer.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Customer.Name = dr["NOM"].ToString().Trim();
                            Customer.AddressStreet = dr["DOM"].ToString().Trim();
                            Customer.CityName = dr["LOC"].ToString().Trim();
                            Customer.Cuit = dr["CUI"].ToString().Trim().Replace("-", "");
                            int iva = Bdl256.fnHelper.ConvertToInt32(dr["IVA"]);
                            Customer.IvaID = GetIvaID(iva);

                            Facturas.Customers.Add(Customer);

                            EDL.enCitie Citie = new EDL.enCitie();
                            Citie.Name = dr["LOC"].ToString().Trim();
                            Citie.PostalCode = dr["CPO"].ToString().Trim();
                            Citie.ProvinceID = dr["PRV"].ToString().Trim();
                            Facturas.Cities.Add(Citie);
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
    }
}
