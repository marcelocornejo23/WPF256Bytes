using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
{
    #region enDocNCClipper
    public class enDocNCClipper : EdlERP.Deudores.cmInvoice
    {
        private int _itemnum;
        private string _ncdoc;
        private int _nccbtetipo;
        private int _ncdocnum;
        private string _nccai;
        private DateTime _nccaiexp;
        //private int _tmpnum;
        public int ItemNum
        {
            get { return _itemnum; }
            set { _itemnum = value; RaisePropertyChanged("ItemNum"); }
        }
        public string NCDoc
        {
            get { return _ncdoc; }
            set { _ncdoc = value; RaisePropertyChanged("NCDoc"); }
        }
        public int NCCbteTipo
        {
            get { return _nccbtetipo; }
            set { _nccbtetipo = value; RaisePropertyChanged("NCCbteTipo"); }
        }
        public int NCDocNum
        {
            get { return _ncdocnum; }
            set { _ncdocnum = value; RaisePropertyChanged("NCDocNum"); }
        }
        public string NCCai
        {
            get { return _nccai; }
            set { _nccai = value; RaisePropertyChanged("NCCai"); }
        }
        public DateTime NCCaiExp
        {
            get { return _nccaiexp; }
            set { _nccaiexp = value; RaisePropertyChanged("NCCaiExp"); }
        }
        private string _flag2;
        public string Flag2
        {
            get { return _flag2; }
            set { _flag2 = value; RaisePropertyChanged("Flag2"); }
        }
        //public int TmpNum
        //{
        //    get { return _tmpnum; }
        //    set { _tmpnum = value; RaisePropertyChanged("TmpNum"); }
        //}
    }
    #endregion

    #region cmRegsNCClipper
    public class cmRegsNCClipper: Edl256.cmBaseINPC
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

        public Edl256.FullObservableCollection<enDocNCClipper> Invoices = new Edl256.FullObservableCollection<enDocNCClipper>();

        #region ResetList
        public override void ResetList()
        {
            if (Invoices != null) Invoices.Clear();
        }
        #endregion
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

}
