using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enIvaTasaType
    public class enIvaTasaType
    {
        public int IvaTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region enIvaTasa
    public class enIvaTasa
    {
        public int IvaTasaID { get; set; }
        public string Name { get; set; }
        public decimal Tasa { get; set; }
        public int IvaTypeID { get; set; }
        public string IvaTypeName { get; set; }
    }
    #endregion

    #region cmIvaTasa
    public class cmIvaTasa : Edl256.cmCRUD
    {
        private int _ivatasaid;
        private string _name;
        private decimal _tasa;
        private bool? _activesal;
        private bool? _activepur;
        private bool? _ivabookgral;
        private int _ivatypeid;
        private string _ivatypename;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public decimal Tasa
        {
            get { return _tasa; }
            set { _tasa = value; RaisePropertyChanged("Tasa"); }
        }
        public bool? ActiveSal
        {
            get { return _activesal; }
            set { _activesal = value; RaisePropertyChanged("ActiveSal"); }
        }
        public bool? ActivePur
        {
            get { return _activepur; }
            set { _activepur = value; RaisePropertyChanged("ActivePur"); }
        }
        public bool? IvaBookGral
        {
            get { return _ivabookgral; }
            set { _ivabookgral = value; RaisePropertyChanged("IvaBookGral"); }
        }
        public int IvaTypeID
        {
            get { return _ivatypeid; }
            set { _ivatypeid = value; RaisePropertyChanged("IvaTypeID"); }
        }
        public string IvaTypeName
        {
            get { return _ivatypename; }
            set { _ivatypename = value; RaisePropertyChanged("IvaTypeName"); }
        }
    }
    #endregion

    #region enIvaAlicuotas
    public class enIvaAlicuotas
    {
        public int DocID { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal Tasa { get; set; }
        public decimal AmountTax { get; set; }
    }
    #endregion
}
