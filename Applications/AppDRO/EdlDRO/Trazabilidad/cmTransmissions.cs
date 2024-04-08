using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Trazabilidad
{
    #region cmTransmission
    public class cmTransmission: Edl256.cmRegs
    {
        private DateTime _dateini;
        private DateTime _dateend;
        private string _parameter;
        private int _transtypeid;
        private int _eventgroupid;
        private int _maxtransmits;
        private bool _continuo;
        #region Properties
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
        public string Parameter
        {
            get { return _parameter; }
            set { _parameter = value; RaisePropertyChanged("Parameter"); }
        }
        public int TransTypeID
        {
            get { return _transtypeid; }
            set { _transtypeid = value; RaisePropertyChanged("TransTypeID"); }
        }
        public int EventGroupID
        {
            get { return _eventgroupid; }
            set { _eventgroupid = value; RaisePropertyChanged("EventGroupID"); }
        }
        public int MaxTransmits
        {
            get { return _maxtransmits; }
            set { _maxtransmits = value; RaisePropertyChanged("MaxTransmits"); }
        }
        public bool Continuo
        {
            get { return _continuo; }
            set { _continuo = value; RaisePropertyChanged("Continuo"); }
        }
        #endregion
    }
    #endregion

    #region dgUnLock
    public class dgUnLock
    {
        public string Doc { get; set; }
        public string LocUser { get; set; }
        public DateTime LocDate { get; set; }
    }
    #endregion
    public class rgTransmission: cmTransmission
    {
        #region Detail
        public Edl256.FullObservableCollection<SntDRO.dgTransmission> Detail = new Edl256.FullObservableCollection<SntDRO.dgTransmission>();
        public List<dgUnLock> UnLock = new List<dgUnLock>();
        public rgTransmission()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyReg");
            RaisePropertyChanged("SumQtyPro");
            RaisePropertyChanged("SumQtyErr");
            RaisePropertyChanged("SumQtyEok");
            RaisePropertyChanged("SumQtyFal");
            UnLock.Clear();
            UnLock.AddRange(Detail.GroupBy(x => new { x.Doc, x.LocUser, x.LocDate }).
                Select(y => new dgUnLock { Doc = y.First().Doc, LocUser = y.First().LocUser, LocDate = y.First().LocDate }).ToList());
        }
        #endregion

        #region SubTotales
        public int SumQtyReg
        {
            get { return Detail.Count(); }
        }
        public int SumQtyPro
        {
            get { return Detail.Where(x => x.TransNum!=0).Count(); }
        }
        public int SumQtyErr
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.InfErrMsg)).Count(); }
        }
        public int SumQtyEok
        {
            get { return Detail.Where(x => String.IsNullOrWhiteSpace(x.InfErrMsg)).Count(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.TransNum == 0).Count(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
}
