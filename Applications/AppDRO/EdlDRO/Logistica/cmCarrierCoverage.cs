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
        private int _zondeliveryhour;
        private bool _zondmon;
        private bool _zondtue;
        private bool _zondwed;
        private bool _zondthu;
        private bool _zondfri;
        private bool _zondsat;
        private bool _zoncday;
        private bool _zoncfri;
        private bool _zoncsat;
        private bool _zondeliverypayment;
        private bool _zonhighvalue;
        private bool _zonlargevolumes;
        private bool _zonfragile;
        private bool _zondevorders;
        private bool _zondocuments;
        #endregion

        #region Properties
        public int ZonDeliveryHour
        {
            get { return _zondeliveryhour; }
            set { _zondeliveryhour = value; RaisePropertyChanged("ZonDeliveryHour"); }
        }
        public bool ZonDMon
        {
            get { return _zondmon; }
            set
            {
                _zondmon = value;
                Detail.Where(x=>x.Active & !x.IsCustom).Update(x => x.DMon = _zondmon);
                RaisePropertyChanged("ZonDMon");
            }
        }
        public bool ZonDTue
        {
            get { return _zondtue; }
            set
            {
                _zondtue = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DTue = _zondtue);
                RaisePropertyChanged("ZonDTue");
            }
        }
        public bool ZonDWed
        {
            get { return _zondwed; }
            set
            {
                _zondwed = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DWed = _zondwed);
                RaisePropertyChanged("ZonDWed");
            }
        }
        public bool ZonDThu
        {
            get { return _zondthu; }
            set
            {
                _zondthu = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DThu = _zondthu);
                RaisePropertyChanged("ZonDThu");
            }
        }
        public bool ZonDFri
        {
            get { return _zondfri; }
            set
            {
                _zondfri = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DFri = _zondfri);
                RaisePropertyChanged("ZonDFri");
            }
        }
        public bool ZonDSat
        {
            get { return _zondsat; }
            set
            {
                _zondsat = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DSat = _zondsat);
                RaisePropertyChanged("ZonDSat");
            }
        }
        public bool ZonCDay
        {
            get { return _zoncday; }
            set
            {
                _zoncday = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.CDay = _zoncday);
                RaisePropertyChanged("ZonCDay");
            }
        }
        public bool ZonCFri
        {
            get { return _zoncfri; }
            set
            {
                _zoncfri = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.CFri = _zoncfri);
                RaisePropertyChanged("ZonCFri");
            }
        }
        public bool ZonCSat
        {
            get { return _zoncsat; }
            set
            {
                _zoncsat = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.CSat = _zoncsat);
                RaisePropertyChanged("ZonCSat");
            }
        }
        public bool ZonDeliveryPayment
        {
            get { return _zondeliverypayment; }
            set
            {
                _zondeliverypayment = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DeliveryPayment = _zondeliverypayment);
                RaisePropertyChanged("ZonDeliveryPayment");
            }
        }
        public bool ZonLargeVolumes
        {
            get { return _zonlargevolumes; }
            set
            {
                _zonlargevolumes = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.LargeVolumes = _zonlargevolumes);
                RaisePropertyChanged("ZonLargeVolumes");
            }
        }
        public bool ZonHighValue
        {
            get { return _zonhighvalue; }
            set
            {
                _zonhighvalue = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.HighValue = _zonhighvalue);
                RaisePropertyChanged("ZonHighValue");
            }
        }
        public bool ZonFragile
        {
            get { return _zonfragile; }
            set
            {
                _zonfragile = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.Fragile = _zonfragile);
                RaisePropertyChanged("ZonFragile");
            }
        }
        public bool ZonDevOrders
        {
            get { return _zondevorders; }
            set
            {
                _zondevorders = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.DevOrders = _zondevorders);
                RaisePropertyChanged("ZonDevOrders");
            }
        }
        public bool ZonDocuments
        {
            get { return _zondocuments; }
            set
            {
                _zondocuments = value;
                Detail.Where(x => x.Active & !x.IsCustom).Update(x => x.Documents = _zondocuments);
                RaisePropertyChanged("ZonDocuments");
            }
        }
        #endregion

        #region Detail
        public cmCarrierCoverage()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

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
                    if (item.DMon != ZonDMon || item.DTue != ZonDTue || item.DWed != ZonDWed || item.DThu != ZonDThu || item.DFri != ZonDFri ||
                        item.CDay != ZonCDay || item.CFri != ZonCFri || item.CSat != ZonCSat || item.DeliveryPayment != ZonDeliveryPayment ||
                        item.LargeVolumes != ZonLargeVolumes || item.HighValue != ZonHighValue || item.Fragile != ZonFragile ||
                        item.DevOrders != ZonDevOrders || item.Documents != ZonDocuments)
                        isCustom = true;
                    item.IsCustom = isCustom;
                }
                else item.IsCustom = false;
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
    #endregion
}
