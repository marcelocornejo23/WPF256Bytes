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
        public string PrintFormName { get; set; }
        public bool PDFPrinter { get; set; }
        public int Copies { get; set; }
        public int CopDif { get; set; }
        public bool PrintAfterInsert { get; set; }
        public bool PrintAfterEdit { get; set; }
        public bool PrintPreview { get; set; }
        public int IvaTasaID { get; set; }
        public decimal IvaTasa { get; set; }

        public int IvaTaxIDSal { get; set; }
        public int IvaTaxIDPur { get; set; }

        public bool wsAfipFElect { get; set; }
        public decimal IdcTasa { get; set; }

        public int BExpCdpID { get; set; }
        public int BExpCdtID { get; set; }
        public int BExpIdcID { get; set; }

        public string AccCheID { get; set; }
        public string AccCheName { get; set; }
        public string AccIbaID { get; set; }
        public string AccIbaName { get; set; }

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
        private int _bexpcdtid;
        private int _bexpcdpid;
        private int _bexpidcid;
        private decimal _ivatasa;
        private decimal _idctasa;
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
        public int BExpCdtID
        {
            get { return _bexpcdtid; }
            set { _bexpcdtid = value; RaisePropertyChanged("BExpCdtID"); }
        }
        public int BExpCdpID
        {
            get { return _bexpcdpid; }
            set { _bexpcdpid = value; RaisePropertyChanged("BExpCdpID"); }
        }
        public int BExpIdcID
        {
            get { return _bexpidcid; }
            set { _bexpidcid = value; RaisePropertyChanged("BExpIdcID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set { _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
        }
        public decimal IdcTasa
        {
            get { return _idctasa; }
            set { _idctasa = value; RaisePropertyChanged("IdcTasa"); }
        }
    }
    #endregion
}
