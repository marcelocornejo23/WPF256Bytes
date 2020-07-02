using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgDeliveryCarrier
    public class dgDeliveryCarrier : Edl256.dgRow
    {
        public string CarrierName { get; set; }

        #region Fields
        private bool _active;
        private bool _apply;
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool Apply
        {
            get { return _apply; }
            set { _apply = value; RaisePropertyChanged("Apply"); }
        }
        #endregion

        #region Validation Unique
        private int _carrierid;
        public int CarrierID
        {
            get { return _carrierid; }
            set
            {
                _carrierid = value;
                RaisePropertyChanged("CarrierID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CarrierID.ToString();
            }
        }
        #endregion
        public string Flag
        {
            get
            {
                return !Active ? "gray" : "";
            }
        }
    }
    #endregion

    #region dgCarrierDetail
    public class dgCarrierDetail : Edl256.dgRow
    {
        public string CarrierName { get; set; }
        public int DeliveryHour { get; set; }

        #region Fields
        private bool _active;
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        private string _entitytype;
        private int _entityid;
        private int _carrierid;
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
        public int CarrierID
        {
            get { return _carrierid; }
            set
            {
                _carrierid = value;
                RaisePropertyChanged("CarrierID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return EntityType.ToString() + "*" + EntityID.ToString() + "*" + CarrierID.ToString();
            }
        }
        #endregion
        public string Flag
        {
            get
            {
                return !Active ? "gray" : "";
            }
        }
    }
    #endregion

    #region dgDeliveryDetail
    public class dgDeliveryDetail : Edl256.dgRow
    {
        #region Properties
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string LogAgentName { get; set; }
        public int DeliveryHour { get; set; }
        public int CarrierID1 { get; set; }
        public int CarrierID2 { get; set; }
        public int CarrierID3 { get; set; }
        public string CarrierName1 { get; set; }
        public string CarrierName2 { get; set; }
        public string CarrierName3 { get; set; }
        public bool CarrierActive1 { get; set; }
        public bool CarrierActive2 { get; set; }
        public bool CarrierActive3 { get; set; }
        #endregion

        public Edl256.FullObservableCollection<EdlDRO.dgCarrierDetail> Carriers = new Edl256.FullObservableCollection<EdlDRO.dgCarrierDetail>();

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

        #region Flags
        public string Flag1
        {
            get
            {
                return CarrierID1 != 0 & !CarrierActive1 ? "gray" : "";
            }
        }
        public string Fla2
        {
            get
            {
                return CarrierID2 != 0 & !CarrierActive2 ? "gray" : "";
            }
        }
        public string Flag3
        {
            get
            {
                return CarrierID3 != 0 & !CarrierActive3 ? "gray" : "";
            }
        }
        #endregion
    }
    #endregion

    #region dgDeliveryCoverage
    public class dgDeliveryCoverage : Edl256.dgRow
    {
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string LogAgentName { get; set; }
        public int DeliveryHour { get; set; }
        public string CarrierName { get; set; }
        public int LevNum { get; set; }
        public bool Active { get; set; }

        #region Validation Unique
        private string _entitytype;
        private int _entityid;
        private int _carrierid;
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
        public int CarrierID
        {
            get { return _carrierid; }
            set
            {
                _carrierid = value;
                RaisePropertyChanged("CarrierID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return EntityType.ToString() + "*" + EntityID.ToString() + "*" + CarrierID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmCarrierDelivery
    public class cmCarrierDelivery : Edl256.cmBaseINPC
    {
        #region Fields
        private int _carrierid;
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

        #region Detail
        public cmCarrierDelivery()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier> Carriers = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier>();
        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryDetail> Detail = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryDetail>();
        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> Coverage = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage>();

        #region SetDetail
        public void SetDetail()
        {
            Detail.Clear();
            string EntityType = "";
            int EntityID = 0;
            int Index = 0;
            foreach (dgDeliveryCoverage item in Coverage.OrderBy(x => x.ProvinceName).ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName)
                .ThenBy(x => x.EntityType).ThenBy(x => x.EntityID).ThenBy(x => x.LevNum).ThenBy(x => x.OrdNum).ThenBy(x => x.CarrierName))
            {
                if (item.EntityType != EntityType || item.EntityID != EntityID)
                {
                    EntityType = item.EntityType;
                    EntityID = item.EntityID;
                    Index = 0;
                    Detail.Add(new EdlDRO.dgDeliveryDetail()
                    {
                        EntityType = item.EntityType,
                        EntityID = item.EntityID,
                        ProvinceName = item.ProvinceName,
                        CityName = item.CityName,
                        LogAgentName = item.LogAgentName,
                        DeliveryHour = item.DeliveryHour
                    });
                }
                if (item.CarrierID != 0)
                {
                    EdlDRO.dgCarrierDetail Carrier = new dgCarrierDetail()
                    {
                        EntityType = item.EntityType,
                        EntityID = item.EntityID,
                        CarrierID = item.CarrierID,
                        CarrierName = item.CarrierName,
                        DeliveryHour = item.DeliveryHour,
                        OrdNum = item.OrdNum,
                        Active = item.Active
                    };
                    dgDeliveryDetail carr = Detail.Where(x => x.EntityType == item.EntityType & x.EntityID == item.EntityID).First();
                    carr.Carriers.Add(Carrier);
                    Index++;
                    switch (Index)
                    {
                        case 1:
                            carr.CarrierID1 = Carrier.CarrierID;
                            carr.CarrierName1 = Carrier.CarrierName;
                            carr.CarrierActive1 = Carrier.Active;
                            break;
                        case 2:
                            carr.CarrierID2 = Carrier.CarrierID;
                            carr.CarrierName2 = Carrier.CarrierName;
                            carr.CarrierActive2 = Carrier.Active;
                            break;
                        case 3:
                            carr.CarrierID3 = Carrier.CarrierID;
                            carr.CarrierName3 = Carrier.CarrierName;
                            carr.CarrierActive3 = Carrier.Active;
                            break;
                    }
                }
            }
        }
        #endregion

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CheckDetail();
        }

        public void CheckDetail()
        {
            foreach (dgDeliveryDetail item in Detail)
            {

            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Coverage != null) Coverage.Clear();
            if (Detail != null) Detail.Clear();
            if (Carriers != null) Carriers.Clear();
        }
        #endregion
    }
    #endregion
}
