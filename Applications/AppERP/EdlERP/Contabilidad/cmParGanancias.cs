using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enParGanancias
    public class enParGanancias
    {
        public int RetGciaID { get; set; }
        public int GciaTypeID { get; set; }
        public int GciaInscID { get; set; }
        public decimal MinimoNoImponible { get; set; }
        public decimal MinimoRetencion { get; set; }
        public decimal Tasa { get; set; }
        public decimal EscalaMinimo { get; set; }
        public decimal EscalaMaximo { get; set; }
        public decimal EscalaMontoFijo { get; set; }
        public decimal AmountPayM { get; set; }
        public decimal AmountRetM { get; set; }
        public bool AutoRetencion { get; set; }
    }
    #endregion

    #region dgParGanancias
    public class dgParGanancias : Edl256.dgRow
    {
        #region Validation Unique
        private int _retgciaid;
        public int RetGciaID
        {
            get { return _retgciaid; }
            set
            {
                _retgciaid = value;
                RaisePropertyChanged("RetGciaID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return RetGciaID.ToString();
            }
        }
        #endregion

        public int GciaTypeID { get; set; }
        public string GciaTypeName { get; set; }
        public int GciaInscID { get; set; }
        public string GciaInscName { get; set; }
        public decimal MinimoNoImponible { get; set; }
        public decimal MinimoRetencion { get; set; }
        public decimal Tasa { get; set; }
        public decimal EscalaMinimo { get; set; }
        public decimal EscalaMaximo { get; set; }
        public decimal EscalaMontoFijo { get; set; }
    }
    #endregion

    #region cmRetPasGanancias
    public class cmRetPasGanancias : Edl256.cmBaseINPC
    {
        private int _docpto;
        private int _docnum;
        private int _paypto;
        private int _paynum;
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("DocAccount");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocAccount");
            }
        }

        public string DocAccount
        {
            get
            {
                return Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8);
            }
        }

        public int PayPto
        {
            get { return _paypto; }
            set
            {
                _paypto = value;
                RaisePropertyChanged("PayPto");
                RaisePropertyChanged("PayAccount");
            }
        }
        public int PayNum
        {
            get { return _paynum; }
            set
            {
                _paynum = value;
                RaisePropertyChanged("PayNum");
                RaisePropertyChanged("PayAccount");
            }
        }

        public string PayAccount
        {
            get
            {
                return Edl256.Helper.StrZero(PayPto, 4) + Edl256.Helper.StrZero(PayNum, 8);
            }
        }
        public int TaxID { get; set; }
        public string Comprobante { get; set; }
        public int DocID { get; set; }
        public DateTime DocDate { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string AddressStreet { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string Cuit { get; set; }
        public string IvaName { get; set; }
        public string GciaInsc { get; set; }
        public int GciaTypeID { get; set; }
        public string GciaTypeName { get; set; }
        public int GciaInscID { get; set; }
        public string GciaInscName { get; set; }
        public decimal GciaComm { get; set; }
        public decimal MinimoNoImponible { get; set; }
        public decimal Tasa { get; set; }
        public decimal EscalaMinimo { get; set; }
        public decimal EscalaMaximo { get; set; }
        public decimal EscalaMontoFijo { get; set; }
        public decimal AmountPayM { get; set; }
        public decimal AmountRetM { get; set; }
        public decimal AmountPay { get; set; }
        public decimal AmountRet { get; set; }
        public bool AutoRetencion { get; set; }
    }
    #endregion

    #region enRetDocNum
    public class enRetDocNum
    {
        public int TaxID { get; set; }
        public int DocNum { get; set; }

        #region SetPrinter
        //public string PrintFormName;
        //public bool PDFPrinter;
        //public int Copies;
        //public int CopDif;
        //public string PrnTrayName { get; set; }
        //public string PrnDocCopie { get; set; }
        #endregion
    }
    #endregion

    #region enRetencionesPas
    public class enRetencionesPas
    {
        public string TaxName { get; set; }
        public DateTime DocDate { get; set; }
        public int CerPto { get; set; }
        public int CerNum { get; set; }
        public string Concepto { get; set; }
        public string Cuit { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public decimal AmountMin { get; set; }
        public decimal AmountPay { get; set; }
        public decimal AmountPayM { get; set; }
        public decimal AmountRetM { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal Tasa { get; set; }
        public decimal AmountRet { get; set; }
    }
    #endregion
}
