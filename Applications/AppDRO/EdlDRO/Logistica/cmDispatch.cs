using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmShipment
    public class cmShipment : Edl256.cmCRUD
    {
        private int _shipid;
        private int _carrierid;
        private string _carriername;
        private int _carrierzoneid;
        private string _carrierzonename;
        private int _dpersonid;
        private string _dpersonname;
        private bool _owncarrier;
        private bool _dirdispatch;
        private bool _predispatch;
        private int _boxes;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ShipID
        {
            get { return _shipid; }
            set { _shipid = value; RaisePropertyChanged("ShipID"); }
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
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set { _carrierzoneid = value; RaisePropertyChanged("CarrierZoneID"); }
        }
        public string CarrierZoneName
        {
            get { return _carrierzonename; }
            set { _carrierzonename = value; RaisePropertyChanged("CarrierZoneName"); }
        }
        public int DPersonID
        {
            get { return _dpersonid; }
            set { _dpersonid = value; RaisePropertyChanged("DPersonID"); }
        }
        public string DPersonName
        {
            get { return _dpersonname; }
            set { _dpersonname = value; RaisePropertyChanged("DPersonName"); }
        }
        public bool OwnCarrier
        {
            get { return _owncarrier; }
            set { _owncarrier = value; RaisePropertyChanged("OwnCarrier"); }
        }
        public bool DirDispatch
        {
            get { return _dirdispatch; }
            set { _dirdispatch = value; RaisePropertyChanged("DirDispatch"); }
        }
        public bool PreDispatch
        {
            get { return _predispatch; }
            set { _predispatch = value; RaisePropertyChanged("PreDispatch"); }
        }
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }
    }
    #endregion
    public class cmDispatch : cmShipment
    {
        #region Properties
        private int _scarrierid;
        private int _scarrierzoneid;
        private int _dcarrierzoneid;
        private string _dcarriername;
        private string _rcarriername;
        private int _copies;
        private string _printerdoc;
        private string _printerlab;
        public int SCarrierID
        {
            get { return _scarrierid; }
            set
            {
                _scarrierid = value;
                RaisePropertyChanged("SCarrierID");
                CarrierID = value;
            }
        }
        public int SCarrierZoneID
        {
            get { return _scarrierzoneid; }
            set
            {
                _scarrierzoneid = value;
                RaisePropertyChanged("SCarrierZoneID");
                CarrierZoneID = value;
            }
        }
        public int DCarrierZoneID
        {
            get { return _dcarrierzoneid; }
            set { _dcarrierzoneid = value; RaisePropertyChanged("DCarrierZoneID"); }
        }
        public string DCarrierName
        {
            get { return _dcarriername; }
            set { _dcarriername = value; RaisePropertyChanged("DCarrierName"); }
        }
        public string RCarrierName
        {
            get { return _rcarriername; }
            set { _rcarriername = value; RaisePropertyChanged("RCarrierName"); }
        }
        public int Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public string PrinterDoc
        {
            get { return _printerdoc; }
            set { _printerdoc = value; RaisePropertyChanged("PrinterDoc"); }
        }
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }
        #endregion

        #region Packages
        public cmPackage Package = new cmPackage();
        public Edl256.FullObservableCollection<dgPackage> PackagesDetail = new Edl256.FullObservableCollection<dgPackage>();
        public Edl256.FullObservableCollection<dgPackCod> PackagesBoxCod = new Edl256.FullObservableCollection<dgPackCod>();
        public Edl256.FullObservableCollection<dgPackRen> PackagesReEnt = new Edl256.FullObservableCollection<dgPackRen>();
        public Edl256.FullObservableCollection<dgPackBox> PackagesBoxes = new Edl256.FullObservableCollection<dgPackBox>();
        public cmDispatch()
        {
            PackagesDetail.CollectionChanged += PendPackages_CollectionChanged;
        }

        public void UpdateSum()
        {
            RaisePropertyChanged("SumPacDes");
            RaisePropertyChanged("SumPacFal");
            RaisePropertyChanged("SumBoxDes");
            RaisePropertyChanged("SumBoxFal");
        }
        private void PendPackages_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumPacks");
            RaisePropertyChanged("SumPacDes");
            RaisePropertyChanged("SumPacFal");
            RaisePropertyChanged("SumBoxes");
            RaisePropertyChanged("SumBoxDes");
            RaisePropertyChanged("SumBoxFal");
        }
        #endregion

        #region SubTotales
        public int SumPacks
        {
            get { return PackagesDetail.Where(x => x.PackID != 0).Count(); }
        }
        public int SumPacDes
        {
            get { return PackagesDetail.Where(x => x.PackID != 0 & x.Boxes == x.BoxDes).Count(); }
        }
        public int SumPacFal
        {
            get { return PackagesDetail.Where(x => x.PackID != 0 & x.Boxes > x.BoxDes).Count(); }
        }
        public int SumBoxes
        {
            get { return PackagesDetail.Where(x => x.PackID != 0).Select(x => x.Boxes).Sum(); }
        }
        public int SumBoxDes
        {
            get { return PackagesDetail.Where(x => x.PackID != 0).Select(x => x.BoxDes).Sum(); }
        }
        public int SumBoxFal
        {
            get { return PackagesDetail.Where(x => x.PackID != 0).Select(x => x.Boxes - x.BoxDes).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (PackagesDetail != null) PackagesDetail.Clear();
            if (PackagesBoxCod != null) PackagesBoxCod.Clear();
            if (PackagesReEnt != null) PackagesReEnt.Clear();
            if (PackagesBoxes != null) PackagesBoxes.Clear();
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            for (int i = 0; i < PackagesReEnt.Count; i++)
            {
                PackagesReEnt[i].Item = i + 1;
            }
        }
        #endregion
    }

    #region rfDispatch
    public class rfDispatch : Edl256.cmReps
    {
        public int ShipID { get; set; }
        public int CarrierID { get; set; }
        public int CarrierZoneID { get; set; }
    }
    #endregion
}
