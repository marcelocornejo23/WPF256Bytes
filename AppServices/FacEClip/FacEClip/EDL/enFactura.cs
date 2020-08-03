using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip.EDL
{
    #region InvAuth
    public class enInvAuth
    {
        public int TmpNum { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string Cai { get; set; }
        public DateTime CaiExp { get; set; }
        public bool DBSave { get; set; }
    }
    #endregion

    #region Invoice
    public class enInvoice
    {
        public int InvTypeID { get; set; }
        public int FacTypeID { get; set; }
        public int DocTypeID { get; set; }
         public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public int Trans { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime DueDate { get; set; }
        public int CustomerID { get; set; }
        public int CustPayID { get; set; }
        public long Cuit { get; set; }
        public int IvaID { get; set; }
        public int DaysDue { get; set; }
        public int DaysTol { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountPIBr { get; set; }
        public decimal DiscFinc { get; set; }
        public int Concepto;
        public string Note { get; set; }
        public string NoteHeader { get; set; }
        public string NoteFooter { get; set; }
        public string CreUser { get; set; }
        public DateTime CreDate { get; set; }
        public string Cai { get; set; }
        public DateTime CaiExp { get; set; }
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

    #region Customer
    public class enCustomer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string AddressStreet { get; set; }
        public string CityName { get; set; }
        public int IvaID { get; set; }
        public string Cuit { get; set; }
        public int PayTypeID { get; set; }
    }
    #endregion

    #region Citie
    public class enCitie
    {
        public string Name { get; set; }
        public string ProvinceID { get; set; }
        public string PostalCode { get; set; }
    }
    #endregion

    #region InvDesDetail
    public class enInvDesDetail
    {
        public int CustomerID { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public int Item { get; set; }
    }
    #endregion

    #region InvDesProduct
    public class enInvDesProduct
    {
        public int CustomerID { get; set; }
        public int LogAgentID { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public DateTime RemDate { get; set; }
        public string RemUser { get; set; }
        public int ProductID { get; set; }
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public string ProdDesc { get; set; }
        public string DrugName { get; set; }
        public int Units { get; set; }
        public string LaboratoryName { get; set; }
        public string Obs { get; set; }
        public string Note { get; set; }
        public string Batch { get; set; }
        public string ExpDate { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount1 { get; set; }
        public decimal Discount2 { get; set; }
        public decimal AverageCost { get; set; }
        public int Quantity { get; set; }
        public int DecPrice { get; set; }
        public bool DiscFinc { get; set; }
        public int Item { get; set; }
    }
    #endregion

    #region Product
    public class enProduct
    {
        public int ProductID { get; set; }
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public string ProdDesc { get; set; }
        public string DrugName { get; set; }
        public int Units { get; set; }
        public string LaboratoryName { get; set; }
        public string Note { get; set; }
        public string UnitDesc { get; set; }
    }
    #endregion

    #region Cheque
    public class enCheque
    {
        public int CustomerID { get; set; }
        public int DocNum { get; set; }
        public int BankID { get; set; }
        public string PostalCode { get; set; }
        public string CheckNum { get; set; }
        public DateTime CheckDate { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountExp { get; set; }
        public int Item { get; set; }
    }
    #endregion

    #region enFacturas
    public class enFacturas
    {
        public List<enInvoice> Invoices = new List<enInvoice>();
        public List<enCustomer> Customers = new List<enCustomer>();
        public List<enCitie> Cities = new List<enCitie>();
        public List<enInvDesDetail> Details = new List<enInvDesDetail>();
        public List<enInvDesProduct> ProdFav = new List<enInvDesProduct>();
        public List<enProduct> Products = new List<enProduct>();
        public List<enCheque> Cheques = new List<enCheque>();
    }
    #endregion
}
