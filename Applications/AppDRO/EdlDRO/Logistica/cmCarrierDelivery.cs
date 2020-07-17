using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgDeliveryCarrier
    public class dgDeliveryCarrier : Edl256.dgRow
    {
        public string CarrierName { get; set; }
        public decimal CarrierOrder { get; set; }
        public int CarrierCount { get; set; }

        #region Fields
        private bool _active = true;
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value; RaisePropertyChanged("Active");
                RaisePropertyChanged("Flag");
            }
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
        public int LevNum { get; set; }
        public int DeliveryHour { get; set; }

        #region Fields
        private bool _active;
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
        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value; RaisePropertyChanged("Active");
                RaisePropertyChanged("Flag");
            }
        }
        public bool DMon
        {
            get { return _dmon; }
            set
            {
                _dmon = value; RaisePropertyChanged("DMon");
                RaisePropertyChanged("Flag0");
            }
        }
        public bool DTue
        {
            get { return _dtue; }
            set
            {
                _dtue = value; RaisePropertyChanged("DTue");
                RaisePropertyChanged("Flag1");
            }
        }
        public bool DWed
        {
            get { return _dwed; }
            set
            {
                _dwed = value; RaisePropertyChanged("DWed");
                RaisePropertyChanged("Flag2");
            }
        }
        public bool DThu
        {
            get { return _dthu; }
            set
            {
                _dthu = value; RaisePropertyChanged("DThu");
                RaisePropertyChanged("Flag3");
            }
        }
        public bool DFri
        {
            get { return _dfri; }
            set
            {
                _dfri = value; RaisePropertyChanged("DFri");
                RaisePropertyChanged("Flag4");
            }
        }
        public bool DSat
        {
            get { return _dsat; }
            set
            {
                _dsat = value; RaisePropertyChanged("DSat");
                RaisePropertyChanged("Flag5");
            }
        }
        public bool CDay
        {
            get { return _cday; }
            set
            {
                _cday = value; RaisePropertyChanged("CDay");
                RaisePropertyChanged("Flag6");
            }
        }
        public bool CFri
        {
            get { return _cfri; }
            set
            {
                _cfri = value; RaisePropertyChanged("CFri");
                RaisePropertyChanged("Flag7");
            }
        }
        public bool CSat
        {
            get { return _csat; }
            set
            {
                _csat = value; RaisePropertyChanged("CSat");
                RaisePropertyChanged("Flag8");
            }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set
            {
                _deliverypayment = value; RaisePropertyChanged("DeliveryPayment");
                RaisePropertyChanged("Flag9");
            }
        }
        public bool HighValue
        {
            get { return _highvalue; }
            set
            {
                _highvalue = value; RaisePropertyChanged("HighValue");
                RaisePropertyChanged("FlagA");
            }
        }
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set
            {
                _largevolumes = value; RaisePropertyChanged("LargeVolumes");
                RaisePropertyChanged("FlagB");
            }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set
            {
                _fragile = value; RaisePropertyChanged("Fragile");
                RaisePropertyChanged("FlagC");
            }
        }
        public bool DevOrders
        {
            get { return _devorders; }
            set
            {
                _devorders = value; RaisePropertyChanged("DevOrders");
                RaisePropertyChanged("FlagD");
            }
        }
        public bool Documents
        {
            get { return _documents; }
            set
            {
                _documents = value; RaisePropertyChanged("Documents");
                RaisePropertyChanged("FlagE");
            }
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

        #region Flags
        public string Flag
        {
            get { return !Active ? "gray" : OrdNum == 99 ? "yellow" : "green"; }
        }
        public string Flag0
        {
            get { return !DMon ? "white" : "lightgray"; }
        }
        public string Flag1
        {
            get { return !DTue ? "white" : "lightgray"; }
        }
        public string Flag2
        {
            get { return !DWed ? "white" : "lightgray"; }
        }
        public string Flag3
        {
            get { return !DThu ? "white" : "lightgray"; }
        }
        public string Flag4
        {
            get { return !DFri ? "white" : "lightgray"; }
        }
        public string Flag5
        {
            get { return !DSat ? "white" : "lightgray"; }
        }
        public string Flag6
        {
            get { return !CDay ? "white" : "lightgray"; }
        }
        public string Flag7
        {
            get { return !CFri ? "white" : "lightgray"; }
        }
        public string Flag8
        {
            get { return !CSat ? "white" : "lightgray"; }
        }
        public string Flag9
        {
            get { return !DeliveryPayment ? "white" : "lightgray"; }
        }
        public string FlagA
        {
            get { return !Fragile ? "white" : "lightgray"; }
        }
        public string FlagB
        {
            get { return !HighValue ? "white" : "lightgray"; }
        }
        public string FlagC
        {
            get { return !LargeVolumes ? "white" : "lightgray"; }
        }
        public string FlagD
        {
            get { return !DevOrders ? "white" : "lightgray"; }
        }
        public string FlagE
        {
            get { return !Documents ? "white" : "lightgray"; }
        }
        #endregion
    }
    #endregion

    #region dgDeliveryDetail
    public class dgDeliveryDetail : Edl256.dgRow
    {
        #region Fields
        private bool _apply;
        private int _deliveryhour;
        private string _flag = "";
        private string _carriername1;
        private string _carriername2;
        private string _carriername3;
        private bool _carrieractive1;
        private bool _carrieractive2;
        private bool _carrieractive3;
        #endregion

        #region Properties
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string LogAgentName { get; set; }
        public bool Apply
        {
            get { return _apply; }
            set { _apply = value; RaisePropertyChanged("Apply"); }
        }

        public int DeliveryHour
        {
            get { return _deliveryhour; }
            set { _deliveryhour = value; RaisePropertyChanged("DeliveryHour"); }
        }
        public string CarrierName1
        {
            get { return _carriername1; }
            set { _carriername1 = value; RaisePropertyChanged("CarrierName1"); }
        }
        public string CarrierName2
        {
            get { return _carriername2; }
            set { _carriername2 = value; RaisePropertyChanged("CarrierName2"); }
        }
        public string CarrierName3
        {
            get { return _carriername3; }
            set { _carriername3 = value; RaisePropertyChanged("CarrierName3"); }
        }
        public bool CarrierActive1
        {
            get { return _carrieractive1; }
            set
            {
                _carrieractive1 = value; RaisePropertyChanged("CarrierActive1");
                RaisePropertyChanged("Flag1");
            }
        }
        public bool CarrierActive2
        {
            get { return _carrieractive2; }
            set
            {
                _carrieractive2 = value; RaisePropertyChanged("CarrierActive2");
                RaisePropertyChanged("Flag2");
            }
        }
        public bool CarrierActive3
        {
            get { return _carrieractive3; }
            set
            {
                _carrieractive3 = value; RaisePropertyChanged("CarrierActive3");
                RaisePropertyChanged("Flag3");
            }
        }
        #endregion

        public dgDeliveryDetail()
        {
            Carriers.CollectionChanged += Carriers_CollectionChanged;
        }

        public Edl256.FullObservableCollection<EdlDRO.dgCarrierDetail> Carriers = new Edl256.FullObservableCollection<EdlDRO.dgCarrierDetail>();

        private void Carriers_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            int Index = 0;
            foreach (dgCarrierDetail item in Carriers.OrderBy(x => x.OrdNum))
            {
                Index++;
                switch (Index)
                {
                    case 1:
                        CarrierActive1 = item.Active;
                        break;
                    case 2:
                        CarrierActive2 = item.Active;
                        break;
                    case 3:
                        CarrierActive3 = item.Active;
                        break;
                }
            }
        }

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
        public string Flag
        {
            get { return _flag; }
            set { _flag = value; RaisePropertyChanged("Flag"); }
        }
        public string Flag1
        {
            get
            {
                return !String.IsNullOrEmpty(CarrierName1) & !CarrierActive1 ? "gray" : "";
            }
        }
        public string Flag2
        {
            get
            {
                return !String.IsNullOrEmpty(CarrierName2) & !CarrierActive2 ? "gray" : "";
            }
        }
        public string Flag3
        {
            get
            {
                return !String.IsNullOrEmpty(CarrierName3) & !CarrierActive3 ? "gray" : "";
            }
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgCarrierDetail":
                    Carriers.RemoveAt(prevIndex);
                    Carriers.Insert(currIndex, (dgCarrierDetail)oRow);
                    break;
            }
        }
        public override void AfterDropItem(Edl256.dgRow oRow)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgCarrierDetail":
                    int Index = 0;
                    foreach (dgCarrierDetail item in Carriers.OrderBy(x => x.OrdNum))
                    {
                        Index++;
                        switch (Index)
                        {
                            case 1:
                                DeliveryHour = item.DeliveryHour;
                                CarrierName1 = item.CarrierName;
                                CarrierActive1 = item.Active;
                                break;
                            case 2:
                                CarrierName2 = item.CarrierName;
                                CarrierActive2 = item.Active;
                                break;
                            case 3:
                                CarrierName3 = item.CarrierName;
                                CarrierActive3 = item.Active;
                                break;
                        }
                    }
                    break;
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
        public string CarrierName { get; set; }
        public int LevNum { get; set; }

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

        public bool Apply;
        public bool Manual = true;

        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier> Carriers = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier>();
        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryDetail> Detail = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryDetail>();
        public Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> Coverage = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage>();

        public cmCarrierDelivery()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (Manual && !Apply && Detail.Count > 0)
                SetCarriers(Carriers);

        }

        #region SetDetail
        public void SetDetail()
        {
            Manual = false;
            Apply = false;
            Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier> carriers = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier>();
            Detail.Clear();
            string EntityType = "";
            int EntityID = 0;
            int Index = 0;
            foreach (dgDeliveryCoverage item in Coverage.OrderBy(x => x.ProvinceName).ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName)
                .ThenBy(x => x.EntityType).ThenBy(x => x.EntityID)
                .ThenBy(x => x.OrdNum).ThenBy(x => x.LevNum).ThenBy(x => x.CarrierName))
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
                    bool isfound = false;
                    foreach (EdlDRO.dgDeliveryCarrier itec in carriers)
                    {
                        if (itec.CarrierID == item.CarrierID)
                        {
                            isfound = true;
                            break;
                        }
                    }
                    if (!isfound)
                    {
                        carriers.Add(new dgDeliveryCarrier()
                        {
                            CarrierID = item.CarrierID,
                            CarrierName = item.CarrierName
                        });
                    }
                    EdlDRO.dgCarrierDetail Carrier = new dgCarrierDetail()
                    {
                        EntityType = item.EntityType,
                        EntityID = item.EntityID,
                        CarrierID = item.CarrierID,
                        CarrierName = item.CarrierName,
                        OrdNum = item.OrdNum,
                        Active = item.Active,
                        LevNum = item.LevNum,
                        DeliveryHour = item.DeliveryHour,
                        DMon = item.DMon,
                        DTue = item.DTue,
                        DWed = item.DWed,
                        DThu = item.DThu,
                        DFri = item.DFri,
                        DSat = item.DSat,
                        CDay = item.CDay,
                        CFri = item.CFri,
                        CSat = item.CSat,
                        DeliveryPayment = item.DeliveryPayment,
                        Fragile = item.Fragile,
                        HighValue = item.HighValue,
                        LargeVolumes = item.LargeVolumes,
                        DevOrders = item.DevOrders,
                        Documents = item.Documents
                    };
                    dgDeliveryDetail carr = Detail.Where(x => x.EntityType == item.EntityType & x.EntityID == item.EntityID).First();
                    carr.Carriers.Add(Carrier);
                    Index++;
                    switch (Index)
                    {
                        case 1:
                            carr.CarrierName1 = Carrier.CarrierName;
                            carr.CarrierActive1 = Carrier.Active;
                            break;
                        case 2:
                            carr.CarrierName2 = Carrier.CarrierName;
                            carr.CarrierActive2 = Carrier.Active;
                            break;
                        case 3:
                            carr.CarrierName3 = Carrier.CarrierName;
                            carr.CarrierActive3 = Carrier.Active;
                            break;
                    }
                }
            }
            SetCarriers(carriers);
            SetDetailFlag();
            Manual = true;
        }
        #endregion

        #region SetDetailFlag
        private void SetDetailFlag()
        {
            foreach (dgDeliveryDetail itema in Detail)
            {
                string flag = "";
                foreach (dgCarrierDetail itemb in itema.Carriers)
                {
                    switch (itemb.Flag)
                    {
                        case "green":
                            flag = itemb.Flag;
                            break;
                        case "yellow":
                            if (flag != "green")
                                flag = itemb.Flag;
                            break;
                        case "gray":
                            if (flag != "green" & flag != "yellow")
                                flag = itemb.Flag;
                            break;
                    }
                }
                itema.Flag = flag;
            }
        }
        #endregion

        #region SetCarriers
        private void SetCarriers(Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier> carriers)
        {
            Edl256.FullObservableCollection<EdlDRO.dgDeliveryCarrier> _carriers = new Edl256.FullObservableCollection<dgDeliveryCarrier>();
            _carriers.AddRange(carriers);
            _carriers.Update(x => x.CarrierOrder = 0);
            _carriers.Update(x => x.CarrierCount = 0);
            foreach (dgDeliveryDetail item in Detail)
            {
                int index = 0;
                foreach (EdlDRO.dgCarrierDetail itec in item.Carriers)
                {
                    index++;
                    foreach (dgDeliveryCarrier carr in _carriers)
                    {
                        if (itec.CarrierID == carr.CarrierID)
                        {
                            int multiplo = 0;
                            if (itec.OrdNum == 99)
                            {
                                multiplo += index;
                            }
                            else
                            {
                                multiplo = itec.OrdNum + 1;
                            }
                            carr.CarrierOrder += (index * multiplo);
                            carr.CarrierCount++;
                        }
                    }
                }
            }
            _carriers.Update(x => x.CarrierOrder = x.CarrierOrder/x.CarrierCount);
            Carriers.Clear();
            Carriers.AddRange(_carriers.OrderBy(x => x.CarrierOrder).ToList());
            for (int i = 0; i < Carriers.Count; i++)
            {
                Carriers[i].OrdNum = i;
            }
            Manual = true;
        }
        #endregion

        #region SetApply
        public void SetApply()
        {
            Manual = false;
            bool flag = false;
            foreach (dgDeliveryDetail itema in Detail.Where(x => x.Apply))
            {
                foreach (dgCarrierDetail itemb in itema.Carriers)
                {
                    flag = true;
                    foreach (dgDeliveryCoverage itemc in Coverage.Where(x => x.CarrierID == itemb.CarrierID & x.EntityType == itema.EntityType & x.EntityID == itema.EntityID))
                    {
                        itemc.Active = Carriers.Where(x => x.CarrierID == itemc.CarrierID).First().Active;
                        itemc.OrdNum = Carriers.Where(x => x.CarrierID == itemc.CarrierID).First().OrdNum;
                    }
                }
            }
            if (flag)
                SetDetail();
            Manual = true;
        }
        #endregion

        #region SetCoverage
        public void SetCoverage()
        {
            foreach (dgDeliveryDetail itema in Detail)
            {
                foreach (dgCarrierDetail itemb in itema.Carriers)
                {
                    Coverage.Where(x => x.CarrierID == itemb.CarrierID & x.EntityType == itema.EntityType & x.EntityID == itema.EntityID)
                        .Update(x => x.OrdNum = itemb.OrdNum);
                    Coverage.Where(x => x.CarrierID == itemb.CarrierID & x.EntityType == itema.EntityType & x.EntityID == itema.EntityID)
                        .Update(x => x.Active = itemb.Active);
                }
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

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgDeliveryCarrier":
                    Carriers.RemoveAt(prevIndex);
                    Carriers.Insert(currIndex, (dgDeliveryCarrier)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion
}
