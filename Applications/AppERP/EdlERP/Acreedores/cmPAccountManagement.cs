using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region dgAccountManagementHis
    public class dgAccountManagementHis : Edl256.dgRow
    {
        public string CreUser { get; set; }
        public DateTime CreDate { get; set; }
        public string Note { get; set; }
        private string _state;
        public string State
        {
            get { return _state; }
            set { _state = value; RaisePropertyChanged("State"); }
        }
        public string Flag
        {
            get { return _state; }
        }
    }
    #endregion

    #region cmAccountManagementDoc
    public class cmAccountManagementDoc : EdlERP.Deudores.dgAccount
    {
        public List<dgAccountManagementHis> History = new List<dgAccountManagementHis>();

        private string _note;
        private bool _selected;
        public string Note
        {
            get { return _note; }
            set
            {
                if (value == null) value = "";
                _note = value;
                RaisePropertyChanged("Note");
            }
        }
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; RaisePropertyChanged("Selected"); }
        }
    }
    #endregion

    #region cmAccountManagement
    public class cmAccountManagement : Edl256.cmRegs
    {
        private int _manageid;
        private int _supplierid;
        private string _state;
        private string _note;
        private string _statesearch;
        private DateTime _dateini;
        private DateTime _dateend;
        public int ManageID
        {
            get { return _manageid; }
            set { _manageid = value; RaisePropertyChanged("ManageID"); }
        }
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string State
        {
            get { return _state; }
            set { _state = value; RaisePropertyChanged("State"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string StateSearch
        {
            get { return _statesearch; }
            set { _statesearch = value; RaisePropertyChanged("StateSearch"); }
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

        #region Docs
        public Edl256.FullObservableCollection<EdlERP.Acreedores.cmAccountManagementDoc> Docs = new Edl256.FullObservableCollection<EdlERP.Acreedores.cmAccountManagementDoc>();
        public cmAccountManagement()
        {
            Docs.CollectionChanged += Docs_CollectionChanged;
        }

        private void Docs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDoc");
            RaisePropertyChanged("SumAmountPay");
            RaisePropertyChanged("SumAmountPan");
            RaisePropertyChanged("SumAmountDeu");
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDoc
        {
            get { return Docs.Select(x => x.AmountDoc).Sum(); }
        }
        public decimal SumAmountPay
        {
            get { return Docs.Select(x => x.AmountPay).Sum(); }
        }
        public decimal SumAmountPan
        {
            get { return Docs.Select(x => x.AmountPan).Sum(); }
        }
        public decimal SumAmountDeu
        {
            get { return Docs.Select(x => x.AmountDeu).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Docs != null) Docs.Clear();
        }
        #endregion
    }
    #endregion
}
