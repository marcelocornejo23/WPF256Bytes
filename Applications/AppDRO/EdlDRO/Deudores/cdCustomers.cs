using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region cdCustomer
    public class cdCustomer : EdlERP.cmCustomer
    {
        private string _notedoc;
        private string _notedel;
        private int _atypeid;
        private string _gln;
        private bool? _glnactive;
        private bool? _invprod;
        private int _invtypeid;
        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        private int _smanagerid;
        private int _amanagerid;
        private int _plistid;
        private bool? _finprice;
        private int _doctypeid;
        private int _remcopies;
        private int _invcopies;
        private int _panelgroupid;
        private decimal _discount3;
        private decimal _discount4;
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        public string NoteDel
        {
            get { return _notedel; }
            set { _notedel = value; RaisePropertyChanged("NoteDel"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("AtypeID"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public bool? GlnActive
        {
            get { return _glnactive; }
            set { _glnactive = value; RaisePropertyChanged("GlnActive"); }
        }
        public bool? InvProd
        {
            get { return _invprod; }
            set { _invprod = value; RaisePropertyChanged("InvProd"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale"); }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid"); }
        }
        public int SManagerID   
        {
            get { return _smanagerid; }
            set { _smanagerid = value; RaisePropertyChanged("SManagerID"); }
        }
        public int AManagerID
        {
            get { return _amanagerid; }
            set { _amanagerid = value; RaisePropertyChanged("AManagerID"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PistID"); }
        }
        public bool? FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        public int PanelGroupID
        {
            get { return _panelgroupid; }
            set { _panelgroupid = value; RaisePropertyChanged("PanelGroupID"); }
        }
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal Discount4
        {
            get { return _discount4; }
            set { _discount4 = value; RaisePropertyChanged("Discount4"); }
        }
    }
    #endregion

    #region cmCrudCustomer
    public class cmCrudCustomer : cdCustomer
    {
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlERP.dgFacTypeCust> FacTypes = new Edl256.FullObservableCollection<EdlERP.dgFacTypeCust>();
        public Edl256.FullObservableCollection<EdlERP.dgAdmDocCust> AdmDocs = new Edl256.FullObservableCollection<EdlERP.dgAdmDocCust>();
        public Edl256.FullObservableCollection<EdlERP.dgPercepcionesIBCust> PercepcionesIB = new Edl256.FullObservableCollection<EdlERP.dgPercepcionesIBCust>();
        public Edl256.FullObservableCollection<EdlERP.dgTaxes> Taxes = new Edl256.FullObservableCollection<EdlERP.dgTaxes>();
        public Edl256.FullObservableCollection<EdlDRO.dgLogAgentCust> LogAgents = new Edl256.FullObservableCollection<EdlDRO.dgLogAgentCust>();
        public Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust> BusinessAgents = new Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust>();
        public Edl256.FullObservableCollection<EdlERP.dgEntityContact> Notifications = new Edl256.FullObservableCollection<EdlERP.dgEntityContact>();
        public List<EdlERP.enEmailNotification> Emails = new List<EdlERP.enEmailNotification>();

        #region SetEmails
        public void SetEmails()
        {
            Emails.Clear();
            foreach (EdlERP.dgEntityContact item in Notifications)
            {
                foreach (EdlERP.dgEmailContact email in item.Emails)
                {
                    if (!String.IsNullOrEmpty(email.Email))
                    {
                        Emails.Add(new EdlERP.enEmailNotification()
                        {
                            InfTyp = item.InfTyp,
                            DocTyp = item.DocTyp,
                            EntityID = item.EntityID,
                            Email = email.Email,
                            Active = email.Active
                        });
                    }
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (SubAccounts != null) SubAccounts.Clear();
            if (FacTypes != null) FacTypes.Clear();
            if (AdmDocs != null) AdmDocs.Clear();
            if (PercepcionesIB != null) PercepcionesIB.Clear();
            if (Taxes != null) Taxes.Clear();
            if (Notifications != null) Notifications.Clear();
            if (Emails != null) Emails.Clear();
            if (LogAgents != null) LogAgents.Clear();
            if (BusinessAgents != null) BusinessAgents.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(SubAccounts.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    SubAccounts.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(FacTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    FacTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(AdmDocs.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    AdmDocs.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(Taxes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Taxes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            foreach (EdlERP.dgEntityContact item in Notifications)
            {
                if (item.Emails.Count > 0)
                {
                    dgRow.Clear();
                    dgRow.AddRange(item.Emails.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
                    j = 0;
                    for (int i = 0; i < dgRow.Count; i++)
                    {
                        if (dgRow[i].RowInvalid)
                        {
                            item.Emails.RemoveAt(j);
                            j--;
                        }
                        j++;
                    }
                }
            }
            SetEmails();
            dgRow.Clear();
            dgRow.AddRange(LogAgents.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    LogAgents.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(BusinessAgents.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    BusinessAgents.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion
    }
    #endregion

    #region rfCustomer
    public class rfCustomer : Edl256.cmReps
    {
        public int InvTypeID { get; set; }
        public int GroupID { get; set; }
        public int SPersonID { get; set; }
        public int SManagerID { get; set; }
        public int AManagerID { get; set; }
        public int PListID { get; set; }
        public int ATypeID { get; set; }
        public int CustTypeID { get; set; }
        public int PayTypeID { get; set; }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public int IvaID { get; set; }
        public int IngBTypeID { get; set; }
        public int GciaTypeID { get; set; }
    }
    #endregion

    #region rpCustomer
    public class rpCustomer : cdCustomer
    {
        private string _spersonname;
        private string _smanagername;
        private string _amanagername;
        private string _plistname;
        private string _atypename;
        private string _custtypename;
        private string _ingbtypename;
        private string _gciatypename;
        public string SPersonName
        {
            get { return _spersonname; }
            set { _spersonname = value; RaisePropertyChanged("SPersonName"); }
        }
        public string SManagerName
        {
            get { return _smanagername; }
            set { _smanagername = value; RaisePropertyChanged("SManagerName"); }
        }
        public string AManagerName
        {
            get { return _amanagername; }
            set { _amanagername = value; RaisePropertyChanged("AManagerName"); }
        }
        public string PListName
        {
            get { return _plistname; }
            set { _plistname = value; RaisePropertyChanged("PListName"); }
        }
        public string ATypeName
        {
            get { return _atypename; }
            set { _atypename = value; RaisePropertyChanged("ATypeName"); }
        }
        public string CustTypeName
        {
            get { return _custtypename; }
            set { _custtypename = value; RaisePropertyChanged("CustTypeName"); }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public string IngBTypeName
        {
            get { return _ingbtypename; }
            set { _ingbtypename = value; RaisePropertyChanged("IngBTypeName"); }
        }
    }
    #endregion
}

