using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App256.Clipper
{
    #region Invoices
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
        public DateTime ExpDate { get; set; }
        public DateTime FinDate { get; set; }
        public int CustomerID { get; set; }
        public int CustPayID { get; set; }
        public int DaysExp { get; set; }
        public int DaysFin { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountPIbr { get; set; }
        public int Concepto;
        public string NoteHeader { get; set; }
        public string NoteFooter { get; set; }
        public string CreUser { get; set; }
        public DateTime CreDate { get; set; }
    }
    #endregion

    #region Customers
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

    #region Cities
    public class enCitie
    {
        public string Name { get; set; }
        public string ProvinceID { get; set; }
        public string PostalCode { get; set; }
    }
    #endregion

    #region enFacturas
    public class enFacturas
    {
        public List<enInvoice> Invoices = new List<enInvoice>();
        public List<enCustomer> Customers = new List<enCustomer>();
        public List<enCitie> Cities = new List<enCitie>();
    }
    #endregion
}
