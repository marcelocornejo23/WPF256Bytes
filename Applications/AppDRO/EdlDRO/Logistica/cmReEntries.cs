using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmReEntry
    public class cmReEntry : Edl256.cmCRUD
    {
        private int _rentid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int REntID
        {
            get { return _rentid; }
            set { _rentid = value; RaisePropertyChanged("REntID"); }
        }
    }
    #endregion
    public class cmReEntries : cmReEntry
    {
        #region Packages
        public Edl256.FullObservableCollection<dgPackage> PackagesDetail = new Edl256.FullObservableCollection<dgPackage>();
        public Edl256.FullObservableCollection<dgPackCod> PackagesBoxCod = new Edl256.FullObservableCollection<dgPackCod>();
        public Edl256.FullObservableCollection<dgPackRen> PackagesReEnt = new Edl256.FullObservableCollection<dgPackRen>();
        public cmReEntries()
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
}
