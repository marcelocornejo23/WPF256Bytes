using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region cdSupplier
    public class cdSupplier : EdlERP.cmSupplier
    {
        #region Fields
        private int _atypeid;
        private string _gln;
        private bool? _glnactive;
        private bool? _invprod;
        private int _invtypeid;
        private int _panelgroupid;
        #endregion

        #region Properties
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
        public int PanelGroupID
        {
            get { return _panelgroupid; }
            set { _panelgroupid = value; RaisePropertyChanged("PanelGroupID"); }
        }
        #endregion

        #region DroCommercials
        public decimal Discount3;
        public decimal Discount4;
        #endregion
    }
    #endregion

    #region cmCrudSupplier
    public class cmCrudSupplier : cdSupplier
    {
        public Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlDRO.Acreedores.dgFacTypesEnt> FacTypes = new Edl256.FullObservableCollection<EdlDRO.Acreedores.dgFacTypesEnt>();
        public Edl256.FullObservableCollection<EdlERP.dgAdmDocSupp> AdmDocs = new Edl256.FullObservableCollection<EdlERP.dgAdmDocSupp>();
        public Edl256.FullObservableCollection<EdlERP.dgTaxes> Taxes = new Edl256.FullObservableCollection<EdlERP.dgTaxes>();
        public Edl256.FullObservableCollection<EdlERP.dgRetencionesIBSupp> RetencionesIB = new Edl256.FullObservableCollection<EdlERP.dgRetencionesIBSupp>();
        public Edl256.FullObservableCollection<EdlDRO.dgLogAgentSupp> LogAgents = new Edl256.FullObservableCollection<EdlDRO.dgLogAgentSupp>();
        public Edl256.FullObservableCollection<EdlDRO.dgLaboratoriesSupp> Laboratories = new Edl256.FullObservableCollection<EdlDRO.dgLaboratoriesSupp>();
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
            if (RetencionesIB != null) RetencionesIB.Clear();
            if (Taxes != null) Taxes.Clear();
            if (Notifications != null) Notifications.Clear();
            if (Emails != null) Emails.Clear();
            if (LogAgents != null) LogAgents.Clear();
            if (Laboratories != null) Laboratories.Clear();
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
            dgRow.AddRange(Laboratories.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Laboratories.RemoveAt(j);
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
                case "dgAdmDocSupp":
                    AdmDocs.RemoveAt(currIndex);
                    break;
                case "dgRetencionesIBSupp":
                    RetencionesIB.RemoveAt(currIndex);
                    break;
                case "dgTaxes":
                    Taxes.RemoveAt(currIndex);
                    break;
                case "dgLogAgentSupp":
                    LogAgents.RemoveAt(currIndex);
                    break;
                case "dgLaboratoriesSupp":
                    Laboratories.RemoveAt(currIndex);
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
                    EdlDRO.Acreedores.dgFacTypesEnt obj = new EdlDRO.Acreedores.dgFacTypesEnt();
                    Edl256.InpcHelper.CopyObject((EdlDRO.Acreedores.dgFacTypesEnt)oRow, obj);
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
                    FacTypes.Insert(currIndex, (EdlDRO.Acreedores.dgFacTypesEnt)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region rfSupplier
    public class rfSupplier : EdlERP.rfSupplier
    {
        public int InvTypeID { get; set; }
        public int ATypeID { get; set; }
    }
    #endregion

    #region rpSupplier
    public class rpSupplier : cdSupplier
    {
        public string InvTypeName;
        public string SuppTypeName;
        public string FilComName;
        public string FilPayName;
        public string DaysExpName;
        public string IngBTypeName;

        public int ProvinceID;
        public string ATypeName;

        #region FacCommercials
        public int DaysVal;
        public decimal DiscExp;
        public int DaysFin;
        public decimal DiscFin;
        public bool? FDiscount;
        public decimal DiscountG;
        public decimal Discount1;
        public decimal Discount2;
        #endregion
    }
    #endregion
}

