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
        private int _docid;
        private int _docidd;
        private int _docidc;
        private decimal _amount;
        private int _paynum;
        private DateTime _paydate;
        private string _docd;
        private string _docc;
        private int _customerid;
        private string _customername;
        private int _custdocdid;
        private int _custdoccid;
        #endregion

        #region Properties
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public int DocIDD
        {
            get { return _docidd; }
            set { _docidd = value; RaisePropertyChanged("DocIDD"); }
        }
        public int DocIDC
        {
            get { return _docidc; }
            set { _docidc = value; RaisePropertyChanged("DocIDC"); }
        }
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
        public string DocD
        {
            get { return _docd; }
            set { _docd = value; RaisePropertyChanged("DocD"); }
        }
        public string DocC
        {
            get { return _docc; }
            set { _docc = value; RaisePropertyChanged("DocC"); }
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
        public int CustDocDID
        {
            get { return _custdocdid; }
            set { _custdocdid = value; RaisePropertyChanged("CustDocDID"); }
        }
        public int CustDocCID
        {
            get { return _custdoccid; }
            set { _custdoccid = value; RaisePropertyChanged("CustDocCID"); }
        }
        #endregion
    }
    #endregion

    #region cmRegsREClipper
    public class cmRegsREClipper: Edl256.cmBaseINPC
    {
        private int _procid;
        public int ProcID
        {
            get { return _procid; }
            set { _procid = value; RaisePropertyChanged("ProcID"); }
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
}
