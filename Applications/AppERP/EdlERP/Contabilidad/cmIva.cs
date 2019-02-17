using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enIva
    public class enIva
    {
        public int IvaID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmIva
    public class cmIva : Edl256.cmCRUD
    {
        private int _ivaid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
    #endregion

    #region rpIvaDet
    public class rpIvaDet
    {
        public string Periodo { get; set; }
        public DateTime RegDate { get; set; }
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string Cuit { get; set; }
        public string TaxName { get; set; }
        public decimal IvaTas1Grav { get; set; }
        public decimal IvaTas1Tax { get; set; }
        public decimal IvaTas2Grav { get; set; }
        public decimal IvaTas2Tax { get; set; }
        public decimal IvaTas3Grav { get; set; }
        public decimal IvaTas3Tax { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal AmountIva { get; set; }
        public decimal AmountExe { get; set; }
        public decimal AmountNGra { get; set; }
        public decimal AmountOTri { get; set; }
        public decimal AmountIInt { get; set; }
        public decimal AmountPIva { get; set; }
        public decimal AmountPIBr { get; set; }
        public decimal AmountPMun { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpIvaSia
    public class rpIvaSia
    {
        public string Periodo { get; set; }
        public string Tipo { get; set; }
        public string Concepto { get; set; }
        public decimal TasaIva { get; set; }
        public decimal Gravado { get; set; }
        public decimal Iva { get; set; }
        public decimal Facturado { get; set; }
        public decimal Total { get; set; }
        public decimal Saldo { get; set; }
    }
    #endregion
}
