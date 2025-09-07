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
        private bool? _invprod;
        private int _invtypeid;
        private int _smanagerid;
        private int _amanagerid;
        private int _daysbud;
        private decimal _utilic;
        #endregion

        #region Properties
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
        public int DaysBud
        {
            get { return _daysbud; }
            set { _daysbud = value; RaisePropertyChanged("DaysBud"); }
        }
        public decimal UtiLic
        {
            get { return _utilic; }
            set { _utilic = value; RaisePropertyChanged("UtiLic"); }
        }
        #endregion

        #region DroCommercials
        public decimal Discount3;
        public decimal Discount4;
        public int PListID;
        public string FilComID;
        public string FilPayID;
        #endregion

        #region DroDocuments
        public int RemCopies;
        public int RemCopDif;
        public bool FinPrice;
        public int DocFormID;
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
        public Edl256.FullObservableCollection<EdlDRO.dgAgentsCust> Agents = new Edl256.FullObservableCollection<EdlDRO.dgAgentsCust>();
        public Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust> BusinessAgents = new Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust>();
        public Edl256.FullObservableCollection<EdlERP.dgEntityContact> Notifications = new Edl256.FullObservableCollection<EdlERP.dgEntityContact>();
        public List<EdlERP.enEmailNotification> Emails = new List<EdlERP.enEmailNotification>();

        public cmCrudCustomer()
        {
            FacTypes.CollectionChanged += FacTypes_CollectionChanged;
        }

        private void FacTypes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (FacTypes.Where(x => x.FacItemID == 0).Count() > 0)
            {
                int FacTypeID = FacTypes.Where(x => x.FacItemID == 0).First().FacTypeID;
                if (FacTypeID > 0)
                {
                    int FacItemID = FacTypes.Where(x => x.FacTypeID == FacTypeID).OrderByDescending(x => x.FacItemID).First().FacItemID + 1;
                    FacTypes.Where(x => x.FacTypeID == FacTypeID & x.FacItemID == 0).First().FacItemID = FacItemID;
                }
            }
        }

        #region SetEmails
        public void SetEmails()
        {
            Emails.Clear();
            foreach (EdlERP.dgEntityContact item in Notifications)
            {
                foreach (Edl256.dgEmailContact email in item.Emails)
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
            if (Agents != null) Agents.Clear();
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
            dgRow.AddRange(Agents.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Agents.RemoveAt(j);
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

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgSubAccount":
                    SubAccounts.RemoveAt(currIndex);
                    break;
                case "dgFacTypesEnt":
                    FacTypes.RemoveAt(currIndex);
                    break;
                case "dgAdmDocCust":
                    AdmDocs.RemoveAt(currIndex);
                    break;
                case "dgPercepcionesIBCust":
                    PercepcionesIB.RemoveAt(currIndex);
                    break;
                case "dgTaxes":
                    Taxes.RemoveAt(currIndex);
                    break;
                case "dgAgentsCust":
                    Agents.RemoveAt(currIndex);
                    break;
                case "dgBusinessAgentCust":
                    BusinessAgents.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region DuplicateItemList
        public override void DuplicateItemList(Edl256.dgRow oRow)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgFacTypesEnt":
                    int FacItemID = FacTypes.OrderByDescending(x => x.FacItemID).First().FacItemID + 1;
                    EdlDRO.Deudores.dgFacTypesEnt obj = new EdlDRO.Deudores.dgFacTypesEnt();
                    Edl256.InpcHelper.CopyObject((EdlDRO.Deudores.dgFacTypesEnt)oRow, obj);
                    obj.FacItemID = FacItemID;
                    obj.Description = "";
                    obj.IsDefault = false;
                    FacTypes.Add(obj);
                    break;
            }
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgFacTypesEnt":
                    FacTypes.RemoveAt(prevIndex);
                    FacTypes.Insert(currIndex, (EdlDRO.Deudores.dgFacTypesEnt)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region rfCustomer
    public class rfCustomer : EdlERP.rfCustomer
    {
        public int InvTypeID { get; set; }
        public int SManagerID { get; set; }
        public int AManagerID { get; set; }
        public int PListID { get; set; }
    }
    #endregion

    #region rpCustomer
    public class rpCustomer : cdCustomer
    {
        public string InvTypeName;
        public string SPersonName;
        public string CustTypeName;
        public string FilComName;
        public string FilPayName;
        public string DaysDueName;
        public string FDiscountName;
        public string GciaTypeName;
        public string IngBTypeName;

        public string PListName;
        public string SManagerName;
        public string AManagerName;

        #region FacCommercials
        public int DaysVal;
        public decimal DiscDue;
        public int DaysFin;
        public decimal DiscFin;
        public bool FDiscount;
        public decimal DiscountG;
        public decimal Discount1;
        public decimal Discount2;
        public decimal UtiLic;
        #endregion
    }
    #endregion
}

