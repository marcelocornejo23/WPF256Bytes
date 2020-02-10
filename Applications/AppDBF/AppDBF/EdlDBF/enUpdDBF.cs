using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDBF
{
    public class enUpdCliBos
    {
        public int COD;
        public decimal CRV;
    }

    #region enDocNCClipper
    public class enDocNCClipper 
    {
        public int DocID;
        public int CustomerID;
        public string DocLet;
        public string Doc;
        public int DocPto;
        public int DocNum;
        public DateTime DocDate;
        public decimal Amount;
        public decimal AmountPIBr;
        public int TmpNum;
        public string StdDoc;
    }
    #endregion

    #region enDocClipper
    public class enDocClipper
    {
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public DateTime DocDate { get; set; }
        public int CustomerID { get; set; }
        public decimal Amount { get; set; }
        public int TmpNum { get; set; }
    }
    #endregion

    #region enSQLClipper
    public class enSQLClipper
    {
        public int CodCli { get; set; }
        public string DocTip { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string DocFec { get; set; }
        public decimal ImpTop { get; set; }
        public decimal ImpPib { get; set; }
        public int TmpNum { get; set; }
        public string CanTip { get; set; }
        public int CanNum { get; set; }
        public string CanFec { get; set; }
        public string NotDes { get; set; }
    }
    #endregion

    #region enSQLREClipper
    public class enSQLREClipper
    {
        public int Recibo { get; set; }
        public int CodCli { get; set; }
        public int CodCliD { get; set; }
        public string DocTipD { get; set; }
        public int DocPtoD { get; set; }
        public int DocNumD { get; set; }
        public int CodCliC { get; set; }
        public string DocTipC { get; set; }
        public int DocPtoC { get; set; }
        public int DocNumC { get; set; }
        public decimal ImpPag { get; set; }
        public int DocID { get; set; }
        public int DocIDD { get; set; }
        public int DocIDC { get; set; }
        public int RetVal { get; set; }
    }
    #endregion

    #region enDocREClipper
    public class enDocREClipper
    {
        public int DocID;
        public int DocIDD;
        public int DocIDC;
        public decimal Amount;
        public int PayNum;
        public DateTime PayDate;
        public string DocD;
        public string DocC;
        public int CustomerID;
        public string CustomerName;
        public int CustDocDID;
        public int CustDocCID;
    }
    #endregion
}
