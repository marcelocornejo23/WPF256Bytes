using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
{
    #region enDocREClipper
    public class enDocREClipper : Edl256.dgRow
    {
        #region Fields
        private int _paynum;
        private DateTime _paydate;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private DateTime _docdate;
        private int _customerid;
        private string _customername;
        private decimal _amount;
        #endregion

        #region Properties
        public int PayNum
        {
            get { return _paynum; }
            set { _paynum = value; RaisePropertyChanged("PayNum"); }
        }
        public DateTime PayDate
        {
            get { return _paydate; }
            set { _paydate = value; RaisePropertyChanged("PayDate"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("DocFull");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocFull");
            }
        }
        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = Doc + _doclet + Edl256.Helper.StrZero(_docpto, 4) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        #endregion
    }
    #endregion

    #region cmRegsREClipper
    public class cmRegsREClipper: Edl256.cmBaseINPC
    {
        private int _procid;
        private DateTime _dateini;
        private DateTime _dateend;

        public int ProcID
        {
            get { return _procid; }
            set { _procid = value; RaisePropertyChanged("ProcID"); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }

        public Edl256.FullObservableCollection<enDocREClipper> Invoices = new Edl256.FullObservableCollection<enDocREClipper>();

        #region ResetList
        public override void ResetList()
        {
            if (Invoices != null) Invoices.Clear();
        }
        #endregion
    }
    #endregion

    #region enSQLREClipper
    public class enSQLREClipper
    {
        public int Recibo { get; set; }
        public int CodCli { get; set; }
        public string DocTip { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string DocFec { get; set; }
        public decimal ImpPag { get; set; }
        public int RetVal { get; set; }
    }
    #endregion
}
