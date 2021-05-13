using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enOrdScheduling
    public class enOrdScheduling
    {
        public int ScheduleID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool DMon { get; set; }
        public bool DTue { get; set; }
        public bool DWed { get; set; }
        public bool DThu { get; set; }
        public bool DFri { get; set; }
        public bool DSat { get; set; }
        public bool CDay { get; set; }
        public bool CFri { get; set; }
        public bool CSat { get; set; }
        public string HourIni { get; set; }
        public string HourEnd { get; set; }
    }
    #endregion

    #region cmOrdScheduling
    public class cmOrdScheduling : Edl256.cmCRUD
    {
        private int _scheduleid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private bool? _dmon;
        private bool? _dtue;
        private bool? _dwed;
        private bool? _dthu;
        private bool? _dfri;
        private bool? _dsat;
        private string _hourini="";
        private string _hourend="";

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ScheduleID
        {
            get { return _scheduleid; }
            set { _scheduleid = value; RaisePropertyChanged("ScheduleID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public string HourIni
        {
            get { return _hourini; }
            set { _hourini = value; RaisePropertyChanged("HourIni"); }
        }
        public bool? DMon
        {
            get { return _dmon; }
            set { _dmon = value; RaisePropertyChanged("DMon"); }
        }
        public bool? DTue
        {
            get { return _dtue; }
            set { _dtue = value; RaisePropertyChanged("DTue"); }
        }
        public bool? DWed
        {
            get { return _dwed; }
            set { _dwed = value; RaisePropertyChanged("DWed"); }
        }
        public bool? DThu
        {
            get { return _dthu; }
            set { _dthu = value; RaisePropertyChanged("DThu"); }
        }
        public bool? DFri
        {
            get { return _dfri; }
            set { _dfri = value; RaisePropertyChanged("DFri"); }
        }
        public bool? DSat
        {
            get { return _dsat; }
            set { _dsat = value; RaisePropertyChanged("DSat"); }
        }
        public string HourEnd
        {
            get { return _hourend; }
            set { _hourend = value; RaisePropertyChanged("HourEnd"); }
        }
    }
    #endregion

    #region dgOrdSchedulingDetail
    public class dgOrdSchedulingDetail : Edl256.dgRow
    {
        public string CarrierName { get; set; }
        public string CarrierZoneName { get; set; }
        public int DCarrierID { get; set; }
        public string DCarrierName { get; set; }
        public string DCarrierZoneName { get; set; }
        public string PickupTime { get; set; }
        public string OrdPrioName { get; set; }
        public int PriorityIni { get; set; }

        #region Fields
        private int _carrierid;
        private int _dcarrierzoneid;
        private bool _active;
        private bool _owncarrier;
        private bool _dirdispatch;
        private bool _pickuptimestop;

        public int CarrierID
        {
            get { return _carrierid; }
            set
            {
                _carrierid = value;
                RaisePropertyChanged("CarrierID");
                RaisePropertyChanged("Flag1");
            }
        }
        public int DCarrierZoneID
        {
            get { return _dcarrierzoneid; }
            set
            {
                _dcarrierzoneid = value;
                RaisePropertyChanged("CarrierZoneID");
                RaisePropertyChanged("Flag1");
            }
        }
        public bool OwnCarrier
        {
            get { return _owncarrier; }
            set
            {
                _owncarrier = value;
                RaisePropertyChanged("OwnCarrier");
                RaisePropertyChanged("Flag1");
            }
        }
        public bool DirDispatch
        {
            get { return _dirdispatch; }
            set
            {
                _dirdispatch = value;
                RaisePropertyChanged("DirDispatch");
                RaisePropertyChanged("Flag1");
            }
        }
        public string Flag1
        {
            get
            {
                string retval = "";
                if (_owncarrier)
                    retval = "red";
                else
                {
                    if (_dcarrierzoneid != 0)
                    {
                        retval = "orange";
                    }
                    else
                    {
                        if (_carrierid == 0 || _carrierid == 999)
                            retval = "gray";
                        else
                            retval = _dirdispatch ? "green" : "yellow";
                    }
                }
                return retval;
            }
        }

        public string Description
        {
            get
            {
                string retval = "";
                if (_owncarrier)
                    retval = "PROPIO";
                else
                {
                    if (_dcarrierzoneid != 0)
                    {
                        retval = "REDESPACHO";
                    }
                    else
                    {
                        if (_carrierid == 0 || _carrierid == 999)
                            retval = "RETIRADO";
                        else
                            retval = _dirdispatch ? "DIRECTO" : "INDIRECTO";
                    }
                }
                return retval;
            }
        }

        public bool PickupTimeStop
        {
            get { return _pickuptimestop; }
            set
            {
                _pickuptimestop = value;
                RaisePropertyChanged("PickupTimeStop");
                RaisePropertyChanged("Flag3");
            }
        }

        public string Flag3
        {
            get { return PickupTimeStop ? "red" : ""; }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        private int _carrierzoneid;
        private int _ordprioid;
        private bool _cold;
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set
            {
                _carrierzoneid = value;
                RaisePropertyChanged("CarrierZoneID");
                RaisePropertyChanged("UniqueID");
            }
        }

        public int OrdPrioID
        {
            get { return _ordprioid; }
            set
            {
                _ordprioid = value;
                RaisePropertyChanged("OrdPrioID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public bool Cold
        {
            get { return _cold; }
            set
            {
                _cold = value;
                RaisePropertyChanged("Cold");
                RaisePropertyChanged("UniqueID");
                RaisePropertyChanged("Flag2");
            }
        }

        public override string UniqueID
        {
            get
            {
                return OrdPrioID.ToString() + "*" + (Cold ? "1" : "0" + CarrierZoneID.ToString());
            }

        }
        public string Flag2
        {
            get { return Cold ? "blue" : ""; }
        }
        #endregion
    }
    #endregion

    #region cmOrdSchedulingQueue
    public class cmOrdSchedulingQueue : cmOrdScheduling
    {
        public Edl256.FullObservableCollection<dgOrdSchedulingDetail> Detail = new Edl256.FullObservableCollection<dgOrdSchedulingDetail>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgOrdSchedulingDetail":
                    Detail.RemoveAt(prevIndex);
                    Detail.Insert(currIndex, (dgOrdSchedulingDetail)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion
}
