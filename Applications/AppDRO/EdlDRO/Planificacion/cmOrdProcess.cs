using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Planificacion
{
    #region dgOrdInvTypes
    public class dgOrdInvTypes : Edl256.dgRow
    {
        #region Fields
        private int _invtypeid;
        private string _invtypename;
        private int _qtycol;
        private int _qtynat;
        private bool _process;
        private bool _procold;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string InvTypeName
        {
            get { return _invtypename; }
            set { _invtypename = value; RaisePropertyChanged("InvTypeName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public bool ProCold
        {
            get { return _procold; }
            set { _procold = value; RaisePropertyChanged("ProCold"); }
        }
        public int QtyCol
        {
            get { return _qtycol; }
            set
            {
                _qtycol = value; RaisePropertyChanged("QtyCol");
                RaisePropertyChanged("QtyOrd");
            }
        }
        public int QtyNat
        {
            get { return _qtynat; }
            set
            {
                _qtynat = value; RaisePropertyChanged("QtyNat");
                RaisePropertyChanged("QtyNat");
            }
        }
        public int QtyOrd
        {
            get { return _qtycol + _qtynat; }
        }
        #endregion
    }
    public class dgOrdCarriers : Edl256.dgRow
    {
        #region Fields
        private int _carrierid;
        private string _carriername;
        private int _qtycol;
        private int _qtynat;
        private bool _process;
        private bool _procold;
        #endregion

        #region Properties
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrrierName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public bool ProCold
        {
            get { return _procold; }
            set { _procold = value; RaisePropertyChanged("ProCold"); }
        }
        public int QtyCol
        {
            get { return _qtycol; }
            set
            {
                _qtycol = value; RaisePropertyChanged("QtyCol");
                RaisePropertyChanged("QtyOrd");
            }
        }
        public int QtyNat
        {
            get { return _qtynat; }
            set
            {
                _qtynat = value; RaisePropertyChanged("QtyNat");
                RaisePropertyChanged("QtyNat");
            }
        }
        public int QtyOrd
        {
            get { return _qtycol + _qtynat; }
        }
        #endregion
    }
    #endregion
    public class cmOrdProcess : Edl256.cmProc
    {
        public Edl256.FullObservableCollection<dgOrdInvTypes> OrdInvTypes = new Edl256.FullObservableCollection<dgOrdInvTypes>();
        public Edl256.FullObservableCollection<dgOrdCarriers> OrdCarriers = new Edl256.FullObservableCollection<dgOrdCarriers>();

        private DateTime _datepro;
        public DateTime DatePro
        {
            get { return _datepro; }
            set { _datepro = value; RaisePropertyChanged("DatePro"); }
        }
        public cmOrdProcess()
        {
            OrdInvTypes.CollectionChanged += OrdInvTypes_CollectionChanged;
            OrdCarriers.CollectionChanged += OrdCarriers_CollectionChanged;
        }

        #region CollectionChanged
        private void OrdInvTypes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("InvQtyCol");
            RaisePropertyChanged("InvQtyNat");
            RaisePropertyChanged("InvQtyOrd");
        }
        public int InvQtyCol
        {
            get
            {
                return OrdInvTypes.Select(x => x.QtyCol).Sum();
            }
        }
        public int InvQtyNat
        {
            get
            {
                return OrdInvTypes.Select(x => x.QtyNat).Sum();
            }
        }
        public int InvQtyOrd
        {
            get
            {
                return OrdInvTypes.Select(x => x.QtyOrd).Sum();
            }
        }
        private void OrdCarriers_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("CarQtyCol");
            RaisePropertyChanged("CarQtyNat");
            RaisePropertyChanged("CarQtyOrd");
        }
        public int CarQtyCol
        {
            get
            {
                return OrdCarriers.Select(x => x.QtyCol).Sum();
            }
        }
        public int CarQtyNat
        {
            get
            {
                return OrdCarriers.Select(x => x.QtyNat).Sum();
            }
        }
        public int CarQtyOrd
        {
            get
            {
                return OrdCarriers.Select(x => x.QtyOrd).Sum();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (OrdInvTypes != null) OrdInvTypes.Clear();
            if (OrdCarriers != null) OrdCarriers.Clear();
        }
        #endregion
    }
}
