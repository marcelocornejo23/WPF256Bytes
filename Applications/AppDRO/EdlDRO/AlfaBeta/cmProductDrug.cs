using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    #region cmProductDrug
    public class cmProductDrug : Edl256.cmBaseINPC
    {
        private int _pdrugid;
        private int _drugid;
        private string _drugname;
        private string _power;
        private int _munitid;
        private string _munitname;
        private int _dosageid;
        private string _dosagename;
        private string _dosagecomp;
        private int _amethid;
        private string _amethname;
        public int PDrugID
        {
            get { return _pdrugid; }
            set { _pdrugid = value; RaisePropertyChanged("PDrugID"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        public string DosageComp
        {
            get { return _dosagecomp; }
            set { _dosagecomp = value; RaisePropertyChanged("DosageComp"); }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value;
                RaisePropertyChanged("Power");
                RaisePropertyChanged("PowerName");
            }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set { _munitid = value; RaisePropertyChanged("MUnitID"); }
        }
        public string MUnitName
        {
            get { return _munitname; }
            set
            {
                _munitname = value;
                RaisePropertyChanged("MUnitName");
                RaisePropertyChanged("PowerName");
            }
        }

        public int AMethID
        {
            get { return _amethid; }
            set { _amethid = value; RaisePropertyChanged("AMethID"); }
        }
        public string AMethName
        {
            get { return _amethname; }
            set { _amethname = value; RaisePropertyChanged("AMethName"); }
        }
        public string PowerName
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_power))
                    RetVal = _power.Trim();
                if (!String.IsNullOrEmpty(_munitname))
                    RetVal = RetVal + " " + _munitname.Trim();
                return RetVal;
            }
        }
    }
    #endregion
}
