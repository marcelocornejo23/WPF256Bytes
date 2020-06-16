using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{

    #region dgCoverageDetail
    public class dgCoverageDetail : Edl256.dgRow
    {
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string LogAgentName { get; set; }

        #region Validation Unique
        private string _entitytype;
        private int _entityid;
        public string EntityType
        {
            get { return _entitytype; }
            set
            {
                _entitytype = value;
                RaisePropertyChanged("EntityType");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int EntityID
        {
            get { return _entityid; }
            set
            {
                _entityid = value;
                RaisePropertyChanged("EntityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return EntityType.ToString() + "*" + EntityID.ToString();
            }
        }
        #endregion

        #region Fields
        private bool _active;
        private int _deliveryhour;
        private bool _dmon;
        private bool _dtue;
        private bool _dwed;
        private bool _dthu;
        private bool _dfri;
        private bool _dsat;
        private bool _cday;
        private bool _cfri;
        private bool _csat;
        private bool _deliverypayment;
        private bool _highvalue;
        private bool _largevolumes;
        private bool _fragile;
        private bool _devorders;
        private bool _documents;
        private bool _iscustom;
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int DeliveryHour
        {
            get { return _deliveryhour; }
            set { _deliveryhour = value; RaisePropertyChanged("DeliveryHour"); }
        }
        public bool DMon
        {
            get { return _dmon; }
            set { _dmon = value; RaisePropertyChanged("DMon"); }
        }
        public bool DTue
        {
            get { return _dtue; }
            set { _dtue = value; RaisePropertyChanged("DTue"); }
        }
        public bool DWed
        {
            get { return _dwed; }
            set { _dwed = value; RaisePropertyChanged("DWed"); }
        }
        public bool DThu
        {
            get { return _dthu; }
            set { _dthu = value; RaisePropertyChanged("DThu"); }
        }
        public bool DFri
        {
            get { return _dfri; }
            set { _dfri = value; RaisePropertyChanged("DFri"); }
        }
        public bool DSat
        {
            get { return _dsat; }
            set { _dsat = value; RaisePropertyChanged("DSat"); }
        }
        public bool CDay
        {
            get { return _cday; }
            set { _cday = value; RaisePropertyChanged("CDay"); }
        }
        public bool CFri
        {
            get { return _cfri; }
            set { _cfri = value; RaisePropertyChanged("CFri"); }
        }
        public bool CSat
        {
            get { return _csat; }
            set { _csat = value; RaisePropertyChanged("CSat"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public bool HighValue
        {
            get { return _highvalue; }
            set { _highvalue = value; RaisePropertyChanged("HighValue"); }
        }
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        public bool DevOrders
        {
            get { return _devorders; }
            set { _devorders = value; RaisePropertyChanged("DevOrders"); }
        }
        public bool Documents
        {
            get { return _documents; }
            set { _documents = value; RaisePropertyChanged("Documents"); }
        }
        public bool IsCustom
        {
            get { return _iscustom; }
            set
            {
                _iscustom = value;
                RaisePropertyChanged("IsCustom");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return IsCustom ? "red" : "";
            }
        }
        #endregion
    }
    #endregion

    #region cmCarrierCoverage
    public class cmCarrierCoverage : Edl256.cmBaseINPC
    {
        #region Fields
        private int _carrierid;
        private int _carrierzoneid;
        private int _provinceid;
        private int _cityid;
        private int _searchtype;
        #endregion

        #region Properties
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set { _carrierzoneid = value; RaisePropertyChanged("CarrierZoneID"); }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public int SearchType
        {
            get { return _searchtype; }
            set { _searchtype = value; RaisePropertyChanged("SearchType"); }
        }
        #endregion

        #region Fields
        private int _deliveryhour;
        private bool _dmon;
        private bool _dtue;
        private bool _dwed;
        private bool _dthu;
        private bool _dfri;
        private bool _dsat;
        private bool _cday;
        private bool _cfri;
        private bool _csat;
        private bool _deliverypayment;
        private bool _highvalue;
        private bool _largevolumes;
        private bool _fragile;
        private bool _devorders;
        private bool _documents;
        #endregion

        #region Properties
        public int DeliveryHour
        {
            get { return _deliveryhour; }
            set { _deliveryhour = value; RaisePropertyChanged("DeliveryHour"); }
        }
        public bool DMon
        {
            get { return _dmon; }
            set
            {
                _dmon = value; RaisePropertyChanged("DMon");
                Detail.Update(x => DMon = _dmon).Where(x => x.Active & !x.IsCustom);
            }
        }
        public bool DTue
        {
            get { return _dtue; }
            set { _dtue = value; RaisePropertyChanged("DTue"); }
        }
        public bool DWed
        {
            get { return _dwed; }
            set { _dwed = value; RaisePropertyChanged("DWed"); }
        }
        public bool DThu
        {
            get { return _dthu; }
            set { _dthu = value; RaisePropertyChanged("DThu"); }
        }
        public bool DFri
        {
            get { return _dfri; }
            set { _dfri = value; RaisePropertyChanged("DFri"); }
        }
        public bool DSat
        {
            get { return _dsat; }
            set { _dsat = value; RaisePropertyChanged("DSat"); }
        }
        public bool CDay
        {
            get { return _cday; }
            set { _cday = value; RaisePropertyChanged("CDay"); }
        }
        public bool CFri
        {
            get { return _cfri; }
            set { _cfri = value; RaisePropertyChanged("CFri"); }
        }
        public bool CSat
        {
            get { return _csat; }
            set { _csat = value; RaisePropertyChanged("CSat"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public bool HighValue
        {
            get { return _highvalue; }
            set { _highvalue = value; RaisePropertyChanged("HighValue"); }
        }
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        public bool DevOrders
        {
            get { return _devorders; }
            set { _devorders = value; RaisePropertyChanged("DevOrders"); }
        }
        public bool Documents
        {
            get { return _documents; }
            set { _documents = value; RaisePropertyChanged("Documents"); }
        }
        #endregion

        public Edl256.FullObservableCollection<EdlDRO.dgCoverageDetail> Detail = new Edl256.FullObservableCollection<EdlDRO.dgCoverageDetail>();

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CheckIsCustom();
        }

        public void CheckIsCustom()
        {
            foreach (dgCoverageDetail item in Detail)
            {
                if (item.Active)
                {
                    bool isCustom = false;
                    if (item.DMon != DMon || item.DTue != DTue || item.DWed != DWed || item.DThu != DThu || item.DFri != DFri ||
                        item.CDay != CDay || item.CFri != CFri || item.CSat != CSat || item.DeliveryPayment != DeliveryPayment ||
                        item.LargeVolumes != LargeVolumes || item.HighValue != HighValue || item.Fragile != Fragile ||
                        item.DevOrders != DevOrders || item.Documents != Documents)
                        isCustom = true;
                    item.IsCustom = isCustom;
                }
            }
        }

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
    #endregion
}
