using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enParameters
    public class enParameters: Edl256.enParameters
    {
        public int IvaTasaID { get; set; }
        public decimal IvaTasa { get; set; }

        public int IvaTaxIDSal { get; set; }
        public int IvaTaxIDPur { get; set; }

        public bool wsAfipFElect { get; set; }

        public List<enDocNum> DocNums = new List<enDocNum>();
        public List<enIvaTasa> IvaTasas = new List<enIvaTasa>();
        public List<enTaxes> Taxes = new List<enTaxes>();
    }
    #endregion

    #region cmParameters
    public class cmParameters: Edl256.cmBaseINPC
    {
        private string _accdeuid;
        private string _accacrid;
        private string _acccheid;
        private string _accvarid;
        private string _accibaid;
        private string _acccdtid;
        private string _acccdpid;
        private string _accidcid;
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccCheID
        {
            get { return _acccheid; }
            set { _acccheid = value; RaisePropertyChanged("AccCheID"); }
        }
        public string AccVarID
        {
            get { return _accvarid; }
            set { _accvarid = value; RaisePropertyChanged("AccVarID"); }
        }
        public string AccIbaID
        {
            get { return _accibaid; }
            set { _accibaid = value; RaisePropertyChanged("AccIbaID"); }
        }
        public string AccCdtID
        {
            get { return _acccdtid; }
            set { _acccdtid = value; RaisePropertyChanged("AccCdtID"); }
        }
        public string AccCdpID
        {
            get { return _acccdpid; }
            set { _acccdpid = value; RaisePropertyChanged("AccCdpID"); }
        }
        public string AccIdcID
        {
            get { return _accidcid; }
            set { _accidcid = value; RaisePropertyChanged("AccIdcID"); }
        }
    }
    #endregion
}
