using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgShipmentFileCar
    public class dgShipmentFileCar : Edl256.dgRow
    {
        private int _carrierid;
        private string _carriername;
        private bool _process;
        public string Flag { get; set; }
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
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return CarrierID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgShipmentFileSum
    public class dgShipmentFileSum : Edl256.dgRow
    {
        private string _dispatchid;
        private int _shipid;
        private DateTime _upddate;
        private int _carrierid;
        private string _carriername;
        private bool _process;
        public bool FileTxt;
        public bool FileXls;
        public bool FilePdf;
        public bool FileEsp;
        public bool FileZip;
        public string Folder;
        public bool TxtHeader;
        public bool TxtSchema;
        public bool TxtFixed;
        public string TxtSeparator = "";
        public string EmailToAddress;
        public string ErrorMsg { get; set; }
        public string Flag { get; set; }
        public string DispatchID
        {
            get { return _dispatchid; }
            set
            {
                _dispatchid = value;
                RaisePropertyChanged("DispatchID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int ShipID
        {
            get { return _shipid; }
            set { _shipid = value; RaisePropertyChanged("ShipID"); }
        }
        public DateTime UpdDate
        {
            get { return _upddate; }
            set { _upddate = value; RaisePropertyChanged("UpdDate"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DispatchID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgShipmentFileDet
    public class dgShipmentFileDet : EdlDRO.rpPackage
    {
        private string _dispatchid;
        public string DispatchID
        {
            get { return _dispatchid; }
            set { _dispatchid = value; RaisePropertyChanged("DispatchID"); }
        }
    }
    #endregion

    public class cmShipmentFile : Edl256.cmProc
    {
        #region Collections
        public Edl256.FullObservableCollection<dgShipmentFileCar> ShipmentFileCar = new Edl256.FullObservableCollection<dgShipmentFileCar>();
        public Edl256.FullObservableCollection<dgShipmentFileSum> ShipmentFileSum = new Edl256.FullObservableCollection<dgShipmentFileSum>();
        public Edl256.FullObservableCollection<dgShipmentFileDet> ShipmentFileDet = new Edl256.FullObservableCollection<dgShipmentFileDet>();

        public cmShipmentFile()
        {
            ShipmentFileSum.CollectionChanged += ShipmentFileSum_CollectionChanged;
        }
        private void ShipmentFileSum_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (ShipmentFileSum.Count != 0)
            {
                int CarrierID = 0;
                ShipmentFileCar.Clear();
                for (int i = 0; i < ShipmentFileSum.Count; i++)
                {
                    if (ShipmentFileSum[i].CarrierID != CarrierID)
                    {
                        CarrierID = ShipmentFileSum[i].CarrierID;
                        bool Process = ShipmentFileSum.Where(x => x.CarrierID == ShipmentFileSum[i].CarrierID & x.Process).Count() > 0 ? true : false;
                        ShipmentFileCar.Add(new dgShipmentFileCar
                        {
                            CarrierID = ShipmentFileSum[i].CarrierID,
                            CarrierName = ShipmentFileSum[i].CarrierName.ToString(),
                            Process = Process
                        });
                    }
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (ShipmentFileCar != null) ShipmentFileCar.Clear();
            if (ShipmentFileSum != null) ShipmentFileSum.Clear();
            if (ShipmentFileDet != null) ShipmentFileDet.Clear();
        }
        #endregion
    }
}
