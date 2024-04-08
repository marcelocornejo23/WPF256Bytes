using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Trazabilidad
{
    #region erTransmission
    public class erTransmission : Edl256.cmRegs
    {
        #region Fields
        private int _filttype;
        private string _findtype;
        private string _proctype;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private long _transnum;
        private int _agentid;
        private int _sagentid;
        private int _pagentid;
        private string _cuit;
        private string _gln;
        private int _atypeid;
        private int _productid;
        private string _gtin;
        private int _serialid;
        private string _note;
        private int _errorid;
        private int _transtypeid;
        private int _maxtransmits;
        private bool _continuo;
        #endregion

        #region Properties
        public int FiltType
        {
            get { return _filttype; }
            set
            {
                _filttype = value; RaisePropertyChanged("FiltType");
                if (FiltType == 0)
                {
                    AgentID = 0;
                    SAgentID = 0;
                    PAgentID = 0;
                    ProductID = 0;
                    SerialID = 0;
                    RaisePropertyChanged("AgentID");
                    RaisePropertyChanged("SAgentID");
                    RaisePropertyChanged("PAgentID");
                    RaisePropertyChanged("ProductID");
                    RaisePropertyChanged("SerialID");
                }
            }
        }
        public string FindType
        {
            get { return _findtype; }
            set { _findtype = value; RaisePropertyChanged("FindType"); }
        }
        public string ProcType
        {
            get { return _proctype; }
            set { _proctype = value; RaisePropertyChanged("ProcType"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public long TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int SAgentID
        {
            get { return _sagentid; }
            set { _sagentid = value; RaisePropertyChanged("SAgentID"); }
        }
        public int PAgentID
        {
            get { return _pagentid; }
            set { _pagentid = value; RaisePropertyChanged("PAgentID"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int ErrorID
        {
            get { return _errorid; }
            set { _errorid = value; RaisePropertyChanged("ErrorID"); }
        }
        public int TransTypeID
        {
            get { return _transtypeid; }
            set { _transtypeid = value; RaisePropertyChanged("TransTypeID"); }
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

        #region ErrDate
        private DateTime _errtransdate;
        private int _errtranshour;
        private int _errtransminute;
        private long _errtransnum;
        public DateTime ErrTransDate
        {
            get { return _errtransdate; }
            set { _errtransdate = value; RaisePropertyChanged("ErrTransDate");
                RaisePropertyChanged("ErrTransDateTime");
            }
        }
        public int ErrTransHour
        {
            get { return _errtranshour; }
            set { _errtranshour = value; RaisePropertyChanged("ErrTransHour");
                RaisePropertyChanged("ErrTransDateTime");
            }
        }
        public int ErrTransMinute
        {
            get { return _errtransminute; }
            set
            {
                _errtransminute = value; RaisePropertyChanged("ErrTransMinute");
                RaisePropertyChanged("ErrTransDateTime");
            }
        }

        public DateTime ErrTransDateTime
        {
            get
            {
                DateTime RetVal = _errtransdate;
                RetVal = _errtransdate.Date.AddHours(_errtranshour).AddMinutes(_errtransminute);
                return RetVal;
            }
        }
        public long ErrTransNum
        {
            get { return _errtransnum; }
            set { _errtransnum = value; RaisePropertyChanged("ErrTransNum"); }
        }
        #endregion
    }
    #endregion
    public class rgTransacErr : erTransmission
    {
        #region Detail
        public Edl256.FullObservableCollection<SntDRO.dgTransmission> Detail = new Edl256.FullObservableCollection<SntDRO.dgTransmission>();
        public rgTransacErr()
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
        }
        #endregion

        #region SubTotales
        public int SumQtyReg
        {
            get { return Detail.Count(); }
        }
        public int SumQtyPro
        {
            get { return Detail.Where(x => x.InfTransNum != 0).Count(); }
        }
        public int SumQtyErr
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.InfErrMsg)).Count(); }
        }
        public string SumMsgErr
        {
            get 
            {
                string RetVal = "";
                foreach (var item in Detail.Where(x => !String.IsNullOrWhiteSpace(x.InfErrMsg)).ToList())
                {
                    RetVal = item.InfErrMsg;
                }
                return RetVal; 
            }
        }
        public int SumQtyEok
        {
            get { return Detail.Where(x => String.IsNullOrWhiteSpace(x.InfErrMsg)).Count(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.InfTransNum == 0).Count(); }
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
