using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _invtypeid;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private DateTime _docdate;
        private DateTime _perserini;
        private DateTime _perserend;
        private int _supplierid;
        private string _suppliername;
        private string _provinceid;
        private string _cityname;
        private decimal _amount;
        private int _copies;
        private bool? _closed;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private string _address;
        private string _postalcode;
        private string _provincename;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                UpdEntry();
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }

        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 4) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime PerSerIni
        {
            get { return _perserini; }
            set { _perserini = value; RaisePropertyChanged("PerSerIni"); }
        }
        public DateTime PerSerEnd
        {
            get { return _perserend; }
            set { _perserend = value; RaisePropertyChanged("PerSerEnd"); }
        }
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }

        public string ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("Amount");
            }
        }
        public int Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public bool? Closed
        {
            get { return _closed; }
            set { _closed = value; RaisePropertyChanged("Closed"); }
        }
        #endregion
        public cmDocPayments()
        {
            Entity = new EdlERP.cmSupplier();
        }
    }
}
