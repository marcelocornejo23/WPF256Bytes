using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App256.CAE
{
    #region enEmisor
    public class enEmisor
    {
        public bool Testing { get; set; }
        public int DocPto { get; set; }
        public bool FCE { get; set; }
        public string Cuit { get; set; }
        public int IvaID { get; set; }
        public string Cbu { get; set; }
        public string CbuAlias { get; set; }
        public string CertificatePath { get; set; }
        public string CertificatePathTest { get; set; }
    }
    #endregion

    #region Invoice
    public class enInvoice
    {
        public bool FCE { get; set; }
        public int InvTypeID { get; set; }
        public int FacTypeID { get; set; }
        public int DocTypeID { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public int Trans { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime ExpDate { get; set; }
        public int CustomerID { get; set; }
        public int CustPayID { get; set; }
        public long Cuit { get; set; }
        public int IvaID { get; set; }
        public int DaysExp { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountPIBr { get; set; }
        public decimal DiscFinc { get; set; }
        public int Concepto;
        public string Note { get; set; }
        public string NoteHeader { get; set; }
        public string NoteFooter { get; set; }
        public string CreUser { get; set; }
        public DateTime CreDate { get; set; }
        public string Cae { get; set; }
        public DateTime CaeVto { get; set; }
        public int CbteTipo { get; set; }
        public int CbteNro { get; set; }
        public int PtoVta { get; set; }
        public decimal AmountPay { get; set; }
        public decimal AmountPan { get; set; }
        public decimal AmountCost { get; set; }
        public int SPersonID { get; set; }
        public int TmpPto { get; set; }
        public int TmpNum { get; set; }
        public bool Repeat { get; set; }
        public string Computer { get; set; }
        public string AsocDoc { get; set; }
        public int AsocCbteTipo { get; set; }
        public int AsocDocPto { get; set; }
        public int AsocDocNum { get; set; }
        public DateTime AsocCbteFch { get; set; }
    }
    #endregion
}
