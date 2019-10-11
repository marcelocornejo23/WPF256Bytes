using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region cdCustomer
    public class cdCustomer : EdlERP.cmCustomer
    {
        #region Fields
        private string _notedoc;
        private string _notedel;
        private int _atypeid;
        private string _gln;
        private bool? _glnactive;
        private bool? _invprod;
        private int _invtypeid;
        private int _smanagerid;
        private int _amanagerid;
        private int _panelgroupid;
        #endregion

        #region Properties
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
        public int PanelGroupID
        {
            get { return _panelgroupid; }
            set { _panelgroupid = value; RaisePropertyChanged("PanelGroupID"); }
        }
        #endregion

        #region DroCommercials
        private decimal _discount3;
        private decimal _discount4;
        private int _plistid;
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
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        #endregion

        #region DroDocuments
        public int RemCopies { get; set; }
        public int RemCopDif { get; set; }
        public bool FinPrice { get; set; }
        #endregion
    }
    #endregion

    #region cmCrudCustomer
    public class cmCrudCustomer : cdCustomer
    {
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlDRO.Deudores.dgFacTypesEnt> FacTypes = new Edl256.FullObservableCollection<EdlDRO.Deudores.dgFacTypesEnt>();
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
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public int IvaID { get; set; }
    }
    #endregion

    #region rpCustomer
    public class rpCustomer : cdCustomer
    {
        public string SPersonName { get; set; }
        public string PListName { get; set; }
        public string GciaTypeName { get; set; }
        public string IngBTypeName { get; set; }
        public string SManagerName { get; set; }
        public string AManagerName { get; set; }
        public string CustTypeName { get; set; }
        public string ATypeName { get; set; }

        #region FacCommercials
        public int DaysVal { get; set; }
        public decimal DiscExp { get; set; }
        public int DaysFin { get; set; }
        public decimal DiscFin { get; set; }
        public bool FDiscount { get; set; }
        public decimal DiscountG { get; set; }
        public decimal Discount1 { get; set; }
        public decimal Discount2 { get; set; }
        #endregion
    }
    #endregion
}

