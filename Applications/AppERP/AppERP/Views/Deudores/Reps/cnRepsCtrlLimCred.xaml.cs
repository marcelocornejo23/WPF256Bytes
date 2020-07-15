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
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppERP
{
    public partial class cnRepsCtrlLimCred : Wpf256.cnReps
    {
        public cnRepsCtrlLimCred()
        {
            EdlERP.Deudores.rpLimCreDocs def = new EdlERP.Deudores.rpLimCreDocs();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rpLimCreDocs();
            EdlERP.Deudores.rpLimCreDocs obj = (EdlERP.Deudores.rpLimCreDocs)_oEntContext;
            obj.DateIni = DateTime.Now;
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTROL LIMITE DE CREDITO", VerticalOrientation = false });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rpLimCreDocs obj = (EdlERP.Deudores.rpLimCreDocs)_oEntContext;
                if(obj.DateIni < DateTime.ParseExact("20200101", "yyyyMMdd", null))
                {
                    obj.DateIni = DateTime.ParseExact("20200101", "yyyyMMdd", null);
                }
                BrlERP.Deudores.brRepCtrlLimCred oBiz = new BrlERP.Deudores.brRepCtrlLimCred();


                try
                {
                    List<EdlERP.Deudores.enLimCreDocs> Invoices = GetDocClipper(Bdl256.fnHelper.DateToMM_DD_YYYY(obj.DateIni),
                        Bdl256.fnHelper.DateToMM_DD_YYYY(obj.DateEnd), Wpf256.bcApplication._UserLog);
                    int Flag = oBiz.UpdData(Invoices, Wpf256.bcApplication._UserLog);
                }
                catch { }


                List<EdlERP.Deudores.enCtrlLimCred> oCol = oBiz.RepData(obj.DateIni, obj.DateEnd, obj.CustomerID, Wpf256.bcApplication._UserLog);
                var SortedList=oCol.OrderBy(x => x.CustomerName).ThenBy(x=>x.CustomerID).ThenBy(x=>x.DocDate).ThenBy(x => x.DocNum);
                Reports.Deudores.dsRepDeudores.dtCtrlLimCredDataTable dt = new Reports.Deudores.dsRepDeudores.dtCtrlLimCredDataTable();
                foreach (EdlERP.Deudores.enCtrlLimCred item in SortedList)
                {
                    dt.AdddtCtrlLimCredRow(item.DocDate, Edl256.Helper.StrZero(item.CustomerID,5), item.CustomerName, item.DocFull,
                        item.AmountInv, item.AmountVal, item.AmountPen,
                        item.AmountInv + item.AmountVal + item.AmountPen,
                        item.AmountCre, item.AmountPev, 
                        item.PerTol, item.AmountExc, item.AmountCreVen, item.AmountExcVen);
                }
                FormRep.BuildReport(new Reports.Deudores.rpCtrlLimCred(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region GetDocClipper
        public List<EdlERP.Deudores.enLimCreDocs> GetDocClipper(string DateIni, string DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.enLimCreDocs> Invoices = new List<EdlERP.Deudores.enLimCreDocs>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string CRE = Path + "CREBOS";
                string sBase = CRE;
                string sSelect = "";
                sSelect = "SELECT a.cod,a.fec,a.nro,a.pen,a.cre,a.imp,a.cla,a.ope,a.crv,a.pev,a.por " +
                    "FROM " + CRE + " a " +
                    "WHERE fec>=#" + DateIni + "# and fec<=#" + DateEnd + "#";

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
                        foreach (DataRow dr in dt.Rows)
                        {
                            EdlERP.Deudores.enLimCreDocs Invoice = new EdlERP.Deudores.enLimCreDocs();
                            Invoice.DocLet = "C";
                            Invoice.Doc = "FC";
                            Invoice.DocPto = 3;
                            Invoice.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Invoice.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEC"]);
                            Invoice.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.AmountInv = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            Invoice.AmountCre = Bdl256.fnHelper.ConvertToDecimal(dr["CRE"]);
                            Invoice.AmountVal = Bdl256.fnHelper.ConvertToDecimal(dr["CRV"]);
                            Invoice.AmountPen = Bdl256.fnHelper.ConvertToDecimal(dr["PEN"]);
                            Invoice.AmountPev = Bdl256.fnHelper.ConvertToDecimal(dr["PEV"]);
                            Invoice.PerTol = Bdl256.fnHelper.ConvertToDecimal(dr["POR"]);
                            Invoices.Add(Invoice);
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
            return Invoices;
        }
        #endregion
    }
}