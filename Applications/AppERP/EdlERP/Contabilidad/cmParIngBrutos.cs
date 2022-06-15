using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enParIngBrutos
    public class enParIngBrutos
    {
        public int TaxID { get; set; }
        public decimal Tasa { get; set; }
        public decimal Coeficiente { get; set; }
        public DateTime ExcIniDate { get; set; }
        public DateTime ExcEndDate { get; set; }
        public decimal ExcPercent { get; set; }
        public decimal IMin1Ret { get; set; }
        public decimal IMin2Ret { get; set; }
    }
    #endregion

    #region dgParIngBrutos
    public class dgParIngBrutos : Edl256.dgRow
    {
        #region Validation Unique
        private int _provinceid;
        public int ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProvinceID.ToString();
            }
        }
        #endregion

        private string _provincename;
        private string _freperact;
        private string _freperpas;
        private string _freretact;
        private string _freretpas;
        private string _appperact;
        private string _appperpas;
        private string _appretact;
        private string _appretpas;
        private int _codregper;
        private int _codregret;
        private int _codopeper;
        private int _codoperet;
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public string FrePerAct
        {
            get { return _freperact; }
            set { _freperact = value; RaisePropertyChanged("FrePerAct"); }
        }
        public string FrePerPas
        {
            get { return _freperpas; }
            set { _freperpas = value; RaisePropertyChanged("FrePerPas"); }
        }
        public string FreRetAct
        {
            get { return _freretact; }
            set { _freretact = value; RaisePropertyChanged("FreRetAct"); }
        }
        public string FreRetPas
        {
            get { return _freretpas; }
            set { _freretpas = value; RaisePropertyChanged("FreRetPas"); }
        }
        public string AppPerAct
        {
            get { return _appperact; }
            set { _appperact = value; RaisePropertyChanged("AppPerAct"); }
        }
        public string AppPerPas
        {
            get { return _appperpas; }
            set { _appperpas = value; RaisePropertyChanged("AppPerPas"); }
        }
        public string AppRetAct
        {
            get { return _appretact; }
            set { _appretact = value; RaisePropertyChanged("AppRetAct"); }
        }
        public string AppRetPas
        {
            get { return _appretpas; }
            set { _appretpas = value; RaisePropertyChanged("AppRetPas"); }
        }

        public int CodRegPer
        {
            get { return _codregper; }
            set { _codregper = value; RaisePropertyChanged("CodRegPer"); }
        }
        public int CodRegRet
        {
            get { return _codregret; }
            set { _codregret = value; RaisePropertyChanged("CodRegRet"); }
        }
        public int CodOpePer
        {
            get { return _codopeper; }
            set { _codopeper = value; RaisePropertyChanged("CodOpePer"); }
        }
        public int CodOpeRet
        {
            get { return _codoperet; }
            set { _codoperet = value; RaisePropertyChanged("CodOpeRet"); }
        }

        public string AccVtaID { get; set; }
        public string AccVtaName { get; set; }
        public bool AgentPer { get; set; }
        public bool AgentRet { get; set; }
        public bool ExentPer { get; set; }
        public bool ExentRet { get; set; }
        public int TaxPerID { get; set; }
        public string TaxPerName { get; set; }
        public int TaxRetID { get; set; }
        public string TaxRetName { get; set; }
        public decimal Tasa1Per { get; set; }
        public decimal IMin1Per { get; set; }
        public decimal Tasa2Per { get; set; }
        public decimal IMin2Per { get; set; }
        public decimal Tasa1Ret { get; set; }
        public decimal IMin1Ret { get; set; }
        public decimal Tasa2Ret { get; set; }
        public decimal IMin2Ret { get; set; }
        public bool Adelanto { get; set; }
        public decimal TasaAdel { get; set; }
        public decimal CoefAdel { get; set; }
    }
    #endregion

    #region cmRetPasIngBrutos
    public class cmRetPasIngBrutos : Edl256.cmBaseINPC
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

        public string Comprobante { get; set; }
        public int DocID { get; set; }
        public int Item { get; set; }
        public DateTime DocDate { get; set; }
        public string RetProvinceID { get; set; }
        public string RetProvinceName { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string AddressStreet { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string Cuit { get; set; }
        public string IvaName { get; set; }
        public int TaxID { get; set; }
        public string IngBInsc { get; set; }
        public int IngBTypeID { get; set; }
        public string IngBTypeName { get; set; }
        public decimal Tasa { get; set; }
        public decimal Coeficiente { get; set; }
        public decimal Minimo { get; set; }
        public decimal AmountPay { get; set; }
        public decimal AmountRet { get; set; }
    }
    #endregion

    #region enPerIngBrutos
    public class enPerIngBrutos
    {
        public int CustomerID { get; set; }
        public int TaxID { get; set; }
        public string TaxName { get; set; }
        public decimal Tasa { get; set; }
        public DateTime ExcIniDate { get; set; }
        public DateTime ExcEndDate { get; set; }
        public decimal ExcPercent { get; set; }
    }
    #endregion
}
