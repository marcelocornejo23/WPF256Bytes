using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    public class cmPreDispatch : cmPackage
    {
        #region Properties
        private int _dcarrierid;
        private string _dcarriername;
        private int _dcarrierzoneid;
        private string _dcarrierzone;
        public int DCarrierID
        {
            get { return _dcarrierid; }
            set { _dcarrierid = value; RaisePropertyChanged("DCarrierID"); }
        }
        public string DCarrierName
        {
            get { return _dcarriername; }
            set { _dcarriername = value; RaisePropertyChanged("DCarrierName"); }
        }
        public int DCarrierZoneID
        {
            get { return _dcarrierzoneid; }
            set { _dcarrierzoneid = value; RaisePropertyChanged("DCarrierZoneID"); }
        }
        public string DCarrierZone
        {
            get { return _dcarrierzone; }
            set { _dcarrierzone = value; RaisePropertyChanged("DCarrierZone"); }
        }
        #endregion

        #region Packages
        public Edl256.FullObservableCollection<dgPackage> PackagesDetail = new Edl256.FullObservableCollection<dgPackage>();
        public Edl256.FullObservableCollection<dgPackCod> PackagesBoxCod = new Edl256.FullObservableCollection<dgPackCod>();
        public Edl256.FullObservableCollection<dgPackRen> PackagesReEnt = new Edl256.FullObservableCollection<dgPackRen>();
        public Edl256.FullObservableCollection<dgPackBox> PackagesBoxes = new Edl256.FullObservableCollection<dgPackBox>();
        public cmPreDispatch()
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
    }

    #region rfPreDispatch
    public class rfPreDispatch : Edl256.cmReps
    {
        public int ShipID { get; set; }
        public int CarrierID { get; set; }
        public int CarrierZoneID { get; set; }
    }
    #endregion
}
