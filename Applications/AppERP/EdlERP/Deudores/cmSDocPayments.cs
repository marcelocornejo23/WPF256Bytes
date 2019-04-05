using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region dgDiscFinc
    public class dgDiscFinc : Edl256.dgDocDetail
    {
        private int _entityid;
        private string _entityname;
        private string _doc;
        private DateTime _expdate;
        private DateTime _docdate;
        private DateTime _findate;
        private decimal _discfinc;
        private decimal _amountdoc;

        #region Properties
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public DateTime ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set { _findate = value; RaisePropertyChanged("FinDate"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountDto");
            }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountDto");
            }
        }
        public decimal AmountDto
        {
            get
            {
                return Math.Round(AmountDoc * DiscFinc / 100, 2);
            }
        }
        #endregion
    }
    #endregion
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _customerid;
        private string _customername;
        private int _custpayid;
        private DateTime _prvdate;
        private int _prvnum;
        #endregion

        #region Properties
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
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public DateTime PrvDate
        {
            get { return _prvdate; }
            set { _prvdate = value; RaisePropertyChanged("PrvDate"); }
        }
        public int PrvNum
        {
            get { return _prvnum; }
            set { _prvnum = value; RaisePropertyChanged("PrvNum"); }
        }

        public int SCustInvID { get; set; }
        public int SInvTypeID { get; set; }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgDiscFinc> DiscFinc = new Edl256.FullObservableCollection<dgDiscFinc>();

        public cmDocPayments()
        {
            Entity = new EdlERP.cmCustomer();
            DiscFinc.CollectionChanged += DiscFinc_CollectionChanged;
        }

        private void DiscFinc_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDto");
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDto
        {
            get { return DiscFinc.Select(x => x.AmountDto).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
            if (AccRel != null) AccRel.Clear();
            if (DiscFinc != null) DiscFinc.Clear();
        }
        #endregion

        #region SetTotal
        public override void SetTotal()
        {
            AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
            Amount = SumChecTTot + SumTranTTot + SumTaxesTot + SumCashsTot;
            AmountDif=Amount- Invoices.Sum(x => x.AmountPag);
            UpdEntry();
            SetAccRel();
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Financiero
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, Amount, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

